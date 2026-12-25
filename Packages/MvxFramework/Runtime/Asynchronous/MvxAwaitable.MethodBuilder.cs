#nullable enable
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MvxFramework.Runtime.Asynchronous
{
    internal interface IMvxStateMachineBox
    {
        void MoveNext();
    }

    /// <summary>
    /// 状态机装箱：首次挂起时把 async 状态机（值类型）搬到堆上，并把 MoveNext 托管委托交给 awaiter；
    /// 同一 async 方法后续再次挂起时复用同一个 box。
    /// </summary>
    internal sealed class MvxStateMachineBox<TStateMachine> : IMvxStateMachineBox
        where TStateMachine : IAsyncStateMachine
    {
        public TStateMachine StateMachine;
        public readonly Action MoveNextAction;

        private readonly MvxAwaitableBase _awaitable;

        public MvxStateMachineBox(ref TStateMachine stateMachine, MvxAwaitableBase awaitable)
        {
            StateMachine = stateMachine;
            _awaitable = awaitable;
            MoveNextAction = MoveNext;
        }

        public void MoveNext()
        {
            try
            {
                StateMachine.MoveNext();
            }
            catch (Exception ex)
            {
                // 正常情况下 MoveNext 内部的 try/catch 会把异常交给 builder；
                // 这里兜底，避免异常逃逸到调度器/awaiter 而导致整个流程静默中断。
                if (!_awaitable.TrySetException(ex))
                    Debug.LogException(ex);
            }
        }
    }

    /// <summary>支持 <c>async MvxAwaitable</c> 的方法构建器。</summary>
    public struct MvxAwaitableMethodBuilder
    {
        private MvxAwaitable? _awaitable;
        private IMvxStateMachineBox? _box;

        public static MvxAwaitableMethodBuilder Create() => default;

        public MvxAwaitable Task => Awaitable;

        private MvxAwaitable Awaitable => _awaitable ??= MvxAwaitable.CreateManual();

        public void Start<TStateMachine>(ref TStateMachine stateMachine)
            where TStateMachine : IAsyncStateMachine
        {
            // 与 Unity Awaitable 构建器一致：同步执行到第一个未完成的 await
            stateMachine.MoveNext();
        }

        public void SetStateMachine(IAsyncStateMachine stateMachine)
        {
        }

        public void SetResult() => Awaitable.TrySetSuccess();

        public void SetException(Exception exception) => Awaitable.TrySetException(exception);

        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : INotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            var box = GetOrCreateBox(ref stateMachine);
            awaiter.OnCompleted(box.MoveNextAction);
        }

        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            var box = GetOrCreateBox(ref stateMachine);
            awaiter.UnsafeOnCompleted(box.MoveNextAction);
        }

        private MvxStateMachineBox<TStateMachine> GetOrCreateBox<TStateMachine>(ref TStateMachine stateMachine)
            where TStateMachine : IAsyncStateMachine
        {
            if (_box is MvxStateMachineBox<TStateMachine> existing)
            {
                existing.StateMachine = stateMachine;
                return existing;
            }

            var box = new MvxStateMachineBox<TStateMachine>(ref stateMachine, Awaitable);
            _box = box;
            return box;
        }
    }

    /// <summary>支持 <c>async MvxAwaitable&lt;T&gt;</c> 的泛型方法构建器。</summary>
    public struct MvxAwaitableMethodBuilder<T>
    {
        private MvxAwaitable<T>? _awaitable;
        private IMvxStateMachineBox? _box;

        public static MvxAwaitableMethodBuilder<T> Create() => default;

        public MvxAwaitable<T> Task => Awaitable;

        private MvxAwaitable<T> Awaitable => _awaitable ??= MvxAwaitable<T>.CreateManual();

        public void Start<TStateMachine>(ref TStateMachine stateMachine)
            where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        public void SetStateMachine(IAsyncStateMachine stateMachine)
        {
        }

        public void SetResult(T result) => Awaitable.TrySetResultValue(result);

        public void SetException(Exception exception) => Awaitable.TrySetException(exception);

        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : INotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            var box = GetOrCreateBox(ref stateMachine);
            awaiter.OnCompleted(box.MoveNextAction);
        }

        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            var box = GetOrCreateBox(ref stateMachine);
            awaiter.UnsafeOnCompleted(box.MoveNextAction);
        }

        private MvxStateMachineBox<TStateMachine> GetOrCreateBox<TStateMachine>(ref TStateMachine stateMachine)
            where TStateMachine : IAsyncStateMachine
        {
            if (_box is MvxStateMachineBox<TStateMachine> existing)
            {
                existing.StateMachine = stateMachine;
                return existing;
            }

            var box = new MvxStateMachineBox<TStateMachine>(ref stateMachine, Awaitable);
            _box = box;
            return box;
        }
    }
}
