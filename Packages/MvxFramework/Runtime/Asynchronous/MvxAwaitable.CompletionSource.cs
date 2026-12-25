#nullable enable
using System;
using System.Threading;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// 手动完成的等待对象源（类似 TaskCompletionSource）：把某个外部事件（回调、回调式 API）
    /// 桥接成可 await 的 <see cref="MvxAwaitable"/>。
    /// </summary>
    public sealed class MvxAwaitableCompletionSource
    {
        private MvxAwaitable _awaitable;

        public MvxAwaitableCompletionSource()
        {
            _awaitable = MvxAwaitable.CreateManual();
        }

        public MvxAwaitable Awaitable => _awaitable;

        public bool TrySetResult() => _awaitable.TrySetSuccess();

        public bool TrySetException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));
            return _awaitable.TrySetException(exception);
        }

        public bool TrySetCanceled(CancellationToken cancellationToken = default)
            => _awaitable.TrySetCanceled(cancellationToken);

        public void SetResult()
        {
            if (!_awaitable.TrySetSuccess())
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置结果。");
        }

        public void SetException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));
            if (!_awaitable.TrySetException(exception))
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置异常。");
        }

        public void SetCanceled(CancellationToken cancellationToken = default)
        {
            if (!_awaitable.TrySetCanceled(cancellationToken))
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置取消。");
        }

        /// <summary>换一个新的等待对象（旧的等待对象状态保持不变，未完成将保持挂起）。</summary>
        public void Reset()
        {
            _awaitable = MvxAwaitable.CreateManual();
        }
    }

    /// <summary>带结果的手动完成等待对象源。</summary>
    public sealed class MvxAwaitableCompletionSource<T>
    {
        private MvxAwaitable<T> _awaitable;

        public MvxAwaitableCompletionSource()
        {
            _awaitable = MvxAwaitable<T>.CreateManual();
        }

        public MvxAwaitable<T> Awaitable => _awaitable;

        public bool TrySetResult(T result) => _awaitable.TrySetResultValue(result);

        public bool TrySetException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));
            return _awaitable.TrySetException(exception);
        }

        public bool TrySetCanceled(CancellationToken cancellationToken = default)
            => _awaitable.TrySetCanceled(cancellationToken);

        public void SetResult(T result)
        {
            if (!_awaitable.TrySetResultValue(result))
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置结果。");
        }

        public void SetException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));
            if (!_awaitable.TrySetException(exception))
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置异常。");
        }

        public void SetCanceled(CancellationToken cancellationToken = default)
        {
            if (!_awaitable.TrySetCanceled(cancellationToken))
                throw new InvalidOperationException("MvxAwaitable 已经完成，不能重复设置取消。");
        }

        /// <summary>换一个新的等待对象（旧的等待对象状态保持不变，未完成将保持挂起）。</summary>
        public void Reset()
        {
            _awaitable = MvxAwaitable<T>.CreateManual();
        }
    }
}
