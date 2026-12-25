#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.EngineAssets.YooAssets
{
    public sealed class YooAssetLoader : MvxUnityResourceLoader, IYooAssetLoader
    {
        private readonly ResourcePackage _package;
        private readonly object _gate = new();
        private readonly Dictionary<UnityEngine.Object, AssetHandle> _handles = new();

        public YooAssetLoader(ResourcePackage package)
            => _package = package ?? throw new ArgumentNullException(nameof(package));

        /// <summary>
        /// 按定位地址异步加载资源。加载失败抛异常（不返回 null）。
        /// </summary>
        public override Task<T> LoadAsync<T>(string assetKey, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(assetKey))
                throw new ArgumentException("assetKey 不能为空。", nameof(assetKey));

            ct.ThrowIfCancellationRequested();

            var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

            AssetHandle handle;
            try
            {
                handle = _package.LoadAssetAsync<T>(assetKey);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
                return tcs.Task;
            }

            handle.Completed += h =>
            {
                // 已取消：释放刚拿到的句柄，避免泄漏
                if (ct.IsCancellationRequested)
                {
                    tcs.TrySetCanceled(ct);
                    SafeRelease(h);
                    return;
                }

                var asset = h.GetAssetObject<T>();
                if (asset == null)
                {
                    tcs.TrySetException(new InvalidOperationException(
                        $"YooAsset 找不到资源或类型不符: '{assetKey}' ({typeof(T).Name})"));
                    SafeRelease(h);
                    return;
                }

                lock (_gate) _handles[asset] = h;    // 记下句柄，供 UnloadAsync
                tcs.TrySetResult(asset);
            };

            return tcs.Task;
        }

        /// <summary>
        /// 卸载单个资源（释放对应句柄）。
        /// </summary>
        public override Task UnloadAsync(UnityEngine.Object asset)
        {
            if (asset == null)
                return Task.CompletedTask;

            AssetHandle? handle;
            lock (_gate)
            {
                if (!_handles.TryGetValue(asset, out handle))
                    return Task.CompletedTask;
                _handles.Remove(asset);
            }

            SafeRelease(handle!);
            return Task.CompletedTask;
        }

        /// <summary>强制卸载当前加载的全部资源（含未被跟踪的句柄），并等待回收完成。</summary>
        public override async Task UnloadAllAsync()
        {
            // 句柄交给 YooAsset 统一释放（shouldReleaseHandles: true），
            // 这里只需保持自身状态一致
            lock (_gate)
                _handles.Clear();

            // ★ 必须用"强制回收"而非"回收未使用"：
            //   UnloadUnusedAssetsAsync 只回收引用计数归零的资源，
            //   热重启时视图 Destroy 延迟 / 存在漏跟踪句柄，会回收不掉，
            //   导致下次 LoadPackageManifestAsync 报 "Found loaded bundles before updating the manifest"。
            var op = _package.UnloadAllAssetsAsync();
            while (!op.IsDone)
                await Task.Yield();

            if (op.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"强制卸载资源失败: {op.Error}");
        }

        public string[] GetAddressKeys(string tag, string? extension)
        {
            var assetInfos = this._package.GetAssetInfos(tag);
            var addresses = new List<string>();
            for (var i = 0; i < assetInfos.Length; i++)
            {
                if(string.IsNullOrWhiteSpace(extension))
                    addresses.Add(assetInfos[i].Address);
                else if(assetInfos[i].AssetPath.EndsWith(extension))
                    addresses.Add(assetInfos[i].Address);
            }
            return addresses.ToArray();
        }

        public string[] GetAddressKeys(string[] tags, string? extension)
        {
            var assetInfos = this._package.GetAssetInfos(tags);
            var addresses = new List<string>();
            for (var i = 0; i < assetInfos.Length; i++)
            {
                if(string.IsNullOrWhiteSpace(extension))
                    addresses.Add(assetInfos[i].Address);
                else if(assetInfos[i].AssetPath.EndsWith(extension))
                    addresses.Add(assetInfos[i].Address);
            }
            return addresses.ToArray();
        }

        private static void SafeRelease(AssetHandle handle)
        {
            try { handle.Release(); }
            catch { /* 句柄可能已失效，忽略 */ }
        }
    }
}
