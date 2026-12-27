#nullable enable
using System;
using MvxCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.Presenters.Attributes
{
    public class MvxEngineRootPresentationAttribute : MvxEnginePresentationAttribute
    {
        public string LayerName { get; }

        /// <summary>是否附加模态遮罩（≈ MVX Modal 呈现）。</summary>
        public bool Modal { get; set; }

        public bool Closeable { get; set; }

        /// <summary>
        /// 模态遮罩不透明度（0~1）。0 = 完全透明：看不到黑幕，但遮罩仍在，
        /// 拦截点击这件事由 <see cref="Modal"/> 决定，与透明度无关。
        /// 不写则沿用 <see cref="MvxModalMaskViewModel.DefaultAlpha"/>。
        /// </summary>
        public float MaskAlpha { get; set; } = MvxModalMaskViewModel.DefaultAlpha;

        public MvxEngineRootPresentationAttribute(string layerName)
            => LayerName = layerName ?? throw new ArgumentNullException(nameof(layerName));

        public override void Validate()
        {
            base.Validate();

            if (MaskAlpha < 0f || MaskAlpha > 1f)
                throw new ArgumentOutOfRangeException(nameof(MaskAlpha), MaskAlpha, "模态遮罩不透明度必须落在 [0, 1] 区间。");
        }
    }
}