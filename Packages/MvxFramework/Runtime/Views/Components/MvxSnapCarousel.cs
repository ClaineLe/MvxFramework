using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Components
{
#nullable enable
    /// <summary>
    /// 关卡轮播：拖动切换 + 松手吸附居中 + 距离缩放（居中 1、两侧 0.7）。
    /// 挂载：Prefab 的 Content（levelLayout）节点；Viewport 默认取父节点。
    /// 拖拽事件由卡片 Image 冒泡到本组件；本组件会关闭 ScrollRect 并自行处理。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MvxSnapCarousel : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("节点")]
        [SerializeField] private RectTransform? _viewport;   // 可视区，留空取父节点

        [Header("缩放")]
        [SerializeField] private float _centerScale = 1f;
        [SerializeField] private float _sideScale   = 0.7f;

        [Header("吸附")]
        [SerializeField] private float _snapDuration = 0.22f;

        [Header("越界")]
        [Tooltip("是否允许拖出边界；松手后仍会吸附回最近的卡片")]
        [SerializeField] private bool _allowOverscroll = false;

        [Tooltip("越界阻尼强度 = 越界位移的理论上限（像素）。越大越跟手，越小越难越界")]
        [SerializeField] private float _overscrollStrength = 120f;

        private RectTransform[] _items = Array.Empty<RectTransform>();
        private int _current = -1;
        private int _target  = -1;

        private float _step;
        private float _minX, _maxX;

        private bool  _bound;
        private bool  _dragging;
        private bool  _tweening;
        private float _dragStartLocalX;
        private float _contentStartX;
        private float _tweenFrom, _tweenTo, _tweenT;

        public int CurrentIndex => _current;

        /// <summary>选中索引变化（吸附完成 / 箭头 / SnapTo）。</summary>
        public event Action<int>? SelectionChanged;

        private RectTransform? _content;
        private RectTransform Content => _content ??= this.transform as RectTransform ?? throw new Exception("Content 未找到");

        private void Awake()
        {
            if (_viewport == null) _viewport = this.transform.parent as RectTransform;

            var scroll = GetComponentInParent<ScrollRect>();
            if (scroll != null) scroll.enabled = false;      // 自研拖拽

            var mask = _viewport != null ? _viewport.GetComponent<RectMask2D>() : null;
            if (mask != null) mask.enabled = true;           // 裁剪溢出卡片
        }

        /// <summary>装配卡片。items 顺序必须与数据顺序一致。</summary>
        public void Bind(RectTransform[] items, int initialIndex)
        {
            _items = items ?? Array.Empty<RectTransform>();
            _bound = _items.Length > 0;
            if (!_bound) { _current = _target = -1; return; }

            ApplyEdgePadding();
            RebuildLayout();
            Measure();

            SetImmediate(Mathf.Clamp(initialIndex < 0 ? 0 : initialIndex, 0, _items.Length - 1));
            ApplyScales();
        }

        /// <summary>居中到第 index 张卡片。</summary>
        public void SnapTo(int index, bool animate = true)
        {
            if (!_bound) return;
            index = Mathf.Clamp(index, 0, _items.Length - 1);
            if (_tweening && _target == index) return;       // 已在去向该卡，忽略回环

            var to = AbsoluteTargetX(index);
            _target = index;

            if (!animate || Mathf.Approximately(to, Content.anchoredPosition.x))
            {
                _tweening = false;
                Content.anchoredPosition = new Vector2(to, Content.anchoredPosition.y);
                SetCurrent(index);
                ApplyScales();
                return;
            }

            _tweenFrom = Content.anchoredPosition.x;
            _tweenTo   = to;
            _tweenT    = 0f;
            _tweening  = true;
            SetCurrent(index);                                // 先回传，UI 跟手
        }

        // ── 拖拽 ────────────────────────────────────────────────
        public void OnBeginDrag(PointerEventData e)
        {
            if (!_bound) return;
            _dragging = true;
            _tweening = false;
            ToLocalX(e, out _dragStartLocalX);
            _contentStartX = Content.anchoredPosition.x;
        }

        public void OnDrag(PointerEventData e)
        {
            if (!_bound || !_dragging) return;
            ToLocalX(e, out var localX);
            var raw = _contentStartX + (localX - _dragStartLocalX);
            Content.anchoredPosition = new Vector2(ApplyOverscroll(raw), Content.anchoredPosition.y);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!_bound || !_dragging) return;
            _dragging = false;
            SnapTo(NearestIndex());
        }

        // ── 每帧表现 ────────────────────────────────────────────
        private void LateUpdate()
        {
            if (!_bound) return;

            if (_tweening)
            {
                _tweenT += Time.unscaledDeltaTime / Mathf.Max(0.0001f, _snapDuration);
                var k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_tweenT));
                Content.anchoredPosition = new Vector2(
                    Mathf.Lerp(_tweenFrom, _tweenTo, k), Content.anchoredPosition.y);

                if (_tweenT >= 1f)
                {
                    _tweening = false;
                    Content.anchoredPosition = new Vector2(_tweenTo, Content.anchoredPosition.y);
                    SetCurrent(_target);
                }
            }

            ApplyScales();
        }

        // ── 内部 ────────────────────────────────────────────────
        private void SetImmediate(int index)
        {
            _tweening = false;
            _target = _current = index;
            Content.anchoredPosition = new Vector2(AbsoluteTargetX(index), Content.anchoredPosition.y);
        }

        private void SetCurrent(int index)
        {
            if (_current == index) return;
            _current = index;
            SelectionChanged?.Invoke(index);
        }

        private int NearestIndex()
        {
            var best = 0;
            var bestAbs = float.MaxValue;
            for (var i = 0; i < _items.Length; i++)
            {
                var d = Mathf.Abs(DistanceToCenter(_items[i]));
                if (d < bestAbs) { bestAbs = d; best = i; }
            }
            return best;
        }

        private void ApplyEdgePadding()
        {
            // 首尾也能居中：内容左右各留 (viewportWidth - itemWidth)/2
            if (_viewport == null || !Content.TryGetComponent<HorizontalLayoutGroup>(out var hlg))
                return;

            var pad = Mathf.Max(0f, (_viewport.rect.width - _items[0].rect.width) * 0.5f);
            var rounded = Mathf.RoundToInt(pad);
            hlg.padding.left = rounded;
            hlg.padding.right = rounded;
        }

        private float ResolveStep()
        {
            if (_items.Length == 0) return 0f;

            // 步长 = 卡片宽 + spacing（不依赖卡片是否已就位）
            if (Content.TryGetComponent<HorizontalLayoutGroup>(out var hlg))
                return Mathf.Max(1f, _items[0].rect.width + hlg.spacing);

            if (_items.Length > 1)
            {
                var d = Mathf.Abs(DistanceToCenter(_items[1]) - DistanceToCenter(_items[0]));
                if (d > 0.01f) return d;
            }
            return Mathf.Max(1f, _items[0].rect.width);
        }

        private void Measure()
        {
            var n = _items.Length;
            if (n == 0) return;

            _step = ResolveStep();

            var a = AbsoluteTargetX(0);        // 首张居中位（绝对锚点）
            _maxX = a;
            _minX = a - (n - 1) * _step;       // 末张居中位 = 锚点 - (n-1)*步长，永远不会塌成 0 宽
            if (_minX > _maxX) (_minX, _maxX) = (_maxX, _minX);
        }

        private void RebuildLayout()
        {
            Canvas.ForceUpdateCanvases();
            if (_content != null) LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
        }


        private void ApplyScales()
        {
            if (!_bound || _step <= 0f) return;
            for (var i = 0; i < _items.Length; i++)
            {
                var item = _items[i];
                if (item == null) continue;

                var d = Mathf.Abs(DistanceToCenter(item)) / _step;
                var s = Mathf.Lerp(_sideScale, _centerScale, 1f - Mathf.Clamp01(d));
                var z = item.localScale.z;
                item.localScale = new Vector3(s, s, Mathf.Approximately(z, 0f) ? 1f : z);
            }
        }

        /// <summary>把第 index 张卡居中所需的 Content.anchoredPosition.x（绝对）。</summary>
        private float AbsoluteTargetX(int index)
        {
            if (index < 0 || index >= _items.Length || _viewport == null)
                return Content.anchoredPosition.x;

            var delta = DistanceToCenter(_items[index]);
            // Content 与 Viewport 同父坐标系，右移该偏移即可把卡片拉回中心
            return Content.anchoredPosition.x + delta;
        }

        /// <summary>卡片中心相对视口中心的有符号 X 偏移（视口局部单位，向右为正）。</summary>
        private float DistanceToCenter(RectTransform item)
        {
            var vp = _viewport!;
            var vCenter = vp.TransformPoint(vp.rect.center);
            var iCenter = item.TransformPoint(item.rect.center);
            return vp.InverseTransformVector(vCenter - iCenter).x;
        }

        private void ToLocalX(PointerEventData e, out float localX)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _viewport, e.position, EventCamera(), out var p);
            localX = p.x;
        }

        private Camera? EventCamera()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null) return null;
            return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }
        
        private float ApplyOverscroll(float x)
        {
            if (!_allowOverscroll)
                return Mathf.Clamp(x, _minX, _maxX);

            if (x > _maxX) return _maxX + Damp(x - _maxX);
            if (x < _minX) return _minX - Damp(_minX - x);
            return x;
        }

        private float Damp(float over)
        {
            var strength = Mathf.Max(1f, _overscrollStrength);
            return over * strength / (over + strength);
        }

    }
}
