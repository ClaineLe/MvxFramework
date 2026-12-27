#nullable enable
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.ViewModels;
using MvxCross.Presenters;
using MvxCross.Presenters.Attributes;
using MvxCross.ViewModels;
using MvxCross.Views;
using MvxFramework.Runtime.ViewModels;
using MvxFramework.Runtime.Views;

namespace MvxFramework.Runtime.Presenters
{
    public sealed class MvxUnityViewPresenter : MvxEngineViewPresenter
    {
        private readonly IMvxEngineViewCreator _viewCreator;      // ← 基类里是 private，这里自己存一份
        private readonly IMvxViewModelLoader _viewModelLoader;
        private readonly ILogger? _logger;

        public MvxUnityViewPresenter(
            ILoggerFactory loggerFactory,
            IMvxEngineLayerHost engineLayerHost,
            IMvxEngineViewCreator engineViewCreator,
            IMvxViewModelLoader viewModelLoader)                          // ← 新增参数
            : base(loggerFactory, engineLayerHost, engineViewCreator)
        {
            _viewCreator = engineViewCreator ?? throw new ArgumentNullException(nameof(engineViewCreator));
            _viewModelLoader = viewModelLoader ?? throw new ArgumentNullException(nameof(viewModelLoader));
            _logger = loggerFactory.CreateLogger(nameof(MvxUnityViewPresenter));
        }


        protected override async Task SetupModalMask(IMvxEngineView view, MvxEngineRootPresentationAttribute attribute)
        {
            if (view.VisualNode is not MvxUnityVisualNode popupNode)
                throw new MvxException($"模态视图 {view.GetType().Name} 的 VisualNode 不是 MvxUnityVisualNode，无法安装遮罩");
            if (view.ViewModel is not { } popupViewModel)
                throw new MvxException($"模态视图 {view.GetType().Name} 的 ViewModel 未赋值，无法安装遮罩");

            // ── 1) 造遮罩 VM：ParentViewModel = 弹窗 VM ⇒ 点遮罩 = 关这个弹窗 ──
            var request = MvxViewModelRequest<MvxModalMaskViewModel>.GetDefaultRequest();
            if (_viewModelLoader.LoadViewModel(request, null) is not MvxModalMaskViewModel maskViewModel)
                throw new MvxException("创建 MvxModalMaskViewModel 失败");

            maskViewModel.ParentViewModel = popupViewModel;
            maskViewModel.Closeable = attribute.Closeable;
            // 透明度来自呈现声明：0 = 遮罩不可见但仍拦截点击（Modal 语义不变）
            maskViewModel.Alpha = attribute.MaskAlpha;

            // ── 2) 复用常规链路造遮罩视图 ──
            // GetViewType(MvxModalMaskViewModel) → 加载 prefab → ViewDidLoad
            // 注意：这里不要 ConfigureAwait(false)，后面还要碰 Unity API
            var maskView = await _viewCreator.CreateViewAsync(new MvxViewModelInstanceRequest(maskViewModel), view);

            if (maskView.VisualNode is not MvxUnityVisualNode maskNode)
                throw new MvxException($"遮罩视图 {maskView.GetType().Name} 的 VisualNode 不是 MvxUnityVisualNode");

            // ── 3) 挂到弹窗节点下：全屏 + 排到第一个（画在弹窗内容之下）──
            maskNode.AttachTo(popupNode);
            maskNode.Stretch();
            maskNode.transform.SetAsFirstSibling();

            // ── 4) 登记为 nested：appear / disappear / dispose 全部自动跟随 ──
            if (maskView is not IMvxNestedEngineView nested)
                throw new MvxException(
                    $"遮罩视图 {maskView.GetType().Name} 未实现 IMvxNestedEngineView（应派生自 MvxModalMaskView）");

            view.AddNestedView(nested);

            _logger?.LogTrace("已为 {View} 安装模态遮罩（alpha={Alpha}, closeable={Closeable}）",
                view.GetType().Name, maskViewModel.Alpha, attribute.Closeable);
        }
    }
}
