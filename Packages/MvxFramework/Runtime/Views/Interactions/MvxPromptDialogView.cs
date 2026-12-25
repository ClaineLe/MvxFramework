#nullable enable
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.Plugin.Interactions.Views;
using MvxCross.Presenters.Attributes;
using MvxFramework.Runtime.Binding;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Interactions
{
    //[MvxEngineResource("Views/Interactions/PromptDialog")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Dialog, Modal = true)]
    public sealed class MvxPromptDialogView : MvxDialogView<MvxPromptDialogViewModel>
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxPromptDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            var vm = ViewModel!;

            setter.Bind<Text>("TitleText").For(v => v.text).To(v => v.Title);
            setter.Bind<Text>("MessageText").For(v => v.text).To(v => v.Message);
            setter.Bind<Text>("OkButtonText").For(v => v.text).To(v => v.OkText);
            setter.Bind<Text>("CancelButtonText").For(v => v.text).To(v => v.CancelText);
            setter.Bind<Button>("OkButton").For(v => v.onClick).To(v => v.OkCommand);
            setter.Bind<Button>("CancelButton").For(v => v.onClick).To(v => v.CancelCommand);

            var input = Require<InputField>("Input");
            input.text = vm.Text ?? string.Empty;
            input.characterLimit = vm.MaxLength ?? 0;
            input.contentType = ToContentType(vm.InputType);
            input.keyboardType = ToKeyboardType(vm.InputType);
            input.onValueChanged.AddListener(value => ViewModel!.Text = value);

            if (Require<Text>("Placeholder") is { } placeholder)
                placeholder.text = vm.Placeholder ?? string.Empty;

            SetRowVisible("TitleRow", !string.IsNullOrEmpty(vm.Title));
            SetRowVisible("MessageRow", !string.IsNullOrEmpty(vm.Message));
        }

        private static InputField.ContentType ToContentType(MvxInputType inputType)
        {
            switch (inputType)
            {
                case MvxInputType.Name:     return InputField.ContentType.Name;
                case MvxInputType.Email:    return InputField.ContentType.EmailAddress;
                case MvxInputType.Number:   return InputField.ContentType.IntegerNumber;
                case MvxInputType.Password: return InputField.ContentType.Password;
                default:                    return InputField.ContentType.Standard;
            }
        }

        private static TouchScreenKeyboardType ToKeyboardType(MvxInputType inputType)
        {
            switch (inputType)
            {
                case MvxInputType.Email:    return TouchScreenKeyboardType.EmailAddress;
                case MvxInputType.Number:   return TouchScreenKeyboardType.NumberPad;
                case MvxInputType.Phone:    return TouchScreenKeyboardType.PhonePad;
                case MvxInputType.Url:      return TouchScreenKeyboardType.URL;
                default:                    return TouchScreenKeyboardType.Default;
            }
        }
    }
}
