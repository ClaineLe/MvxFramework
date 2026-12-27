#nullable enable
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;

namespace MvxFramework.Runtime.ViewModels
{
    public sealed class MvxAlertDialogViewModel : MvxDialogViewModelBase
    {
        public MvxAlertDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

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

        private string _okText = MvxInteractionDefaults.AlertOkText;
        public string OkText { get => _okText; private set => SetProperty(ref _okText, value); }

        public void Prepare(MvxAlertConfig config)
        {
            Title = config.Title ?? string.Empty;
            Message = config.Message ?? string.Empty;
            OkText = config.OkText ?? MvxInteractionDefaults.AlertOkText;
        }

        public IMvxAsyncCommand OkCommand => _ok ??= new MvxAsyncCommand(CloseAsync);
        private IMvxAsyncCommand? _ok;
    }
}