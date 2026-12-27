#nullable enable
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;

namespace MvxFramework.Runtime.ViewModels
{
    public sealed class MvxConfirmDialogViewModel : MvxDialogViewModelBase<bool>
    {
        public MvxConfirmDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

        private string? _title;

        public string Title
        {
            get => _title ?? string.Empty; 
            private set => SetProperty(ref _title, value);
        }

        private string? _message;

        public string Message
        {
            get => _message ?? string.Empty; 
            private set => SetProperty(ref _message, value);
        }

        private string _okText = MvxInteractionDefaults.ConfirmOkText;
        public string OkText { get => _okText; private set => SetProperty(ref _okText, value); }

        private string _cancelText = MvxInteractionDefaults.ConfirmCancelText;
        public string CancelText { get => _cancelText; private set => SetProperty(ref _cancelText, value); }

        public void Prepare(MvxConfirmConfig config)
        {
            Title = config.Title ?? string.Empty;
            Message = config.Message ?? string.Empty;
            OkText = config.OkText ?? MvxInteractionDefaults.ConfirmOkText;
            CancelText = config.CancelText ?? MvxInteractionDefaults.ConfirmCancelText;
        }

        protected override bool CreateCanceledResult() => false;

        public IMvxAsyncCommand OkCommand => _ok ??= new MvxAsyncCommand(() => CloseWithResultAsync(true));
        private IMvxAsyncCommand? _ok;

        public IMvxAsyncCommand CancelCommand => _cancel ??= new MvxAsyncCommand(() => CloseWithResultAsync(false));
        private IMvxAsyncCommand? _cancel;
    }
}