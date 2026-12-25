#nullable enable
using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// MvxAwaitable 系列共享的完成状态机。
    /// <para>
    /// 约定：
    /// 1. 只在 Unity 主线程创建 / 等待 / 完成；
    /// 2. 不捕获 SynchronizationContext 与 ExecutionContext，完成时在当前调用栈同步唤醒续体
    ///    （与 UnityEngine.Awaitable 的策略一致）；
    /// 3. 一个实例只允许被消费一次（await 或协程 yield 一次），重复消费抛 <see cref="InvalidOperationException"/>。
    /// </para>
    /// </summary>
    public abstract class MvxAwaitableBase
    {
        internal enum AwaitableStatus : byte
        {
            Pending = 0,
            Succeeded = 1,
            Canceled = 2,
            Faulted = 3,
        }

        internal AwaitableStatus Status;
        internal ExceptionDispatchInfo? Error;
        internal CancellationToken CancelToken;

        private Action? _continuation;
        private CancellationTokenRegistration _ctRegistration;
        private bool _ctRegistered;
        private bool _resultConsumed;

        /// <summary>是否已完成（成功 / 取消 / 失败）。</summary>
        public bool IsCompleted => Status != AwaitableStatus.Pending;

        /// <summary>是否已在调度队列中（仅内部使用）。</summary>
        internal bool Queued { get; set; }

        /// <summary>由调度器在每帧 Update 调用；返回 true 表示等待已结束，可从队列移除。</summary>
        internal abstract bool Tick();

        /// <summary>把当前等待对象加入帧调度队列（仅当仍在等待中时生效）。</summary>
        internal void Schedule()
        {
            if (Status == AwaitableStatus.Pending)
                MvxAwaitableScheduler.Enqueue(this);
        }

        /// <summary>绑定取消令牌：等待中取消会立刻把等待置为 Canceled 并唤醒续体。</summary>
        internal void RegisterCancellation(CancellationToken cancellationToken)
        {
            CancelToken = cancellationToken;
            if (!cancellationToken.CanBeCanceled || Status != AwaitableStatus.Pending)
                return;

            if (cancellationToken.IsCancellationRequested)
            {
                TrySetCanceled(cancellationToken);
                return;
            }

            var registration = cancellationToken.Register(
                static state => ((MvxAwaitableBase)state!).OnCancellationRequested(), this);

            if (Status != AwaitableStatus.Pending)
            {
                // 注册过程中同步触发了取消
                registration.Dispose();
                return;
            }

            _ctRegistration = registration;
            _ctRegistered = true;
        }

        private void OnCancellationRequested() => TrySetCanceled(CancelToken);

        private void DisposeCancellationRegistration()
        {
            if (!_ctRegistered)
                return;

            _ctRegistered = false;
            _ctRegistration.Dispose();
            _ctRegistration = default;
        }

        internal bool TrySetSuccess()
        {
            if (Status != AwaitableStatus.Pending)
                return false;

            Status = AwaitableStatus.Succeeded;
            NotifyCompleted();
            return true;
        }

        internal bool TrySetCanceled(CancellationToken cancellationToken)
        {
            if (Status != AwaitableStatus.Pending)
                return false;

            CancelToken = cancellationToken;
            Status = AwaitableStatus.Canceled;
            NotifyCompleted();
            return true;
        }

        internal bool TrySetException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));
            if (Status != AwaitableStatus.Pending)
                return false;

            if (exception is OperationCanceledException canceled)
                return TrySetCanceled(canceled.CancellationToken);

            Error = ExceptionDispatchInfo.Capture(exception);
            Status = AwaitableStatus.Faulted;
            NotifyCompleted();
            return true;
        }

        private void NotifyCompleted()
        {
            DisposeCancellationRegistration();

            OnCompletedCore();

            var continuation = _continuation;
            _continuation = null;
            continuation?.Invoke();
        }

        /// <summary>派生类在状态落定后、续体执行前的收尾钩子（如完成 AsTask 的 TCS）。</summary>
        internal virtual void OnCompletedCore()
        {
        }

        internal void SetContinuation(Action continuation)
        {
            if (continuation == null)
                throw new ArgumentNullException(nameof(continuation));

            if (Status != AwaitableStatus.Pending)
            {
                continuation();
                return;
            }

            if (_continuation != null)
                throw new InvalidOperationException("MvxAwaitable 只允许被等待一次，请为每次等待创建新的实例。");

            _continuation = continuation;
        }

        /// <summary>
        /// 获取结果前的统一校验：只允许消费一次；失败/取消按标准语义抛出。
        /// </summary>
        internal void EnsureResultReady()
        {
            if (_resultConsumed)
                throw new InvalidOperationException("MvxAwaitable 只允许被等待一次，请为每次等待创建新的实例。");

            _resultConsumed = true;

            if (Status == AwaitableStatus.Succeeded)
                return;

            if (Status == AwaitableStatus.Faulted)
            {
                Error!.Throw();
                return;
            }

            if (Status == AwaitableStatus.Canceled)
                throw new OperationCanceledException(CancelToken);

            throw new InvalidOperationException("MvxAwaitable 尚未完成，不能读取结果。");
        }
    }
}
