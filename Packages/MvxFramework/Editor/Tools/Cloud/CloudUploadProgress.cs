#nullable enable
namespace MvxGame.Editor.Cloud
{
    public readonly struct CloudUploadProgress
    {
        public CloudUploadProgress(string remoteKey, long uploadedBytes, long totalBytes)
        {
            RemoteKey = remoteKey;
            UploadedBytes = uploadedBytes;
            TotalBytes = totalBytes;
        }

        public string RemoteKey { get; }
        public long UploadedBytes { get; }
        public long TotalBytes { get; }

        /// <summary>0~1。</summary>
        public double Value => TotalBytes <= 0 ? 0d : (double)UploadedBytes / TotalBytes;
    }
}
