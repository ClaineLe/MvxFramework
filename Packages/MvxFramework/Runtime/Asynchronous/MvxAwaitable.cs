#nullable enable
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// 帧驱动的可等待对象（WebGL 单线程可用，不依赖线程 / System.Threading.Timer / ThreadPool）。
    /// <para>约定：</para>
    /// <para>1. 只在 Unity 主线程创建 / 等待 / 完成；</para>
    /// <para>2. 一个实例只允许 await 一次（或协程 yield return 一次），每次等待请创建新实例；</para>
    /// <para>3. 完成时同步唤醒续体，不捕获 SynchronizationContext / ExecutionContext；</para>
    /// <para>4. Delay 系列按真实时间计时（与 Task.Delay 一致，不受 Time.timeScale 影响），精度约一帧。</para>
    /// </summary>
    [AsyncMethodBuilder(typeof(MvxAwaitableMethodBuilder))]
    public sealed class MvxAwaitable : MvxAwaitableBase, IEnumerator
    {
        private enum WaitKind : byte
        {
            Manual = 0,
            NextFrame = 1,
            Delay = 2,
            WaitUntil = 3,
        }

        private WaitKind _kind;
        private double _dueTime;
        private Func<bool>? _predicate;
        private TaskCompletionSource<bool>? _asTask;

        private MvxAwaitable()
        {
        }

        public MvxAwaiter GetAwaiter() => new MvxAwaiter(this);

        // ───────────────────────────── 工厂 ─────────────────────────────

        /// <summary>创建一个已成功完成的等待对象。</summary>
        public static MvxAwaitable FromResult()
        {
            var awaitable = new MvxAwaitable();
            awaitable.TrySetSuccess();
            return awaitable;
        }

        /// <summary>创建一个已失败完成的等待对象；OperationCanceledException 会转为取消语义。</summary>
        public static MvxAwaitable FromException(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            var awaitable = new MvxAwaitable();
            awaitable.TrySetException(exception);
            return awaitable;
        }

        /// <summary>创建一个已取消的等待对象。</summary>
        public static MvxAwaitable FromCanceled(CancellationToken cancellationToken = default)
        {
            var awaitable = new MvxAwaitable();
            awaitable.TrySetCanceled(cancellationToken);
            return awaitable;
        }

        /// <summary>按真实时间延时指定毫秒（等价 Task.Delay，帧驱动）。</summary>
        public static MvxAwaitable Delay(int milliseconds, CancellationToken cancellationToken = default)
        {
            if (milliseconds < -1)
                throw new ArgumentOutOfRangeException(nameof(milliseconds));

            if (cancellationToken.IsCancellationRequested)
                return FromCanceled(cancellationToken);

            if (milliseconds <= 0)
                return FromResult();

            return CreateDelay(milliseconds * 0.001d, cancellationToken);
        }

        /// <summary>按真实时间延时指定时长（等价 Task.Delay，帧驱动）。</summary>
        public static MvxAwaitable Delay(TimeSpan delay, CancellationToken cancellationToken = default)
        {
            if (delay == Timeout.InfiniteTimeSpan)
                throw new ArgumentOutOfRangeException(nameof(delay), "不支持无限延时，请传入有限时长或使用 CancellationToken。");

            if (delay < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(delay));

            if (cancellationToken.IsCancellationRequested)
                return FromCanceled(cancellationToken);

            if (delay == TimeSpan.Zero)
                return FromResult();

            return CreateDelay(delay.TotalSeconds, cancellationToken);
        }

        /// <summary>按真实时间延时指定秒数（帧驱动）。</summary>
        public static MvxAwaitable DelaySeconds(float seconds, CancellationToken cancellationToken = default)
        {
            if (float.IsNaN(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));

            if (cancellationToken.IsCancellationRequested)
                return FromCanceled(cancellationToken);

            if (seconds <= 0f)
                return FromResult();

            return CreateDelay(seconds, cancellationToken);
        }

        /// <summary>等待到下一帧 Update（不依赖 Task.Yield，可在任何平台工作）。</summary>
        public static MvxAwaitable NextFrame(CancellationToken cancellationToken = default)
        {
            if (cancellationToken.IsCancellationRequested)
                return FromCanceled(cancellationToken);

            var awaitable = new MvxAwaitable { _kind = WaitKind.NextFrame };
            awaitable.RegisterCancellation(cancellationToken);
            awaitable.Schedule();
            return awaitable;
        }

        /// <summary>
        /// 等待谓词成立：创建时先判断一次（已成立则同步完成），之后每帧判断一次。
        /// 谓词抛出的异常会把等待对象置为失败状态。
        /// </summary>
        public static MvxAwaitable WaitUntil(Func<bool> predicate, CancellationToken cancellationToken = default)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            if (cancellationToken.IsCancellationRequested)
                return FromCanceled(cancellationToken);

            if (predicate())
                return FromResult();

            var awaitable = new MvxAwaitable { _kind = WaitKind.WaitUntil, _predicate = predicate };
            awaitable.RegisterCancellation(cancellationToken);
            awaitable.Schedule();
            return awaitable;
        }

        /// <summary>供 MethodBuilder / CompletionSource 创建的手动完成对象（不进入帧调度）。</summary>
        internal static MvxAwaitable CreateManual() => new MvxAwaitable { _kind = WaitKind.Manual };

        private static MvxAwaitable CreateDelay(double seconds, CancellationToken cancellationToken)
        {
            var awaitable = new MvxAwaitable
            {
                _kind = WaitKind.Delay,
                _dueTime = Time.realtimeSinceStartupAsDouble + seconds,
            };
            awaitable.RegisterCancellation(cancellationToken);
            awaitable.Schedule();
            return awaitable;
        }

        // ───────────────────────────── 调度 ─────────────────────────────

        internal override bool Tick()
        {
            if (Status != AwaitableStatus.Pending)
                return true;

            switch (_kind)
            {
                case WaitKind.NextFrame:
                    TrySetSuccess();
                    return true;

                case WaitKind.Delay:
                    if (Time.realtimeSinceStartupAsDouble < _dueTime)
                        return false;
                    TrySetSuccess();
                    return true;

                case WaitKind.WaitUntil:
                    var predicate = _predicate;
                    if (predicate == null || predicate())
                    {
                        TrySetSuccess();
                        return true;
                    }
                    return false;

                default:
                    return true;
            }
        }

        // ─────────────────────────── Task 互操作 ───────────────────────────

        /// <summary>
        /// 转成 Task 以便与 Task.WhenAny / Task.WhenAll / 第三方 Task API 互操作。
        /// 会产生一次 TCS 分配；仅当需要 Task 生态时才使用。
        /// </summary>
        public Task AsTask()
        {
            if (_asTask == null)
            {
                _asTask = new TaskCompletionSource<bool>();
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
                    tcs.TrySetResult(true);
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

        // ────────────────── IEnumerator（支持协程 yield return）──────────────────

        object IEnumerator.Current => null!;

        bool IEnumerator.MoveNext() => !IsCompleted;

        void IEnumerator.Reset() => throw new NotSupportedException();
    }
}
