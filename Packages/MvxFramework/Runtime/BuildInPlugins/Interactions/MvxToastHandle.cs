#nullable enable
using MvvmCross.Plugin.Interactions.ViewModels;

namespace MvvmCross.Plugin.Interactions
{
    internal sealed class MvxToastHandle : IMvxToastHandle
    {
        private MvxToastDialogViewModel? _vm;
        private bool _closed;

        public bool IsShowing => _vm != null;

        internal bool Attach(MvxToastDialogViewModel? vm)
        {
            if (vm == null) { _closed = true; return false; }
            if (_closed) return false;

            _vm = vm;
            return true;
        }

        public void Dispose()
        {
            if (_closed) return;
            _closed = true;

            var vm = _vm;
            _vm = null;
            if (vm != null) _ = vm.CloseSafeAsync();
        }
    }
}