using System;
using System.Collections;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Hosting;
using UnityEngine;
using YooAsset;
using System.Threading;
using MvvmCross.Presenters;
using MvxCross.Presenters.Hints;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Hosting;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using MvxGame.Scripts;
using MvvmCross.Localization;
using MvvmCross.Plugin.Settings;
using MvxFramework.Runtime.Platform;
using UnityEngine.EventSystems;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    public sealed class MvxBootstrapHost : MonoBehaviour, 
        IMvxUnityAppLifecycle, IMvxCoroutineRunner, IMvxUpdateSource
    {
        public static MvxBootstrapHost? Instance { get; private set; }

        [SerializeField] [Tooltip("UI 根节点，通常是 Canvas 下的一个节点")]
        private Transform? uiRoot;

        private readonly MvxUnityTextProvider _localization = new();
        private readonly SemaphoreSlim _runGate = new(1, 1);
        private readonly object _ctsGate = new();
        private CancellationTokenSource? _cts;
        private int _restartVersion;
        private volatile bool _destroyed;
        private BootstrapSession? _activeSession;
        private EPlayMode _resourcePlayMode;
        private MvxBootConfig _config = new();
        private Exception? _configError;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            try
            {
                _config = MvxBootConfig.LoadFromResources();
                uiRoot = EnsureUiRoot();
            }
            catch (Exception ex)
            {
                _configError = ex;
                Debug.LogError($"[Mvx] 加载启动配置失败：{ex.Message}");
                return;
            }

            Application.targetFrameRate = _config.targetFrameRate;
            if (_config.fpsDisplay)
            {
                this.gameObject.AddComponent<MvxFpsDisplay>();
            }

            _resourcePlayMode = ResolveResourcePlayMode(_config.resourcePlayMode);
        }

        private void Start()
        {
            if (_configError != null)
            {
                return;
            }

            _ = StartSafelyAsync();
        }

        private async Task StartSafelyAsync()
        {
            try
            {
                await RestartAsync();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] StartAsync failed: {ex}");
            }
        }

        private static EPlayMode ResolveResourcePlayMode(string? resourcePlayMode)
        {
#if !UNITY_EDITOR
#if UNITY_WEBGL
            return EPlayMode.WebPlayMode;
#else
            return EPlayMode.HostPlayMode;
#endif
#else
            if (!string.IsNullOrWhiteSpace(resourcePlayMode) &&
                Enum.TryParse(resourcePlayMode, true, out EPlayMode mode) &&
                mode != EPlayMode.None)
            {
                return mode;
            }

            Debug.LogWarning($"[Mvx] 资源包模式无效：'{resourcePlayMode}'，回退 EditorSimulateMode。");
            return EPlayMode.EditorSimulateMode;
#endif
        }

        private MvxBootstrapRunner BuildRunner(
            IMvxBootstrapView bootstrapView,
            MvxClientConfig clientConfig,
            BootstrapSession session)
        {
            var bootstrapRunner = new MvxBootstrapRunner(bootstrapView);
            bootstrapRunner.Blackboard.Set<IMvxCoroutineRunner>(this);
            bootstrapRunner.Blackboard.Set<IMvxUpdateSource>(this);
            bootstrapRunner.Blackboard.Set<IMvxTextProvider>(_localization);
            bootstrapRunner.Blackboard.Set(clientConfig);
            bootstrapRunner.Blackboard.Set(_resourcePlayMode);
            bootstrapRunner.Blackboard.Set<IMvxUnitySettings>(_config.CreateSettings());
            bootstrapRunner.Blackboard.Set(session);

            bootstrapRunner.Add(new MvxBackendConfigBootstrapStep());
            bootstrapRunner.Add(new AppVersionBootstrapStep());
            bootstrapRunner.Add(new YooAssetsBootstrapStep(_config.rootPackageName, 30));
            bootstrapRunner.Add(new UpdateBootstrapStep());
            bootstrapRunner.Add(new AssemblyBootstrapStep(_config.hotAssemblyNames));
            bootstrapRunner.Add(new AOTMetadataBootstrapStep());
            bootstrapRunner.Add(new StartHostBootstrapStep(_config.appEntryTypeFullName, uiRoot));
            bootstrapRunner.Add(new InitializeBootstrapStep());
            return bootstrapRunner;
        }

        public void RestartCold()
        {
            throw new System.NotImplementedException("待接: 重启冷启动，退出App进程，重新拉起App");
        }

        public Task StartAsync() => RestartCoreAsync();

        public Task RestartAsync() => RestartCoreAsync();

        /// <summary>
        /// 唯一的热重启入口：并发调用只让最新一次请求生效；
        /// 先在锁外取消上一轮，再等待上一轮释放 _runGate 后启动新的一轮。
        /// </summary>
        private async Task RestartCoreAsync()
        {
            var version = Interlocked.Increment(ref _restartVersion);
            CancelCurrentRun();

            await _runGate.WaitAsync();
            try
            {
                if (_destroyed || version != Volatile.Read(ref _restartVersion))
                    return;

                var cts = new CancellationTokenSource();
                lock (_ctsGate)
                {
                    _cts = cts;
                }

                try
                {
                    await RunBootstrapLoopAsync(cts.Token);
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                    // 重启/退出触发的取消属于正常收尾路径
                }
                finally
                {
                    lock (_ctsGate)
                    {
                        if (ReferenceEquals(_cts, cts))
                            _cts = null;
                        cts.Dispose();
                    }
                }
            }
            finally
            {
                _runGate.Release();
            }
        }

        private void CancelCurrentRun()
        {
            lock (_ctsGate)
            {
                try { _cts?.Cancel(); }
                catch (ObjectDisposedException) { }
            }
        }

        private async Task RunBootstrapLoopAsync(CancellationToken ct)
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();

                BootstrapSession? session = null;
                IMvxBootstrapView? bootstrapView = null;

                try
                {
                    // 先释放上一轮遗留的 Host 会话（含 Host、资源、YooAssets）。
                    await DisposeActiveSessionAsync();
                    ct.ThrowIfCancellationRequested();

                    var buildInLocalization = string.IsNullOrWhiteSpace(_config.buildInLocalizationResource)
                        ? null
                        : Resources.Load<TextAsset>(_config.buildInLocalizationResource);
                    _localization.Load(buildInLocalization);

                    if (MvxDeviceLanguage.Detect() is { } early &&
                        _localization.IsSupported(early))
                    {
                        _localization.SetLanguage(early, early);
                    }

                    var clientConfig = await LoadClientConfigAsync(ct);
                    var available = MvxLanguageResolver.ParseAvailable(clientConfig);

                    var initial = MvxLanguageResolver.ResolveInitial(
                        clientConfig,
                        available,
                        new PlatformSettingsStore().GetLanguage(),
                        MvxDeviceLanguage.Detect());

                    _localization.SetLanguage(
                        initial,
                        MvxLanguageResolver.ResolveFallback(clientConfig, available, initial));

                    bootstrapView = await LoadBootstrapViewAsync(ct);
                    session = new BootstrapSession();
                    session.AttachBootstrapView(bootstrapView);

                    await BuildRunner(bootstrapView, clientConfig, session).RunAsync(ct);

                    // 引导成功：销毁引导界面，但 Host 会话保留给应用运行期，直到下次重启/退出。
                    session.DisposeBootstrapView();
                    bootstrapView = null;
                    _activeSession = session;
                    session = null;
                    return;
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    await SafeDisposeAttemptAsync(session, bootstrapView);
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Mvx] StartAsync failed: {ex}");

                    // 引导界面还在，先确保能把失败对话框弹出来
                    if (bootstrapView is null)
                    {
                        await SafeDisposeAttemptAsync(session, null);
                        QuitApplication();
                        return;
                    }

                    bool retry;
                    try
                    {
                        retry = await AskRetryAsync(bootstrapView, ex, ct);
                    }
                    catch (OperationCanceledException)
                    {
                        await SafeDisposeAttemptAsync(session, bootstrapView);
                        throw;
                    }

                    await SafeDisposeAttemptAsync(session, bootstrapView);
                    session = null;
                    bootstrapView = null;

                    if (!retry)
                    {
                        QuitApplication();
                        return;
                    }

                    Debug.Log("[Mvx] 用户选择重试，重新开始引导流程");
                }
            }
        }

        private async Task DisposeActiveSessionAsync()
        {
            var session = _activeSession;
            _activeSession = null;
            if (session == null)
                return;

            try
            {
                await session.DisposeAsync();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Mvx] Dispose active session failed: {ex}");
            }
        }

        private static async Task SafeDisposeAttemptAsync(
            BootstrapSession? session,
            IMvxBootstrapView? bootstrapView)
        {
            if (session != null)
            {
                try
                {
                    await session.DisposeAsync();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Mvx] Dispose bootstrap session failed: {ex}");
                }

                return;
            }

            if (bootstrapView == null)
                return;

            try
            {
                bootstrapView.Dispose();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Mvx] Dispose bootstrap view failed: {ex}");
            }
        }

        private Transform EnsureUiRoot()
        {
            if (uiRoot != null)
            {
                return uiRoot;
            }

            var root = new GameObject("UIRoot", typeof(RectTransform));
            DontDestroyOnLoad(root);
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            {
                root.AddComponent<EventSystem>();
                root.AddComponent<StandaloneInputModule>();
            }
            uiRoot = root.transform;
            return uiRoot;
        }
        
        private async Task<IMvxBootstrapView> LoadBootstrapViewAsync(CancellationToken ct)
        {
            var resourcePath = string.IsNullOrWhiteSpace(_config.bootstrapViewResource)
                ? "BootstrapView"
                : _config.bootstrapViewResource;

            ct.ThrowIfCancellationRequested();
            var resource = await MvxBootstrapUtil.LoadResourceAsync<GameObject>(resourcePath, ct);
            var instance = GameObject.Instantiate(resource);
            if (instance == null)
            {
                throw new InvalidOperationException("Failed to instantiate BootstrapView");
            }

            try
            {
                if (instance.transform.parent == null)
                {
                    DontDestroyOnLoad(instance);
                }

                if (instance.transform is not RectTransform rectTransform)
                {
                    throw new InvalidOperationException("Failed to get RectTransform for BootstrapView");
                }

                return rectTransform.GetComponent<IMvxBootstrapView>()
                       ?? throw new InvalidOperationException("BootstrapView 缺少 IMvxBootstrapView 组件");
            }
            catch
            {
                UnityEngine.Object.Destroy(instance);
                throw;
            }
        }

        /// <summary>把异常转成一次用户交互，返回是否重试。取消时返回的 Task 会以取消结束。</summary>
        private async Task<bool> AskRetryAsync(IMvxBootstrapView view, Exception ex, CancellationToken ct)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = ct.Register(() => tcs.TrySetCanceled(ct));

            string detail;
            if (ex is MvxBootstrapException be)
                detail = $"{_localization.Translate(MvxL10n.FailedDetail, be.StepName)}\n{be.InnerException?.Message ?? be.Message}";
            else
                detail = ex.Message;

            view.SetContent(_localization.Translate(MvxL10n.FailedTitle));
            view.ShowConfirm(
                _localization.Translate(MvxL10n.FailedTitle),
                detail,
                _localization.Translate(MvxL10n.CommonRetry),
                _localization.Translate(MvxL10n.CommonExit),
                result => tcs.TrySetResult(result));

            return await tcs.Task;
        }

        private static void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            _destroyed = true;
            if (ReferenceEquals(Instance, this))
                Instance = null;

            CancelCurrentRun();
            _ = ShutdownAsync();
        }

        private void OnApplicationQuit()
        {
            Debug.Log("[Mvx] OnApplicationQuit...");
            _destroyed = true;
            CancelCurrentRun();
            _ = ShutdownAsync();
        }

        private async Task ShutdownAsync()
        {
            try
            {
                await _runGate.WaitAsync();
                try
                {
                    CancelCurrentRun();
                    await DisposeActiveSessionAsync();
                }
                finally
                {
                    _runGate.Release();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] Shutdown failed: {ex}");
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Test Hot Restart")]
        public async void TestHotRestart()
        {
            try
            {
                Debug.Log("[RestartTest] ==== 开始热重启 ====");
                await RestartAsync();
                Debug.Log("[RestartTest] ==== 热重启完成 ====");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[RestartTest] 热重启失败: {ex}");
            }
        }

        [ContextMenu("Test Hot Restart x10 (Leak Stress)")]
        public async void TestHotRestartStress()
        {
            try
            {
                Debug.Log("[LeakTest] ==== 开始连续热重启 10 次 ====");
                for (int i = 0; i < 10; i++)
                {
                    await RestartAsync();
                    Debug.Log($"[LeakTest] 第 {i + 1} 次热重启完成");
                }

                Debug.Log("[LeakTest] ==== 连续热重启结束 ====");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LeakTest] 热重启压测失败: {ex}");
            }
        }
#endif
        // ── IMvxCoroutineRunner ──
        public Coroutine Run(IEnumerator routine) => StartCoroutine(routine);

        public void Stop(Coroutine? routine)
        {
            if (routine != null)
                StopCoroutine(routine);
        }
        
        public event Action<MvxFrameTime>? Updated;

        private void Update()
        {
            Updated?.Invoke(new MvxFrameTime(Time.deltaTime, Time.unscaledDeltaTime));
        }
        
        private static async Task<MvxClientConfig> LoadClientConfigAsync(CancellationToken ct)
        {
            var textAsset = await MvxBootstrapUtil.LoadResourceAsync<TextAsset>(
                MvxClientConfig.ResourceName, ct);

            try
            {
                MvxClientConfig config;
                try
                {
                    config = JsonUtility.FromJson<MvxClientConfig>(textAsset.text);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("ClientConfig 解析失败。", ex);
                }

                if (config == null)
                    throw new InvalidOperationException("ClientConfig 解析结果为空。");

                MvxClientConfigValidator.Validate(config);
                return config;
            }
            finally
            {
                MvxBootstrapUtil.UnloadAsset(textAsset);
            }
        }

    }
}
