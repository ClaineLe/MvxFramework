#nullable enable
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// 带返回值的帧驱动可等待对象（通常由 <see cref="MvxAwaitableCompletionSource{T}"/>
    /// 或 <c>async MvxAwaitable&lt;T&gt;</c> 方法产生）。
    /// </summary>
    [AsyncMethodBuilder(typeof(MvxAwaitableMethodBuilder<>))]
    public sealed class MvxAwaitable<T> : MvxAwaitableBase
    {
        private T _result = default!;
        private TaskCompletionSource<T>? _asTask;

        private MvxAwaitable()
        {
        }

        public MvxAwaiter<T> GetAwaiter() => new MvxAwaiter<T>(this);

        /// <summary>创建一个已成功完成并带结果的等待对象。</summary>
        public static MvxAwaitable<T> FromResult(T result)
        {
            var awaitable = new MvxAwaitable<T>();
            awaitable.TrySetResultValue(result);
            return awaitable;
        }

        /// <summary>创建一个已失败完成的等待对象；OperationCanceledException 会转为取消语义。</summary>
        public static MvxAwaitable<T> FromException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            var awaitable = new MvxAwaitable<T>();
            awaitable.TrySetException(exception);
            return awaitable;
        }

        /// <summary>创建一个已取消的等待对象。</summary>
        public static MvxAwaitable<T> FromCanceled(CancellationToken cancellationToken = default)
        {
            var awaitable = new MvxAwaitable<T>();
            awaitable.TrySetCanceled(cancellationToken);
            return awaitable;
        }

        internal static MvxAwaitable<T> CreateManual() => new MvxAwaitable<T>();

        internal bool TrySetResultValue(T result)
        {
            if (Status != AwaitableStatus.Pending)
                return false;

            _result = result;
            return TrySetSuccess();
        }

        internal T GetResultValue() => _result;

        internal override bool Tick() => true;

        /// <summary>
        /// 转成 Task&lt;T&gt; 以便与 Task.WhenAny / Task.WhenAll / 第三方 Task API 互操作。
        /// 会产生一次 TCS 分配；仅当需要 Task 生态时才使用。
        /// </summary>
        public Task<T> AsTask()
        {
            if (_asTask == null)
            {
                _asTask = new TaskCompletionSource<T>();
                if (IsCompleted)
                    CompleteAsTask();
            }

            return _asTask.Task;
        }

        internal override void OnCompletedCore() => CompleteAsTask();

        private void CompleteAsTask()
        {
            var tcs = _asTask;
            if (tcs == null)
                return;

            switch (Status)
            {
                case AwaitableStatus.Succeeded:
                    tcs.TrySetResult(_result);
                    break;

                case AwaitableStatus.Canceled:
                    tcs.TrySetCanceled(CancelToken);
                    break;

                case AwaitableStatus.Faulted:
                    if (Error != null)
                        tcs.TrySetException(Error.SourceException);
                    break;
            }
        }
    }
}
