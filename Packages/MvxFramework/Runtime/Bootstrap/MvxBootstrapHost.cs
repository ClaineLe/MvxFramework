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

        private bool _disposed;
        private readonly MvxUnityTextProvider _localization = new();
        private CancellationTokenSource? _cts;
        private EPlayMode _resourcePlayMode;
        private IMvxBootstrapView? _bootstrapView;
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

            _ = StartAsync();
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

        private MvxBootstrapRunner BuildRunner(IMvxBootstrapView bootstrapView, MvxClientConfig clientConfig)
        {
            var bootstrapRunner = new MvxBootstrapRunner(bootstrapView);
            bootstrapRunner.Blackboard.Set<IMvxCoroutineRunner>(this);
            bootstrapRunner.Blackboard.Set<IMvxUpdateSource>(this);
            bootstrapRunner.Blackboard.Set<IMvxTextProvider>(_localization);
            bootstrapRunner.Blackboard.Set(clientConfig);
            bootstrapRunner.Blackboard.Set(_resourcePlayMode);
            bootstrapRunner.Blackboard.Set<IMvxUnitySettings>(_config.CreateSettings());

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
        
        private Transform EnsureUiRoot()
        {
            if (uiRoot != null)
            {
                return uiRoot;
            }

            var root = new GameObject("UIRoot", typeof(RectTransform));
            DontDestroyOnLoad(root);
            root.AddComponent<EventSystem>();
            root.AddComponent<StandaloneInputModule>();
            uiRoot = root.transform;
            return uiRoot;
        }
        
        private async Task<IMvxBootstrapView> LoadBootstrapView()
        {
            var resourcePath = string.IsNullOrWhiteSpace(_config.bootstrapViewResource)
                ? "BootstrapView"
                : _config.bootstrapViewResource;
            var resource = await MvxBootstrapUtil.LoadResourceAsync<GameObject>(resourcePath);
            var instance = GameObject.Instantiate(resource);
            if (instance == null)
            {
                throw new InvalidOperationException("Failed to instantiate BootstrapView");
            }

            if (instance.transform.parent == null)
            {
                DontDestroyOnLoad(instance);
            }

            var rectTransform = instance.transform as RectTransform;
            if (rectTransform == null)
            {
                throw new InvalidOperationException("Failed to get RectTransform for BootstrapView");
            }

            return rectTransform.GetComponent<IMvxBootstrapView>();
        }


        public async Task StartAsync()
        {
            while (true)
            {
                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                var ct = _cts.Token;

                try
                {
                    await DisposeHostAsync();

                    if (YooAssets.IsInitialized)
                        YooAssets.Destroy();

                    _disposed = false;

                    _bootstrapView ??= await LoadBootstrapView();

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

                    await BuildRunner(_bootstrapView, clientConfig).RunAsync(ct);

                    // 引导完成：移除引导界面并退出重试循环
                    _bootstrapView.Dispose();
                    _bootstrapView = null;
                    return;
                }
                catch (OperationCanceledException)
                {
                    _bootstrapView?.Dispose();
                    _bootstrapView = null;
                    await DisposeHostAsync();
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Mvx] StartAsync failed: {ex}");

                    // 引导界面还在，先确保能把失败对话框弹出来
                    if (_bootstrapView is null)
                    {
                        await DisposeHostAsync();
                        QuitApplication();
                        return;
                    }

                    var retry = await AskRetryAsync(_bootstrapView, ex);

                    try
                    {
                        await DisposeHostAsync();
                    }
                    catch (Exception cleanupEx)
                    {
                        Debug.LogWarning($"[Mvx] DisposeHostAsync failed: {cleanupEx}");
                    }

                    _bootstrapView.Dispose();
                    _bootstrapView = null;

                    if (!retry)
                    {
                        QuitApplication();
                        return;
                    }

                    Debug.Log("[Mvx] 用户选择重试，重新开始引导流程");
                }
            }
        }

        /// <summary>把异常转成一次用户交互，返回是否重试。</summary>
        private Task<bool> AskRetryAsync(IMvxBootstrapView view, Exception ex)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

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
            return tcs.Task;
        }

        private static void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private async Task DisposeHostAsync()
        {
            var services = MvxHost.Current?.Services;
            var resourceLoader = services?.GetService<IMvxUnityResourceLoader>();

            if (services is not null)
            {
                // 显式释放：保证它先于 layerHost/loader 的销毁，且不依赖容器内部逆序。
                // 注意：若本实例尚未被创建，这里会创建一个（空订阅）再释放，属可接受开销。
                try
                {
                    services.GetService<MvxSpriteAtlasRequestHandler>()?.Dispose();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Mvx] AtlasHandler dispose failed: {ex.Message}");
                }
            }

            var presenter = services?.GetService<IMvxViewPresenter>();
            if (presenter is not null)
            {
                try
                {
                    await presenter.ChangePresentation(new MvxEngineClearPresentationHint());
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Mvx] ClearPresentation failed: {ex.Message}");
                }
            }

            DisposeHost();

            await Task.Yield();

            if (resourceLoader is not null)
            {
                try
                {
                    await resourceLoader.UnloadAllAsync();
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Mvx] UnloadAllAsync failed: {ex.Message}");
                }
            }
        }


        private void DisposeHost()
        {
            if (_disposed)
                return;
            _disposed = true;

            (MvxHost.Current as IDisposable)?.Dispose();
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            DisposeHost();

            if (YooAssets.IsInitialized)
                YooAssets.Destroy();
        }

        private void OnApplicationQuit()
        {
            Debug.Log("[Mvx] OnApplicationQuit...");
            DisposeHost();
        }

#if UNITY_EDITOR
        [ContextMenu("Test Hot Restart")]
        public async void TestHotRestart()
        {
            Debug.Log("[RestartTest] ==== 开始热重启 ====");
            await StartAsync();
            Debug.Log("[RestartTest] ==== 热重启完成 ====");
        }

        [ContextMenu("Test Hot Restart x10 (Leak Stress)")]
        public async void TestHotRestartStress()
        {
            Debug.Log("[LeakTest] ==== 开始连续热重启 10 次 ====");
            for (int i = 0; i < 10; i++)
            {
                await StartAsync();
                Debug.Log($"[LeakTest] 第 {i + 1} 次热重启完成");
                await Task.Yield();
            }

            Debug.Log("[LeakTest] ==== 连续热重启结束 ====");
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