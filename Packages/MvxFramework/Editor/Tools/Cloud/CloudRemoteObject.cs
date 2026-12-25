#nullable enable
using System;

namespace MvxGame.Editor.Cloud
{
    /// <summary>
    /// 远端对象的最小信息，用于差量上传时与本地文件比对。
    /// </summary>
    public sealed class CloudRemoteObject
    {
        public string Key { get; }

        public long Size { get; }

        /// <summary>
        /// 已去掉引号的 ETag：简单上传时就是内容 MD5；分块上传形如 "md5-N"，无法直接比对。
        /// </summary>
        public string? ETag { get; }

        public DateTimeOffset? LastModified { get; }

        public CloudRemoteObject(string key, long size, string? etag, DateTimeOffset? lastModified)
        {
            Key = key;
            Size = size;
            ETag = etag;
            LastModified = lastModified;
        }
    }
}
