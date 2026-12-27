#nullable enable
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;

namespace MvxFramework.Runtime.ViewModels
{
    public sealed class MvxPromptDialogViewModel : MvxDialogViewModelBase<MvxPromptResult>
    {
        public MvxPromptDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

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

        private string? _placeholder;
        public string? Placeholder { get => _placeholder; private set => SetProperty(ref _placeholder, value); }

        private int? _maxLength;
        public int? MaxLength { get => _maxLength; private set => SetProperty(ref _maxLength, value); }

        private MvxInputType _inputType = MvxInputType.Default;
        public MvxInputType InputType { get => _inputType; private set => SetProperty(ref _inputType, value); }

        private string _okText = MvxInteractionDefaults.PromptOkText;
        public string OkText { get => _okText; private set => SetProperty(ref _okText, value); }

        private string _cancelText = MvxInteractionDefaults.PromptCancelText;
        public string CancelText { get => _cancelText; private set => SetProperty(ref _cancelText, value); }

        private string? _text;
        public string? Text { get => _text; set => SetProperty(ref _text, value); }

        public void Prepare(MvxPromptConfig config)
        {
            Title = config.Title ?? string.Empty;
            Message = config.Message ?? string.Empty;
            Placeholder = config.Placeholder;
            MaxLength = config.MaxLength;
            InputType = config.InputType;
            OkText = config.OkText ?? MvxInteractionDefaults.PromptOkText;
            CancelText = config.CancelText ?? MvxInteractionDefaults.PromptCancelText;
            Text = config.Text;
        }

        protected override MvxPromptResult CreateCanceledResult()
            => new MvxPromptResult { Ok = false, Text = null };

        public IMvxAsyncCommand OkCommand => _ok ??= new MvxAsyncCommand(
            () => CloseWithResultAsync(new MvxPromptResult { Ok = true, Text = Text }));
        private IMvxAsyncCommand? _ok;

        public IMvxAsyncCommand CancelCommand => _cancel ??= new MvxAsyncCommand(
            () => CloseWithResultAsync(new MvxPromptResult { Ok = false, Text = null }));
        private IMvxAsyncCommand? _cancel;
    }
}
