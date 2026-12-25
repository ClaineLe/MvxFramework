#nullable enable
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Mvx/Mvx Slider")]
    [RequireComponent(typeof(RectMask2D))]
    public class MvxSlider : UIBehaviour
    {
        [FormerlySerializedAs("Value")]
        [FormerlySerializedAs("value")]
        [SerializeField, Range(0f, 1f)]
        [Tooltip("0 = 完全裁掉，1 = 完全显示")]
        private float _value;

        [FormerlySerializedAs("Fill")]
        [SerializeField]
        [Tooltip("被裁剪的填充节点，须是本节点的子节点；留空则用本节点自身")]
        private RectTransform? fill;

        private static readonly Vector3[] Corners = new Vector3[4];

        private RectMask2D? _mask;
        private Canvas? _rootCanvas;

        /// <summary>填充进度 0~1，写入立即生效（自动 clamp）。</summary>
        public float value
        {
            get => _value;
            set
            {
                var clamped = Mathf.Clamp01(value);
                if (Mathf.Approximately(_value, clamped)) return;
                _value = clamped;
                Apply();
            }
        }

        /// <summary>填充节点；null 时退化为本节点。</summary>
        public RectTransform? Fill
        {
            get => fill;
            set
            {
                if (fill == value) return;
                fill = value;
                Apply();
            }
        }

        private RectMask2D Mask => _mask != null ? _mask : _mask = GetComponent<RectMask2D>();

        protected override void OnEnable()
        {
            base.OnEnable();
            Apply();
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            _rootCanvas = null;      // 换 Canvas 就换了坐标空间
            Apply();
        }

        // 布局 / 动画 / Inspector 改动都要靠这里兜底；Apply 内部幂等，没变化不会写 padding
        private void LateUpdate() => Apply();

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            _value = Mathf.Clamp01(_value);
            Apply();
        }
#endif

        /// <summary>按 Fill 的几何位置重算 mask.padding.right。</summary>
        public void Apply()
        {
            var mask = Mask;
            if (mask == null) return;

            var canvas = ResolveRootCanvas();
            if (canvas == null) return;                       // 不在 Canvas 下：没有裁剪语义

            var canvasTransform = canvas.transform;
            var maskRect = GetCanvasRect(mask.rectTransform, canvasTransform);
            if (maskRect.width <= 0f) return;                 // 还没布局完

            var fillRt = fill != null ? fill : (RectTransform)transform;
            var fillRect = GetCanvasRect(fillRt, canvasTransform);

            // value = 0 → 裁剪右边界贴 Fill 左边缘；value = 1 → 贴 Fill 右边缘
            var visibleRight = Mathf.Lerp(fillRect.xMin, fillRect.xMax, _value);
            var targetRight  = maskRect.xMax - visibleRight;

            // 裁剪矩形为空时 uGUI 会 DisableRectClipping()，内容反而全部显示：
            // 这里下限收到 0、上限留 0.25px 亚像素，保证“归零”不会反噬。
            var maxRight = Mathf.Max(0f, maskRect.width - 0.25f);
            targetRight = Mathf.Clamp(targetRight, 0f, maxRight);

            var padding = mask.padding;                       // (x=Left, y=Bottom, z=Right, w=Top)
            if (Mathf.Approximately(padding.z, targetRight)) return;

            padding.z = targetRight;
            mask.padding = padding;
        }

        private static Rect GetCanvasRect(RectTransform rt, Transform canvasTransform)
        {
            rt.GetWorldCorners(Corners);                      // [0] = 左下，[2] = 右上
            var min = canvasTransform.InverseTransformPoint(Corners[0]);
            var max = canvasTransform.InverseTransformPoint(Corners[2]);
            return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
        }

        /// <summary>与 RectMask2D 内部一致：取最外层的 Canvas。</summary>
        private Canvas? ResolveRootCanvas()
        {
            if (_rootCanvas != null) return _rootCanvas;

            Canvas? top = null;
            for (var t = transform; t != null; t = t.parent)
            {
                var canvas = t.GetComponent<Canvas>();
                if (canvas == null) continue;
                top = canvas;
                if (canvas.isRootCanvas) break;
            }

            _rootCanvas = top;
            return top;
        }
    }
}
