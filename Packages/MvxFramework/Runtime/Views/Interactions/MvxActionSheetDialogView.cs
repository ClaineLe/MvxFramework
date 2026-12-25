#nullable enable
using System;
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.Plugin.Interactions.Views;
using MvvmCross.Presenters;
using MvvmCross.Presenters.Attributes;
using MvvmCross.ViewModels;
using MvxCross.EngineAssets;
using MvxCross.Presenters.Attributes;
using MvxFramework.Runtime.Binding;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Interactions
{
    [MvxEngineResource("ActionSheetDialog")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Dialog, Modal = true)]
    public sealed class MvxActionSheetDialogView : MvxDialogView<MvxActionSheetDialogViewModel>,
        IMvxOverridePresentationAttribute
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxActionSheetDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            var vm = ViewModel!;

            setter.Bind<Text>("TitleText").For(v => v.text).To(v => v.Title);
            setter.Bind<Text>("MessageText").For(v => v.text).To(v => v.Message);

            setter.BindNestedViewList<MvxActionSheetItemView, MvxActionSheetItemViewModel>(
                vm.Items, "ItemTemplate", "ItemContainer");

            SetRowVisible("TitleRow", !string.IsNullOrEmpty(vm.Title));
            SetRowVisible("MessageRow", !string.IsNullOrEmpty(vm.Message));
        }

        public MvxBasePresentationAttribute PresentationAttribute(MvxViewModelRequest request)
        {
            if (request is not MvxViewModelInstanceRequest instanceRequest)
                throw new ArgumentException("Invalid request type", nameof(request));
            
            if(instanceRequest.ViewModelInstance == null)
                throw new ArgumentNullException(nameof(instanceRequest.ViewModelInstance));
                
            if(instanceRequest.ViewModelInstance is not MvxActionSheetDialogViewModel sheetDialogViewModel)
                throw new ArgumentException("Invalid request type", nameof(instanceRequest.ViewModelInstance));
            
            var actionSheetConfig = sheetDialogViewModel.ActionSheetConfig;
            if (actionSheetConfig == null)
                throw new ArgumentNullException(nameof(actionSheetConfig));
            
            return new MvxEngineRootPresentationAttribute(MvxInteractionLayers.Dialog)
            {
                Modal         = true,
                ViewModelType = GetType(),
                Closeable     = actionSheetConfig.CancelOnMaskClick,
            };
        }
    }
}