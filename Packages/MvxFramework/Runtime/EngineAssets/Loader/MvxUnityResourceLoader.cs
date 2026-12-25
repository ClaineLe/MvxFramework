#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// Unity Resources 版资源加载器。
    /// assetKey = Resources 目录内的路径(不带扩展名),如 "Prefabs/Views/LobbyScreen"。
    /// 将来切 YooAsset:替换为另一个 IMvxEngineAssetLoader&lt;Object&gt; 实现即可,引擎与业务代码不动。
    /// </summary>
    public class MvxUnityResourceLoader : IMvxUnityResourceLoader
    {
        private readonly object _gate = new();
        private readonly HashSet<Object> _tracked = new();

        public virtual async Task<T> LoadAsync<T>(string assetKey, CancellationToken ct = default)
            where T : Object
        {
            if (string.IsNullOrWhiteSpace(assetKey))
                throw new System.ArgumentException("assetKey 不能为空。", nameof(assetKey));

            ct.ThrowIfCancellationRequested();

            var request = Resources.LoadAsync<T>(assetKey);
            
            var tcs = new TaskCompletionSource<AsyncOperation>();
            request.completed += tcs.SetResult;
            await tcs.Task;
            request.completed -= tcs.SetResult;

            var asset = request.asset as T;
            
            if (request.asset == null || asset == null)
                throw new System.InvalidOperationException(
                    $"Resources 中找不到资源: '{assetKey}' (请检查路径/拼写,不要带扩展名)");
            lock (_gate) 
                _tracked.Add(asset);
            return asset;
        }

        public virtual Task UnloadAsync(Object asset)
        {
            if (asset == null)
                return Task.CompletedTask;

            lock (_gate) _tracked.Remove(asset);
            return Task.CompletedTask;
        }

        public virtual async Task UnloadAllAsync()
        {
            lock (_gate) 
                _tracked.Clear();
            var asyncOperation = Resources.UnloadUnusedAssets();
            var tcs = new TaskCompletionSource<AsyncOperation>();
            asyncOperation.completed += tcs.SetResult;
            await tcs.Task;
            asyncOperation.completed -= tcs.SetResult;
        }

        /// <summary>
        /// Resources 中是否存在指定文本资源(路径不带扩展名)。
        /// 通过尝试加载 TextAsset 判断;不存在返回 null,故 !null 即存在。
        /// </summary>
        public bool ResourceExists(string resourcePath)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
                throw new System.ArgumentException("resourcePath 不能为空。", nameof(resourcePath));

            return Resources.Load<TextAsset>(resourcePath) != null;
        }

        /// <summary>
        /// 读取指定文本资源的内容;资源不存在返回 null。
        /// </summary>
        public string? GetTextResource(string resourcePath)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
                throw new System.ArgumentException("resourcePath 不能为空。", nameof(resourcePath));

            return Resources.Load<TextAsset>(resourcePath)?.text;
        }

        /// <summary>
        /// 以 Stream 方式读取文本资源的原始字节。
        /// 注意:Resources 没有原生流接口,这里基于 TextAsset.bytes 转为 MemoryStream;
        /// 回调必须同步使用该流(using 包裹,回调返回后即释放)。
        /// </summary>
        public void GetResourceStream(string resourcePath, System.Action<Stream> streamAction)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
                throw new System.ArgumentException("resourcePath 不能为空。", nameof(resourcePath));
            if (streamAction == null)
                throw new System.ArgumentNullException(nameof(streamAction));

            var asset = Resources.Load<TextAsset>(resourcePath)
                        ?? throw new System.InvalidOperationException($"Resources 中找不到文本资源: '{resourcePath}'");

            using var stream = new MemoryStream(asset.bytes);
            streamAction(stream);
        }
    }
}