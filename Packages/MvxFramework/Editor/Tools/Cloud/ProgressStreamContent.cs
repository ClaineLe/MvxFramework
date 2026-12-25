#nullable enable
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace MvxGame.Editor.Cloud
{
    /// <summary>边读文件流边写请求体，用于上报上传进度；文件不会整体读入内存。</summary>
    internal sealed class ProgressStreamContent : HttpContent
    {
        private const int BufferSize = 64 * 1024;

        private readonly Stream _source;
        private readonly long _length;
        private readonly Action<long> _onProgress;

        public ProgressStreamContent(Stream source, long length, Action<long> onProgress)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _length = length;
            _onProgress = onProgress ?? throw new ArgumentNullException(nameof(onProgress));
        }

        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            var buffer = new byte[BufferSize];
            var remaining = _length;

            while (remaining > 0)
            {
                var toRead = (int)Math.Min(buffer.Length, remaining);
                var read = await _source.ReadAsync(buffer, 0, toRead).ConfigureAwait(false);

                if (read <= 0)
                    throw new IOException($"文件长度不足：声明 {_length} 字节，实际只读到 {_length - remaining} 字节。");

                await stream.WriteAsync(buffer, 0, read).ConfigureAwait(false);
                remaining -= read;
                _onProgress(_length - remaining);
            }
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _length;
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _source.Dispose();
            base.Dispose(disposing);
        }
    }
}