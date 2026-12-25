#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>非泛型 MvxAwaitable 的 awaiter（值类型，无堆分配）。</summary>
    public readonly struct MvxAwaiter : ICriticalNotifyCompletion
    {
        private readonly MvxAwaitable _awaitable;

        internal MvxAwaiter(MvxAwaitable awaitable)
        {
            _awaitable = awaitable;
        }

        public bool IsCompleted => _awaitable.IsCompleted;

        public void GetResult() => _awaitable.EnsureResultReady();

        public void OnCompleted(Action continuation) => _awaitable.SetContinuation(continuation);

        public void UnsafeOnCompleted(Action continuation) => _awaitable.SetContinuation(continuation);
    }

    /// <summary>泛型 MvxAwaitable&lt;T&gt; 的 awaiter（值类型，无堆分配）。</summary>
    public readonly struct MvxAwaiter<T> : ICriticalNotifyCompletion
    {
        private readonly MvxAwaitable<T> _awaitable;

        internal MvxAwaiter(MvxAwaitable<T> awaitable)
        {
            _awaitable = awaitable;
        }

        public bool IsCompleted => _awaitable.IsCompleted;

        public T GetResult()
        {
            _awaitable.EnsureResultReady();
            return _awaitable.GetResultValue();
        }

        public void OnCompleted(Action continuation) => _awaitable.SetContinuation(continuation);

        public void UnsafeOnCompleted(Action continuation) => _awaitable.SetContinuation(continuation);
    }
}
