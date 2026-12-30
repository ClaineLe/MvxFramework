using System;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Localization;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    /// <summary>
    /// 资源装配：定位版本 → 激活清单 → 下载差异。
    /// <para>版本号只决定"用哪份清单"；是否需要下载由 YooAsset 按缓存差集决定。</para>
    /// <para>前置：YooAssetsBootstrapStep 已完成包初始化并把 ResourcePackage 存入黑板。</para>
    /// </summary>
    public sealed class UpdateBootstrapStep : IMvxBootstrapStep
    {
        public string Name => MvxL10n.StepUpdate;

        private readonly int _maxConcurrency;
        private readonly int _retryCount;
        private readonly int _timeoutSeconds;
        
        private IMvxBootstrapView? _bootstrapView;
        private IMvxTextProvider _textProvider; 

        public UpdateBootstrapStep(int maxConcurrency = 10, int retryCount = 3, int timeoutSeconds = 30)
        {
            _maxConcurrency = Math.Max(1, maxConcurrency);
            _retryCount     = Math.Max(0, retryCount);
            _timeoutSeconds = Math.Max(1, timeoutSeconds);
        }

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            _bootstrapView = blackboard.Get<IMvxBootstrapView>();
            _textProvider = blackboard.Get<IMvxTextProvider>();
            
            var package       = blackboard.Get<ResourcePackage>();
            var playMode      = blackboard.Get<EPlayMode>();
            var isOnline = playMode is EPlayMode.HostPlayMode or EPlayMode.WebPlayMode;

            blackboard.TryGet<MvxBackendConfig>(out var backendConfig);
            var pinned = isOnline ? backendConfig?.latestResVersion.Trim() : null;

            string targetVersion;
            if (!string.IsNullOrEmpty(pinned))
            {
                // 后台锁定：不请求版本指针
                targetVersion = pinned;
                Debug.Log($"[Mvx] 生效版本（后台锁定）：{targetVersion}");
            }
            else
            {
                // 离线 / 编辑器模拟：读内置清单（Builtin / Editor FS 提供版本号）
                targetVersion = await RequestVersionAsync(package, _bootstrapView, ct);

                if (isOnline)
                    Debug.LogWarning($"[Mvx] 联机模式但没有后台版本号（可能热重启跳过了降级），回退内置清单：{targetVersion}");
                else
                    Debug.Log($"[Mvx] 生效版本（内置清单）：{targetVersion}");
            }


            var manifestOp = package.LoadPackageManifestAsync(new LoadPackageManifestOptions(targetVersion, _timeoutSeconds));
            var operationName = _textProvider.Translate(MvxL10n.TextLoadManifest);
            await MvxBootstrapUtil.AwaitOpAsync(operationName, manifestOp, _bootstrapView, ct, _timeoutSeconds);
            if (manifestOp.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"加载清单失败（version={targetVersion}）: {manifestOp.Error}");

            var appliedVersion = package.GetPackageVersion();
            Debug.Log($"[Mvx] 清单已激活：{appliedVersion}");

            var downloader = package.CreateResourceDownloader(new ResourceDownloaderOptions(_maxConcurrency, _retryCount));
            var totalDownloadCount = downloader.TotalDownloadCount;  
            if (totalDownloadCount == 0)
            {
                Debug.Log($"[Mvx] 无需下载：{appliedVersion}");
                _bootstrapView.SetProgress(1f, _textProvider.Translate(MvxL10n.ProgressUpdateDone));
                return;
            }

            var totalDownloadSize = downloader.TotalDownloadBytes / 1024f / 1024f;
            Debug.Log($"[Mvx] 开始下载：{totalDownloadCount} 个 / {totalDownloadSize:F2} MB（version={appliedVersion}）");

            if (!await UserConfirmAsync(totalDownloadCount, totalDownloadSize, appliedVersion, ct))
            {
                Debug.LogWarning("[Mvx] 取消将退出游戏");

#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                throw new OperationCanceledException("取消将退出游戏");
            }


            downloader.StartDownload();
            while (!downloader.IsDone)
            {
                if (ct.IsCancellationRequested)
                {
                    downloader.CancelDownload();
                    ct.ThrowIfCancellationRequested();
                }
                _bootstrapView.SetProgress(downloader.Progress, $"[{downloader.Progress:00.00%}]");
                await Task.Yield();
            }

            if (ct.IsCancellationRequested)
            {
                downloader.CancelDownload();
                ct.ThrowIfCancellationRequested();
            }

            if (downloader.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"资源热更失败: {downloader.Error}");

            Debug.Log($"[Mvx] 资源更新完成：{appliedVersion}");
            _bootstrapView.SetProgress(1f, $"[100%]");
        }

        private async Task<bool> UserConfirmAsync(
            int totalDownloadCount, float totalDownloadSize, string appliedVersion, CancellationToken ct)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = ct.Register(() => tcs.TrySetCanceled(ct));

            if (_bootstrapView == null)
            {
                Debug.Log("[Mvx] 没有热更界面");
                return true;
            }

            var title = _textProvider.Translate(MvxL10n.UpdateTitle);
            var message = _textProvider.Translate(MvxL10n.UpdateMessage, totalDownloadCount, totalDownloadSize, appliedVersion);
            var confirmText = _textProvider.Translate(MvxL10n.CommonConfirm);
            var cancelText = _textProvider.Translate(MvxL10n.CommonCancel);
            _bootstrapView.ShowConfirm(title, message, confirmText, cancelText, result => tcs.TrySetResult(result));
            return await tcs.Task;
        }

        private async Task<string> RequestVersionAsync(
            ResourcePackage package, IMvxBootstrapView view, CancellationToken ct)
        {
            var op = package.RequestPackageVersionAsync(
                new RequestPackageVersionOptions(true, _timeoutSeconds));
            var operationName = _textProvider.Translate(MvxL10n.TextReqVersion);
            await MvxBootstrapUtil.AwaitOpAsync(operationName, op, view, ct, _timeoutSeconds);

            if (op.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"请求版本失败: {op.Error}");

            return op.PackageVersion;
        }
    }
}
