using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Hosting;
using MvvmCross.Localization;
using MvvmCross.Logging;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Localization;
using TMPro;
using UnityEngine;

namespace MvxFramework.Runtime.Views.Components
{
#nullable enable
    [DisallowMultipleComponent]
    public class MvxText : TextMeshProUGUI
    {
        [SerializeField, Tooltip("本地化 key。绑定这个属性即按 key 显示；绑定 text 则原样显示")]
        private string localizeKey = string.Empty;

        [SerializeField, Tooltip("可选：覆盖业务全局字体 key。留空=使用业务 fallback 字体。")]
        private string languageFontKey = string.Empty;

        private IMvxFontProvider? _fontProvider;

        /// <summary>
        /// 语言字体 key。留空表示使用业务 fallback 字体。
        /// </summary>
        public string LanguageFontKey
        {
            get => languageFontKey;
            set
            {
                var key = value ?? string.Empty;
                if (string.Equals(languageFontKey, key, StringComparison.Ordinal))
                    return;

                languageFontKey = key;
                ApplyLanguageFont();
            }
        }

        
        private IMvxTextProvider? _textProvider;

        /// <summary>
        /// 本地化 key。赋值即翻译并写入 text；空串表示“不本地化，text 由外部直接给”。
        /// </summary>
        public string LocalizeKey
        {
            get => localizeKey;
            set
            {
                var key = value ?? string.Empty;
                if (string.Equals(localizeKey, key, StringComparison.Ordinal))
                    return;

                localizeKey = key;
                ApplyLocalization();
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
#if UNITY_EDITOR
            FixEditorShader();
#endif
            ApplyLocalization();          // 重进界面 / 语言已切换 → 补一次
        }
        
#if UNITY_EDITOR
        /// <summary>
        /// 编辑器里加载 Android / iOS 的 AB 时，bundle 内的 TMP shader 是按目标平台图形 API 编译的，
        /// 在本机（D3D11/Metal）不可用，表现为所有文字不渲染。
        /// 这里仅编辑器下换成本机工程的同名 shader，用于验证 Android 资源链路。
        /// </summary>
        private void FixEditorShader()
        {
            var shader = Shader.Find("TextMeshPro/Distance Field");
            if (shader == null) return;

            var changed = false;

            // 字体资产上的共享材质：使用该字体的所有文本都会受影响
            var fontMaterial = font != null ? font.material : null;
            if (fontMaterial != null && !ReferenceEquals(fontMaterial.shader, shader))
            {
                Debug.LogWarning($"[Mvx] TMP shader 兜底(字体)：{fontMaterial.shader?.name ?? "null"} → {shader.name}");
                fontMaterial.shader = shader;
                changed = true;
            }

            // 组件实际使用的材质，可能是独立材质而非 font.material
            if (m_sharedMaterial != null && !ReferenceEquals(m_sharedMaterial.shader, shader))
            {
                Debug.LogWarning($"[Mvx] TMP shader 兜底(文本)：{m_sharedMaterial.shader?.name ?? "null"} → {shader.name}");
                m_sharedMaterial.shader = shader;
                changed = true;
            }

            // 材质 shader 变了必须重建，否则这一帧仍用旧材质绘制
            if (changed)
                SetMaterialDirty();
        }

#endif
        
        protected override void OnDisable()
        {
            UnsubscribeFontProvider();
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            UnsubscribeFontProvider();
            base.OnDestroy();
        }

        private void OnLocalizationChanged() => ApplyLocalization();

        private void ApplyLocalization()
        {
            if (!isActiveAndEnabled) return;

            if (!string.IsNullOrEmpty(localizeKey) && EnsureTextProvider() && _textProvider != null)
                text = _textProvider.Translate(localizeKey);

            ApplyLanguageFont();
        }
        
        private void OnFontChanged(string? key)
        {
            var currentKey = string.IsNullOrWhiteSpace(languageFontKey)
                ? null
                : languageFontKey;

            if (string.Equals(key, currentKey, StringComparison.Ordinal))
                ApplyLanguageFont();
        }

        private bool EnsureFontProvider()
        {
            if (_fontProvider != null)
                return true;

            _fontProvider = MvxHost.Current?.Services.GetService<IMvxFontProvider>();
            if (_fontProvider == null)
                return false;

            _fontProvider.FontChanged -= OnFontChanged;
            _fontProvider.FontChanged += OnFontChanged;
            return true;
        }

        private void UnsubscribeFontProvider()
        {
            if (_fontProvider == null)
                return;

            _fontProvider.FontChanged -= OnFontChanged;
            _fontProvider = null;
        }

        private void ApplyLanguageFont()
        {
            if (!isActiveAndEnabled)
                return;

            if (!EnsureFontProvider() || _fontProvider == null)
                return;

            var cached = _fontProvider.GetCached(languageFontKey);
            if (cached != null)
            {
                ApplyFont(cached);
                return;
            }

            _ = LoadLanguageFontAsync(languageFontKey);
        }

        private async Task LoadLanguageFontAsync(string key)
        {
            if (_fontProvider == null)
                return;

            try
            {
                var asset = await _fontProvider.GetAsync(key);

                if (!isActiveAndEnabled)
                    return;

                if (!string.Equals(key, languageFontKey, StringComparison.Ordinal))
                    return;

                ApplyFont(asset);
            }
            catch (Exception ex)
            {
                MvxLogHost.GetLog<MvxText>()?.LogError(
                    ex, "[Mvx] 语言字体加载失败，已保留原字体：key={Key}",
                    string.IsNullOrWhiteSpace(key) ? "<fallback>" : key);
            }
        }

        private void ApplyFont(TMP_FontAsset asset)
        {
            if (ReferenceEquals(font, asset))
                return;

            font = asset;
            
            
#if UNITY_EDITOR
            FixEditorShader();
#endif
        }

        /// <summary>DI 可能晚于 OnEnable（Host 未就绪），所以拿到之前不做 resolved 缓存，每次重试。</summary>
        private bool EnsureTextProvider()
        {
            if (_textProvider != null) return true;
            var sp = MvxHost.Current?.Services;
            _textProvider = sp?.GetService<IMvxUnityTextProvider>() ?? sp?.GetService<IMvxTextProvider>();
            return _textProvider != null;
        }
    }
}
