#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Hosting;
using MvvmCross.Plugin.Localization;
using MvxFramework.Runtime.EngineAssets;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Components
{
    /// <summary>
    /// 多语言 Image。
    /// <para>SpriteName 约定格式：<c>"{atlasName}#{spriteName}"</c>（例：<c>"IconSrpiteAtlas#btn_zjm_jp"</c>）。</para>
    /// <para>isLocalization = true 时，加载键变为 <c>"{lang}_{atlasName}#{spriteName}"</c>，
    /// 语言只加在图集名之前；false 时原样使用。</para>
    /// 加载生命周期对标 MvxImageSpriteTargetBinding：key 去重 / 取消 / 销毁丢弃 / 引用计数释放。
    /// <para>加载失败不再静默、也不自旋重试：直接抛 <see cref="InvalidOperationException"/>，把资源/配置问题暴露出来。</para>
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Mvx/Mvx Image")]
    public class MvxImage : Image
    {
        [Tooltip("格式: {atlasName}#{spriteName}，例如 IconSpriteAtlas#btn_zjm_jp")]
        [SerializeField] private string spriteName = string.Empty;

        [Tooltip("本地化图：加载键会在图集名前拼上当前语言")]
        [SerializeField] private bool isLocalization;

        [Tooltip("加载完成后，重置大小")]
        [SerializeField] private bool whenLoadedWithNativeSize;
        
        [Header("Gray")]
        [SerializeField, Tooltip("是否启用灰度功能。关闭时不创建任何材质，零开销且可与普通 Image 合批")]
        private bool enableGray;

        [SerializeField, Range(0f, 1f), Tooltip("灰度强度：0=原色，1=纯灰；仅 enableGray 时生效")]
        private float gray = 0f;

        private Shader? _grayShader;

        private Material? _grayMat;
        private static readonly int GrayId = Shader.PropertyToID("_Gray");

        private IMvxSpriteLoader?    _spriteLoader;
        private IMvxLanguageService? _languageService;
        private bool _resolved;

        private CancellationTokenSource? _cts;   // 在途加载（null = 无）
        private string? _currentKey;             // 我持有一个引用的“加载键”
        private string? _failedKey;              // 最近一次失败的键：同键不重复加载/抛

        /// <summary>
        /// 图标键，格式 <c>"{atlasName}#{spriteName}"</c>。设置即触发异步加载；空串 = 清空。
        /// </summary>
        public string SpriteName
        {
            get => spriteName;
            set
            {
                if (string.Equals(spriteName, value ?? string.Empty, StringComparison.Ordinal))
                    return;

                spriteName = value ?? string.Empty;
                _failedKey = null;      // 键变了，允许重新尝试
                RequestLoad();
            }
        }

        /// <summary>是否本地化图（true 时加载键拼语言前缀）。运行时切换会触发重载。</summary>
        public bool IsLocalization
        {
            get => isLocalization;
            set
            {
                if (isLocalization == value) return;
                isLocalization = value;
                _failedKey = null;      // 键构成变了，允许重新尝试
                RequestLoad();
            }
        }
        
        /// <summary>灰度功能总开关。false 时不创建材质，零开销。</summary>
        public bool EnableGray
        {
            get => enableGray;
            set
            {
                if (enableGray == value) return;
                enableGray = value;
                ApplyGray();
            }
        }

        /// <summary>灰度强度 0~1（0=原色，1=纯灰）。仅在 EnableGray 为 true 时生效。</summary>
        public float Gray
        {
            get => gray;
            set
            {
                value = Mathf.Clamp01(value);
                if (Mathf.Approximately(gray, value)) return;
                gray = value;
                ApplyGray();
            }
        }
        
        private void ApplyGray()
        {
            // 功能关闭，或强度为 0：还原默认材质并释放实例（恢复合批）
            if (!enableGray || gray <= 0f)
            {
                ReleaseGrayMaterial();
                return;
            }

            if (_grayShader == null)
            {
                _grayShader = Shader.Find("Mvx/UI/Gray");
                if (_grayShader == null)
                {
                    Debug.LogWarning("[MvxImage] 已启用灰度但未指定 grayShader");
                    return;
                }
            }

            if (_grayMat == null)
            {
                _grayMat = new Material(_grayShader) { hideFlags = HideFlags.DontSave };
                material = _grayMat;                 // 赋值会触发一次 Canvas 重建
            }

            _grayMat.SetFloat(GrayId, gray);         // 只改数值：不再触发重建
        }

        private void ReleaseGrayMaterial()
        {
            if (_grayMat == null) return;
            if (material == _grayMat) material = null;

            if (Application.isPlaying) Destroy(_grayMat);
            else                        DestroyImmediate(_grayMat);

            _grayMat = null;
        }

        #region Unity 生命周期

        protected override void Start()
        {
            base.Start();
            RequestLoad();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            RequestLoad();
            ApplyGray();
        }

        protected override void OnDisable()
        {
            if (_languageService != null)
                _languageService.LanguageChanged -= OnLanguageChanged;

            //CancelInFlight();
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            if (_languageService != null)
                _languageService.LanguageChanged -= OnLanguageChanged;

            CancelInFlight();
            Clear();
            ReleaseGrayMaterial();
            base.OnDestroy();
        }

        #endregion

        #region 加载编排

        private void RequestLoad()
        {
            if (!isActiveAndEnabled) return;
            if (!EnsureServices()) return;
            SubscribeLanguage();

            if (string.IsNullOrEmpty(spriteName)) { Clear(); return; }

            if (_cts != null) return;                 // 有在途 → 交给续体补，避免并发

            var key = BuildLoadKey();
            if (string.Equals(_currentKey, key, StringComparison.Ordinal)) return;   // 已加载
            if (string.Equals(_failedKey,  key, StringComparison.Ordinal)) return;   // 已知失败：不重试

            BeginLoad(key);
        }

        /// <summary>
        /// 构造实际加载键：
        ///   isLocalization = true  → "{lang}_{atlasName}#{spriteName}"
        ///   isLocalization = false → "{atlasName}#{spriteName}"（原样）
        /// 语言只拼在图集名前面，'#' 右侧的 sprite 名保持不变。
        /// </summary>
        private string BuildLoadKey()
        {
            var addressKey = isLocalization ? $"{_languageService!.Current.ToString()}_{spriteName}" : spriteName;
            return addressKey;
        }

        /// <summary>即发即弃，但观察故障——否则异常会被 Task 吞掉（项目无全局 UnobservedTaskException 处理）。</summary>
        /// <summary>即发即弃，但观察故障——否则异常会被 Task 吞掉（项目无全局 UnobservedTaskException 处理）。</summary>
        private void BeginLoad(string key)
        {
            _ = RunLoadAsync(key);
        }

        /// <summary>主线程内的即发即弃包装：LoadAsync 的故障在这里捕获并记录，不跨线程。</summary>
        private async Task RunLoadAsync(string key)
        {
            try
            {
                await LoadAsync(key);
            }
            catch (Exception ex)
            {
                // 这里仍在主线程：await 未 ConfigureAwait(false)，续体由 UnitySynchronizationContext 回投
                Debug.LogException(ex);
            }
        }


        private async Task LoadAsync(string key)
        {
            var cts = new CancellationTokenSource();
            _cts = cts;

            try
            {
                Sprite? loaded;
                try
                {
                    loaded = await _spriteLoader!.LoadAsync(key, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    return;                     // 取消 = 正常路径（切 key/语言、禁用、销毁），不抛
                }

                // ★ 加载失败：记下失败键（避免自旋/重复），并直接抛，暴露资源/配置问题
                if (loaded == null)
                {
                    _failedKey = key;
                    if (this == null || cts.IsCancellationRequested) return;   // 已销毁/已取消：静默退出
                    throw new InvalidOperationException(
                        $"MvxImage 加载失败：'{key}'（图集或 sprite 不存在）");
                }

                // 加载期间 key/语言已变：丢弃本次结果并补一次（这条重试是必要的，别删）
                if (cts.IsCancellationRequested ||
                    !string.Equals(key, BuildLoadKey(), StringComparison.Ordinal))
                {
                    _spriteLoader!.Release(key);
                    RequestLoad();
                    return;
                }

                ApplyLoaded(loaded, key);
                RequestLoad();                  // 语言在加载期间变了 → 串行补一次
            }
            finally
            {
                // 无论成功/失败/抛异常，都要把在途句柄收干净，否则组件被卡死
                if (ReferenceEquals(_cts, cts))
                {
                    _cts = null;
                    cts.Dispose();
                }
            }
        }

        private void ApplyLoaded(Sprite loaded, string key)
        {
            sprite = loaded;
            if (string.Equals(_currentKey, key, StringComparison.Ordinal)) return;
            if (_currentKey != null) _spriteLoader?.Release(_currentKey);
            if (whenLoadedWithNativeSize) SetNativeSize();
            _currentKey = key;
        }

        private void Clear()
        {
            if (_currentKey == null) 
                return;

            _spriteLoader?.Release(_currentKey);
            _currentKey = null;
            sprite = null;
        }

        private void OnLanguageChanged(object? sender, MvxLanguage language)
        {
            _failedKey = null;      // 语言变了，加载键会变，允许重新尝试
            RequestLoad();          // isLocalization=false 时 BuildLoadKey 不变 → 不会重载
        }

        #endregion

        #region 服务 / 基础设施

        private void SubscribeLanguage()
        {
            if (_languageService == null) return;
            _languageService.LanguageChanged -= OnLanguageChanged;
            _languageService.LanguageChanged += OnLanguageChanged;
        }

        private bool EnsureServices()
        {
            if (_resolved) return true;

            var services = MvxHost.Current?.Services;
            if (services == null) return false;

            _spriteLoader    = services.GetService<IMvxSpriteLoader>();
            _languageService = services.GetService<IMvxLanguageService>();
            _resolved        = _spriteLoader != null && _languageService != null;
            return _resolved;
        }

        private void CancelInFlight()
        {
            var cts = _cts;
            _cts = null;
            if (cts == null) return;

            try { cts.Cancel(); } catch { /* ignored */ }
            cts.Dispose();
        }

        #endregion
        
#if UNITY_EDITOR
        // 编辑器里改 Inspector 值 / 脚本重载时触发；这是"改值即加载 shader"的开关
        protected override void OnValidate()
        {
            base.OnValidate();
            ApplyGray();
        }
#endif

    }
}
