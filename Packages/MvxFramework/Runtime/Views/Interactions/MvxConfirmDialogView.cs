#nullable enable
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.Plugin.Interactions.Views;
using MvxCross.EngineAssets;
using MvxCross.Presenters.Attributes;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.Views.Components;

namespace MvxFramework.Runtime.Views.Interactions
{
    [MvxEngineResource("ConfirmDialog")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Dialog, Modal = true, Closeable = false)]
    public sealed class MvxConfirmDialogView : MvxDialogView<MvxConfirmDialogViewModel>
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxConfirmDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            var vm = ViewModel!;

            setter.Bind<MvxText>("TitleText").To(v => v.Title);
            setter.Bind<MvxText>("MessageText").To(v => v.Message);
            setter.Bind<MvxText>("OkButtonText").To(v => v.OkText);
            setter.Bind<MvxText>("CancelButtonText").To(v => v.CancelText);
            setter.Bind<MvxButton>("OkButton").To(v => v.OkCommand);
            setter.Bind<MvxButton>("CancelButton").To(v => v.CancelCommand);

            SetRowVisible("TitleRow", !string.IsNullOrEmpty(vm.Title));
            SetRowVisible("MessageRow", !string.IsNullOrEmpty(vm.Message));
        }
    }
}