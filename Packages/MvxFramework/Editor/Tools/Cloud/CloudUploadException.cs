#nullable enable
using System;

namespace MvxGame.Editor.Cloud
{
    public sealed class CloudUploadException : Exception
    {
        public CloudUploadException(string message, long responseCode = 0, Exception? innerException = null)
            : base(message, innerException)
        {
            ResponseCode = responseCode;
        }

        /// <summary>HTTP 状态码；0 表示网络层失败。</summary>
        public long ResponseCode { get; }
    }
}