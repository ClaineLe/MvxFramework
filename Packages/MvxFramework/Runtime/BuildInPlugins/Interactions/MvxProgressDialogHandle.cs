#nullable enable
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Plugin.Interactions.ViewModels;

namespace MvvmCross.Plugin.Interactions
{
    internal sealed class MvxProgressDialogHandle : IMvxProgressDialog
    {
        private MvxProgressDialogViewModel? _vm;
        private readonly CancellationToken _token;
        private bool _closedByCancel;

        internal MvxProgressDialogHandle(MvxProgressDialogViewModel vm)
        {
            _vm = vm;
            _token = vm.CancellationToken;
            _ = ObserveAsync(vm);
        }

        public string? Title
        {
            get => _vm?.Title ?? string.Empty;
            set
            {
                if (_vm != null) 
                    _vm.Title = value ?? string.Empty;
            }
        }

        public string? Message
        {
            get => _vm?.Message ?? string.Empty;
            set
            {
                if (_vm != null) 
                    _vm.Message = value ?? string.Empty;
            }
        }

        public int? PercentComplete
        {
            get => _vm?.PercentComplete;
            set { if (_vm != null) _vm.PercentComplete = value; }
        }

        public bool IsIndeterminate => _vm?.IsIndeterminate ?? false;

        public bool IsShowing => _vm?.IsShowing ?? false;

        public bool IsCancelled => _closedByCancel || (_vm?.IsCancelled ?? false);

        public CancellationToken CancellationToken => _token;

        public void Show() => _vm?.Show();

        public void Hide() => _vm?.Hide();

        public void Dispose()
        {
            var vm = _vm;
            _vm = null;
            if (vm == null) return;

            _closedByCancel |= vm.IsCancelled;
            _ = vm.CloseSafeAsync();
        }


        private async Task ObserveAsync(MvxProgressDialogViewModel vm)
        {
            _closedByCancel = (await vm.Completion).IsCancelled;
        }
    }
}
