#nullable enable
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;

namespace MvxFramework.Runtime.ViewModels
{
    public sealed class MvxProgressDialogViewModel : MvxDialogViewModelBase<MvxProgressResult>
    {
        private readonly CancellationTokenSource _cts = new();
        private bool _isCancelled;

        public bool IsIndeterminate => _percentComplete is null;
        
        public MvxProgressDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

        private string? _title;
        public string Title 
        { 
            get => _title ?? string.Empty; 
            set => SetProperty(ref _title, value); 
        }

        private string? _message;
        public string Message
        {
            get => _message ?? string.Empty; 
            set => SetProperty(ref _message, value);
        }

        private int? _percentComplete;
        public int? PercentComplete
        {
            get => _percentComplete;
            set 
            { 
                if (SetProperty(ref _percentComplete, value)) 
                    RaisePropertyChanged(nameof(IsIndeterminate));
            }
        }

        private bool _isShowing = true;
        public bool IsShowing 
        { 
            get => _isShowing;
            private set => SetProperty(ref _isShowing, value); 
        }

        private bool _cancellable;
        public bool Cancellable
        {
            get => _cancellable; 
            private set => SetProperty(ref _cancellable, value);
        }

        private string _cancelText = MvxInteractionDefaults.ProgressCancelText;
        public string CancelText
        {
            get => _cancelText; 
            private set => SetProperty(ref _cancelText, value);
        }

        public bool IsCancelled => _isCancelled;

        public CancellationToken CancellationToken => _cts.Token;

        public void Prepare(MvxProgressDialogConfig config)
        {
            Title = config.Title ?? MvxInteractionDefaults.ProgressTitle;
            Message = config.Message ?? string.Empty;
            PercentComplete = config.PercentComplete;
            IsShowing = config.AutoShow;
            Cancellable = config.Cancellable;
            CancelText = config.CancelText ?? MvxInteractionDefaults.ProgressCancelText;
        }

        public IMvxAsyncCommand CancelCommand => _cancel ??= new MvxAsyncCommand(OnCancelAsync, () => Cancellable);
        private IMvxAsyncCommand? _cancel;

        private async Task OnCancelAsync()
        {
            if (_isCancelled) return;

            _isCancelled = true;
            await RaisePropertyChanged(nameof(IsCancelled));

            try
            {
                await CloseWithResultAsync(new MvxProgressResult { IsCancelled = true });
            }
            finally
            {
                _cts.Cancel();
            }
        }

        protected override MvxProgressResult CreateCanceledResult()
            => new MvxProgressResult { IsCancelled = _isCancelled };

        public override void ViewDestroy(bool viewFinishing = true)
        {
            _isShowing = false;
            _cts.Cancel();
            base.ViewDestroy(viewFinishing);
        }

        internal void Show() => IsShowing = true;
        internal void Hide() => IsShowing = false;
    }
}
