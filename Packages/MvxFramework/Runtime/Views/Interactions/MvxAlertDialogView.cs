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
    [MvxEngineResource("AlertDialog")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Dialog, Modal = true, Closeable = false)]
    public sealed class MvxAlertDialogView : MvxDialogView<MvxAlertDialogViewModel>
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxAlertDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            if(ViewModel == null)
                return;
            
            setter.Bind<MvxText>("TitleText").To(v => v.Title);
            setter.Bind<MvxText>("MessageText").To(v => v.Message);
            setter.Bind<MvxText>("OkButtonText").To(v => v.OkText);
            setter.Bind<MvxButton>("OkButton").To(v => v.OkCommand);

            SetRowVisible("TitleRow", !string.IsNullOrEmpty(ViewModel.Title));
            SetRowVisible("MessageRow", !string.IsNullOrEmpty(ViewModel.Message));
        }
    }
}