#nullable enable
using System;
using MvvmCross.Presenters;
using MvvmCross.ViewModels;
using MvxCross.Presenters;

namespace MvxFramework.Runtime.Presenters
{
    /// <summary>
    /// 兼容接入 MvvmCross 11.0 的窗口级路由 Presenter。
    /// 单窗口下把现有 MvxUnityViewPresenter 注册为默认窗口，导航行为与直连等价；
    /// 未来多窗口时可通过 AddWindow 挂入独立窗口并按需 UnregisterWindow。
    /// </summary>
    public sealed class MvxUnityWindowViewPresenter : MvxWindowViewPresenter, IMvxEngineViewPresenter
    {
        public const string DefaultWindowId = "main";

        public MvxUnityWindowViewPresenter(MvxUnityViewPresenter mainPresenter)
        {
            if (mainPresenter == null) throw new ArgumentNullException(nameof(mainPresenter));
            // RegisterPresenter / Show 须在 UI 线程；MvxEngineViewDispatcher 已保证
            RegisterPresenter(DefaultWindowId, mainPresenter);
        }

        /// <summary>单窗口兼容：未经 Show 路径创建的 VM 也能按默认窗口关闭，避免 Close 静默返回 false。</summary>
        protected override IMvxViewPresenter? GetOwningPresenter(IMvxViewModel viewModel)
            => base.GetOwningPresenter(viewModel) ?? SelectPresenter(null);

        /// <summary>连接一个新的独立窗口（需配套独立的 LayerHost / ViewCreator），返回其 windowId。</summary>
        public string AddWindow(MvxUnityViewPresenter presenter)
        {
            if (presenter == null) throw new ArgumentNullException(nameof(presenter));
            var id = Guid.NewGuid().ToString("N");
            RegisterPresenter(id, presenter);
            return id;
        }
    }
}