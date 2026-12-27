#nullable enable
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions;
using MvvmCross.ViewModels;

namespace MvxFramework.Runtime.ViewModels
{
    public abstract class MvxDialogViewModelBase<TResult> : MvxViewModel
    {
        private readonly TaskCompletionSource<TResult> _tcs = new();
        private bool _completing;

        protected MvxDialogViewModelBase(IMvxNavigationService navigation)
        {
            Navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        }

        protected IMvxNavigationService Navigation { get; }

        public Task<TResult> Completion => _tcs.Task;

        protected abstract TResult CreateCanceledResult();

        protected void SetResult(TResult result) => _tcs.TrySetResult(result);

        protected Task CloseAsync() => CloseWithResultAsync(CreateCanceledResult());

        internal Task CloseSafeAsync() => CloseWithResultSafeAsync(CreateCanceledResult());

        protected async Task CloseWithResultAsync(TResult result)
        {
            if (_completing) return;

            _completing = true;
            try
            {
                if (!await Navigation.Close(this))
                    MvxLogHost.GetLog(GetType().Name)?.Log(LogLevel.Warning,
                        "对话框 {Dialog} 关闭未命中（视图可能已不在容器中），结果仍会交付。", GetType().Name);
            }
            finally
            {
                _tcs.TrySetResult(result);
            }
        }

        internal async Task CloseWithResultSafeAsync(TResult result)
        {
            try
            {
                await CloseWithResultAsync(result);
            }
            catch (Exception ex)
            {
                MvxLogHost.GetLog(GetType().Name)?.Log(LogLevel.Error, ex,
                    "对话框 {Dialog} 关闭异常（结果已交付，忽略）。", GetType().Name);
            }
        }

        public override void ViewDestroy(bool viewFinishing = true)
        {
            if (viewFinishing && !_completing)
            {
                _completing = true;
                _tcs.TrySetResult(CreateCanceledResult());
            }

            base.ViewDestroy(viewFinishing);
        }
    }

    public abstract class MvxDialogViewModelBase : MvxDialogViewModelBase<MvxNoResult>
    {
        protected MvxDialogViewModelBase(IMvxNavigationService navigation) : base(navigation) { }

        public new Task Completion => base.Completion;

        protected sealed override MvxNoResult CreateCanceledResult() => default;
    }
}
