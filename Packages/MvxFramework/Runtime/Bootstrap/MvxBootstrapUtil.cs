using System;
using System.Threading;
using System.Threading.Tasks;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using UnityEngine;
using UnityEngine.Networking;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable 
    public class MvxBootstrapUtil
    {
        public static T LoadResource<T>(string path) where T : UnityEngine.Object
        {
            return Resources.Load<T>(path);
        } 
        
        public static async Task<T> LoadResourceAsync<T>(string path, CancellationToken ct = default) where T : UnityEngine.Object
        {
            ct.ThrowIfCancellationRequested();

            var request = Resources.LoadAsync<T>(path);
            var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

            request.completed += _ =>
            {
                if (ct.IsCancellationRequested)
                {
                    tcs.TrySetCanceled(ct);
                    return;
                }

                if (request.asset == null)
                {
                    tcs.TrySetException(new InvalidOperationException($"Failed to load resource: {path}"));
                    return;
                }

                if (request.asset is not T asset)
                {
                    tcs.TrySetException(new InvalidOperationException(
                        $"Failed to convert loaded asset to {typeof(T).Name}"));
                    return;
                }

                tcs.TrySetResult(asset);
            };

            return await tcs.Task;
        }

        /// <summary>卸载非 GameObject/Component 的 Resources 资源（如 TextAsset）。</summary>
        public static void UnloadAsset(UnityEngine.Object asset)
        {
            if (asset != null) Resources.UnloadAsset(asset);
        }

        /// <summary>回收所有无引用资源（较慢，避免频繁调用）。</summary>
        public static AsyncOperation UnloadUnused() => Resources.UnloadUnusedAssets();
        
        public static async Task<string> HttpGetStringAsync(string url, int timeoutMilliseconds, Action<float>? onProgress, CancellationToken ct)
        {
            using var request = UnityWebRequest.Get(url);
            request.timeout = Math.Max(1, timeoutMilliseconds / 1000);

            var op = request.SendWebRequest();
            while (!op.isDone)
            {
                if (ct.IsCancellationRequested)
                {
                    request.Abort();
                    ct.ThrowIfCancellationRequested();
                }

                onProgress?.Invoke(op.progress);
                await Task.Yield();
            }

            if (request.result != UnityWebRequest.Result.Success)
                throw new InvalidOperationException($"渠道配置拉取失败: {url} — {request.error}");

            return request.downloadHandler.text;
        }
        
        public static async Task<T?> LoadJsonAsync<T>(string url, int timeoutMilliseconds, Action<float>? onProgress, CancellationToken ct)
        {
            var json = await HttpGetStringAsync(url, timeoutMilliseconds, onProgress, ct);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }
        
        /// <summary>驱动 YooAsset 操作：主线程让帧 + 上报进度 + 响应取消。</summary>
        public static async Task AwaitOpAsync(string operationName,
            AsyncOperationBase op,
            IMvxBootstrapView bootstrapView,
            CancellationToken ct,
            float timeoutSeconds = 30f)
        {
            var deadline = Time.realtimeSinceStartup + Math.Max(1f, timeoutSeconds);
            while (!op.IsDone)
            {
                ct.ThrowIfCancellationRequested();

                if (Time.realtimeSinceStartup > deadline)
                    throw new TimeoutException(
                        $"资源操作超时（>{timeoutSeconds:F0}s）：{operationName}，Progress={op.Progress:F2}");

                bootstrapView.SetProgress(op.Progress, operationName);
                await Task.Yield();
            }

            ct.ThrowIfCancellationRequested();
        }
    }
}