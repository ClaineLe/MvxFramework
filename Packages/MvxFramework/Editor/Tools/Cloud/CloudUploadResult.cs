#nullable enable
using System;

namespace MvxGame.Editor.Cloud
{
    public sealed class CloudUploadResult
    {
        public CloudUploadResult(string remoteKey, string url, long bytes, string? eTag, TimeSpan elapsed)
        {
            RemoteKey = remoteKey;
            Url = url;
            Bytes = bytes;
            ETag = eTag;
            Elapsed = elapsed;
        }

        public string RemoteKey { get; }
        public string Url { get; }
        public long Bytes { get; }
        public string? ETag { get; }
        public TimeSpan Elapsed { get; }

        public override string ToString()
            => $"{RemoteKey} ({Bytes} bytes, {Elapsed.TotalMilliseconds:F0} ms) -> {Url}";
    }
}