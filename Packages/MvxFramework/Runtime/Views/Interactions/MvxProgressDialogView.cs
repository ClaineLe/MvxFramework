#nullable enable
using System.ComponentModel;
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.Plugin.Interactions.Views;
using MvxCross.EngineAssets;
using MvxCross.Presenters.Attributes;
using MvxFramework.Runtime.Binding;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Interactions
{
    [MvxEngineResource("ProgressDialog")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Dialog, Modal = true)]
    public sealed class MvxProgressDialogView : MvxDialogView<MvxProgressDialogViewModel>
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxProgressDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            var vm = ViewModel!;

            setter.Bind<Text>("TitleText").For(v => v.text).To(v => v.Title);
            setter.Bind<Text>("MessageText").For(v => v.text).To(v => v.Message);
            setter.Bind<Text>("CancelButtonText").For(v => v.text).To(v => v.CancelText);
            setter.Bind<Button>("CancelButton").For(v => v.onClick).To(v => v.CancelCommand);

            SetRowVisible("TitleRow", !string.IsNullOrEmpty(vm.Title));
            SetRowVisible("MessageRow", !string.IsNullOrEmpty(vm.Message));
            SetRowVisible("CancelRow", vm.Cancellable);
            SetRowVisible("Content", vm.IsShowing);

            ApplyPercent(vm.PercentComplete);
        }

        protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(sender, e);

            var vm = ViewModel;
            if (vm == null) return;

            switch (e.PropertyName)
            {
                case nameof(MvxProgressDialogViewModel.PercentComplete):
                    ApplyPercent(vm.PercentComplete);
                    break;
                case nameof(MvxProgressDialogViewModel.IsShowing):
                    SetRowVisible("Content", vm.IsShowing);
                    break;
            }
        }

        private void ApplyPercent(int? percent)
        {
            var indeterminate = percent is null;

            SetRowVisible("Indeterminate", indeterminate);
            SetRowVisible("Determinate", !indeterminate);

            if (Require<Slider>("PercentBar") is { } slider)
                slider.value = (percent ?? 0) / 100f;

            if (Require<Text>("PercentText") is { } text)
                text.text = percent is { } value ? $"{value}%" : string.Empty;
        }
    }
}
