#nullable enable
using System;
using System.Threading.Tasks;
using MvvmCross.Plugin.Interactions.ViewModels;

namespace MvvmCross.Plugin.Interactions
{
    public interface IMvxInteractionFacade
    {
        Task AlertAsync(string message);
        Task AlertAsync(MvxAlertConfig config);

        Task<bool> ConfirmAsync(string message);
        Task<bool> ConfirmAsync(MvxConfirmConfig config);

        Task<MvxPromptResult> PromptAsync(string message);
        Task<MvxPromptResult> PromptAsync(MvxPromptConfig config);

        Task<MvxActionSheetResult> ActionSheetAsync(MvxActionSheetConfig config);

        IMvxToastHandle Toast(string message);
        IMvxToastHandle Toast(MvxToastConfig config);

        Task<IMvxProgressDialog> ShowProgressAsync(MvxProgressDialogConfig config);

        Task<TResult> ShowDialogAsync<TViewModel, TResult>(
            Action<TViewModel>? prepare = null,
            Func<TViewModel, Task>? prepareAsync = null)
            where TViewModel : MvxDialogViewModelBase<TResult>;
    }
}