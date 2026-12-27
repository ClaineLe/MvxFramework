#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Hosting;

namespace MvxFramework.Runtime.Hosting
{
    /// <summary>
    /// 一次 Host 构建的所有权凭据：持有 host 与 DI 容器，释放时幂等。
    /// 由引导会话保存，热重启/退出时统一释放，不再从全局 MvxHost.Current 反查。
    /// </summary>
    public sealed class MvxUnityHostHandle : IDisposable
    {
        private int _disposed;

        public MvxHost Host { get; }
        public IServiceProvider Services { get; }

        internal MvxUnityHostHandle(MvxHost host, IServiceProvider services)
        {
            Host = host ?? throw new ArgumentNullException(nameof(host));
            Services = services ?? throw new ArgumentNullException(nameof(services));
        }

        public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            if (Host is IDisposable disposableHost)
            {
                disposableHost.Dispose();
                return;
            }

            if (Services is IDisposable disposableServices)
                disposableServices.Dispose();
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return default;
        }
    }
}
