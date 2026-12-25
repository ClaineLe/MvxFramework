#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MvxFramework.Runtime.Asynchronous
{
    internal static class MvxTaskCancellationExtensions
    {
        /// <summary>
        /// Unity 的 .NET Standard 2.1 没有 Task.WaitAsync(CancellationToken)，
        /// 这里用 TaskCompletionSource + Register 做等价实现。
        /// </summary>
        public static async Task WithCancellationAsync(this Task task, CancellationToken cancellationToken)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            if (!cancellationToken.CanBeCanceled)
            {
                await task;
                return;
            }

            var cancelSignal = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            using (cancellationToken.Register(
                       static state => ((TaskCompletionSource<bool>)state!).TrySetResult(true),
                       cancelSignal))
            {
                Task finished = await Task.WhenAny(task, cancelSignal.Task);

                if (finished != task)
                    throw new OperationCanceledException(cancellationToken);

                // 先 await 原任务：异常要原样抛出，而不是被 WhenAny 吞掉
                await task;
            }
        }
    }
}