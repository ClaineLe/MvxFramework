using System;
using System.Threading.Tasks;
using MvxCross.ViewModels;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.ViewModels;
using MvxFramework.Runtime.Views;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxCross.Views
{
    #nullable enable
    public class MvxModalMaskView : MvxEngineView<MvxModalMaskViewModel>, IMvxNestedEngineView
    {
        public IMvxEngineView ParentView { get; set; }
          private const string ViewPortKey = "viewPort";
        private const float Gap = 24f;//文本顶边与窗口底边之间的间距（像素）。0 = 完全贴上。

        private RectTransform? _maskRect;   // 遮罩根：坐标空间 + 下边界（Stretch 后=全屏）
        private RectTransform? _viewport;   // 目标窗口（来自 ParentView）
        private RectTransform? _descRect;   // emptyTouchDesc
        
        protected override void OnBindProcess(MvxViewBindingSet<MvxModalMaskViewModel> setter)
        {
            base.OnBindProcess(setter);

            if (this.ViewModel == null)
                throw new ArgumentNullException(nameof(ViewModel));
            
            setter.Bind<MvxButton>("btnEmpty")
                .To(vm => vm.CloseCommand);
            
            setter.Bind<Graphic>("graphicMask")
                .For(MvxUnityPropertyBinding.Graphic_Alpha)
                .To(vm => vm.Alpha);
            
            if (VisualNode is MvxUnityVisualNode unityVisualNode)
                _maskRect  = unityVisualNode.transform as RectTransform;

            var txtTouchDesc = Require<MvxText>("emptyTouchDesc"); 
            _descRect = txtTouchDesc.rectTransform;
            _descRect?.gameObject.SetActive(this.ViewModel.Closeable);
            txtTouchDesc.text = this.ViewModel?.EmptyTouchDesc;
        }

        protected override async Task OnViewWillAppear()
        {
            await base.OnViewWillAppear();
            
            _viewport = ResolveViewport();
            ViewPortAdapter();
        }

        protected void ViewPortAdapter()
        {
            if (_maskRect == null || _viewport == null || _descRect == null) return;

            var corners = new Vector3[4];
            _viewport.GetWorldCorners(corners);
            var winBL = _maskRect.InverseTransformPoint(corners[0]);
            var winTR = _maskRect.InverseTransformPoint(corners[2]);

            var mask = _maskRect.rect;
            var size = _descRect.rect.size;
            var p    = _descRect.pivot;

            var cx = (winBL.x + winTR.x) * 0.5f;
            var x  = cx + size.x * (0.5f - p.x);

            var topY = winBL.y - Gap;
            var y    = topY - size.y * (1f - p.y);

            x = Mathf.Clamp(x, mask.xMin + size.x * p.x, mask.xMax - size.x * (1f - p.x));
            y = Mathf.Clamp(y, mask.yMin + size.y * p.y, mask.yMax - size.y * (1f - p.y));

            _descRect.localPosition = new Vector3(x, y, 0f);
        }
        
        private RectTransform? ResolveViewport()
        {
            if (ParentView?.VisualNode is not MvxUnityVisualNode popup)
                return null;

            // 弹窗变量表里的 viewPart
            if (popup.GetVariable<IMvxVisualNode>(ViewPortKey) is MvxUnityVisualNode window)
                return window.transform as RectTransform;

            // 兜底：未配置时，用弹窗根节点当窗口
            Debug.LogWarning($"{GetType().Name}: 宿主 {ParentView.GetType().Name} 未暴露 '{ViewPortKey}'，退化为弹窗根节点");
            return popup.transform as RectTransform;
        }

    }    
}