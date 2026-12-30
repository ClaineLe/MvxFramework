#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Presenters;
using MvxCross.Presenters.Hints;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Hosting;
using MvxFramework.Runtime.Hosting.Bootstrap;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 一次引导尝试创建的资源会话：持有引导视图、Host 句柄以及需要释放的引擎资源。
    /// 释放顺序显式固定为：清 UI → 释放图集请求处理 → 释放 Host/容器 → 卸载资源 → 销毁引导视图 → 销毁 YooAssets。
    /// 每一步独立容错且幂等，不再依赖 Task.Yield 或从 MvxHost.Current 反查服务。
    /// </summary>
    internal sealed class BootstrapSession
    {
        private MvxUnityHostHandle? _hostHandle;
        private IServiceProvider? _services;
        private IMvxUnityResourceLoader? _resourceLoader;
        private MvxSpriteAtlasRequestHandler? _atlasRequestHandler;
        private IMvxBootstrapView? _bootstrapView;
        private int _disposed;

        public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

        public void AttachBootstrapView(IMvxBootstrapView view)
        {
            if (IsDisposed)
            {
                SafeDisposeView(view);
                throw new ObjectDisposedException(nameof(BootstrapSession));
            }

            _bootstrapView = view;
        }

        /// <summary>引导成功后调用：销毁引导界面，但保留 Host 会话供应用运行期使用。</summary>
        public void DisposeBootstrapView()
        {
            var view = _bootstrapView;
            _bootstrapView = null;
            SafeDisposeView(view);
        }

        public void AttachHost(MvxUnityHostHandle handle)
        {
            if (handle == null) throw new ArgumentNullException(nameof(handle));

            if (IsDisposed)
            {
                handle.Dispose();
                throw new ObjectDisposedException(nameof(BootstrapSession));
            }

            _hostHandle = handle;
            _services = handle.Services;

            // 在引导阶段解析并保存，避免释放阶段按需 GetService 临时创建实例。
            _resourceLoader = _services.GetService<IMvxUnityResourceLoader>();
            _atlasRequestHandler = _services.GetService<MvxSpriteAtlasRequestHandler>();
        }

        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            await DisposeCoreAsync();
        }

        private async Task DisposeCoreAsync()
        {
            var handle = _hostHandle;
            var services = _services;
            var resourceLoader = _resourceLoader;
            var atlasRequestHandler = _atlasRequestHandler;
            var bootstrapView = _bootstrapView;

            _hostHandle = null;
            _services = null;
            _resourceLoader = null;
            _atlasRequestHandler = null;
            _bootstrapView = null;

            await RunStepAsync("ClearUI", async () =>
            {
                var presenter = services?.GetService<IMvxViewPresenter>();
                if (presenter != null)
                    await presenter.ChangePresentation(new MvxEngineClearPresentationHint());
            });

            await RunStepAsync("DisposeAtlasHandler", () =>
            {
                atlasRequestHandler?.Dispose();
                return Task.CompletedTask;
            });

            await RunStepAsync("DisposeHost", () =>
            {
                handle?.Dispose();
                return Task.CompletedTask;
            });

            await RunStepAsync("UnloadResources", async () =>
            {
                if (resourceLoader == null || !YooAssets.IsInitialized)
                    return;

                await resourceLoader.UnloadAllAsync();
            });

            await RunStepAsync("DestroyBootstrapView", () =>
            {
                SafeDisposeView(bootstrapView);
                return Task.CompletedTask;
            });

            await RunStepAsync("DestroyYooAssets", () =>
            {
                if (YooAssets.IsInitialized)
                    YooAssets.Destroy();
                return Task.CompletedTask;
            });
        }

        private static async Task RunStepAsync(string name, Func<Task> step)
        {
            try
            {
                await step();
            }
            catch (OperationCanceledException)
            {
                
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Mvx] 引导会话释放步骤 '{name}' 失败：{ex}");
            }
        }

        private static void SafeDisposeView(IMvxBootstrapView? view)
        {
            if (view == null) return;
            try { view.Dispose(); }
            catch (Exception ex) { Debug.LogWarning($"[Mvx] 销毁引导视图失败：{ex}"); }
        }
    }
}
