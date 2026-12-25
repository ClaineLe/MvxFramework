#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MvxGame.Editor.Cloud
{
    /// <summary>
    /// 云端文件上传抽象（仅 Editor 使用；实现基于 HttpClient，可在后台线程调用）。
    /// </summary>
    public interface IMvxCloudFileHelper
    {
        /// <summary>获取对象的访问地址，优先返回 CDN 域名。</summary>
        string GetUrl(string remoteKey, bool useCdn = true);

        Task<CloudUploadResult> UploadAsync(
            string localFilePath,
            string? remoteKey = null,
            string? contentType = null,
            IProgress<CloudUploadProgress>? progress = null,
            CancellationToken cancellationToken = default);

        Task<CloudUploadResult> UploadBytesAsync(
            byte[] content,
            string remoteKey,
            string? contentType = null,
            IProgress<CloudUploadProgress>? progress = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(string remoteKey, CancellationToken cancellationToken = default);

        /// <summary>
        /// 列出指定前缀下的所有对象（自动翻页），用于差量上传。
        /// prefix 为空表示整个桶；返回值中不包含目录占位对象。
        /// </summary>
        Task<IReadOnlyList<CloudRemoteObject>> ListObjectsAsync(
            string prefix,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string remoteKey, CancellationToken cancellationToken = default);
    }
}