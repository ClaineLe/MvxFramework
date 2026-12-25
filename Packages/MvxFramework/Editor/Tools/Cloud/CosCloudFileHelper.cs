#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MvxGame.Editor.Cloud
{
    /// <summary>腾讯云 COS 上传实现（Editor 专用，无第三方 SDK）。</summary>
    public sealed class CosCloudFileHelper : IMvxCloudFileHelper
    {
        private static readonly HttpClient SharedClient = CreateClient();

        private readonly CosCloudOptions _options;

        public CosCloudFileHelper(CosCloudOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _options.Validate();
        }

        public CosCloudOptions Options => _options;

        public string GetUrl(string remoteKey, bool useCdn = true)
        {
            var key = NormalizeKey(remoteKey);
            var path = CosUrlEncoder.EncodePath(key);

            if (useCdn && !string.IsNullOrWhiteSpace(_options.CdnDomain))
            {
                var domain = _options.CdnDomain!.Trim();
                if (!domain.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    domain = $"{_options.GetScheme()}://{domain}";

                return $"{domain.TrimEnd('/')}/{path}";
            }

            return $"{_options.GetScheme()}://{_options.GetHost()}/{path}";
        }

        public async Task<CloudUploadResult> UploadAsync(
            string localFilePath,
            string? remoteKey = null,
            string? contentType = null,
            IProgress<CloudUploadProgress>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(localFilePath))
                throw new ArgumentException("本地文件路径不能为空。", nameof(localFilePath));
            if (!File.Exists(localFilePath))
                throw new FileNotFoundException($"找不到待上传文件：{localFilePath}", localFilePath);

            var key = NormalizeKey(remoteKey ?? Path.GetFileName(localFilePath));
            var mime = contentType ?? CloudMimeTypes.Get(Path.GetExtension(localFilePath));
            var length = new FileInfo(localFilePath).Length;

            return await UploadCoreAsync(
                    key, mime, length,
                    () => File.OpenRead(localFilePath),
                    progress, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task<CloudUploadResult> UploadBytesAsync(
            byte[] content,
            string remoteKey,
            string? contentType = null,
            IProgress<CloudUploadProgress>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            if (string.IsNullOrWhiteSpace(remoteKey))
                throw new ArgumentException("remoteKey 不能为空。", nameof(remoteKey));

            var key = NormalizeKey(remoteKey);
            var mime = contentType ?? "application/octet-stream";

            return await UploadCoreAsync(
                    key, mime, content.LongLength,
                    () => new MemoryStream(content, writable: false),
                    progress, cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task<bool> ExistsAsync(string remoteKey, CancellationToken cancellationToken = default)
        {
            var key = NormalizeKey(remoteKey);
            var encodedPath = "/" + CosUrlEncoder.EncodePath(key);

            using var response = await SendWithRetryAsync(
                    () => CreateRequest(HttpMethod.Head, BuildObjectUrl(encodedPath), encodedPath, null, null),
                    key,
                    cancellationToken,
                    status => status == HttpStatusCode.NotFound)
                .ConfigureAwait(false);

            return response.StatusCode != HttpStatusCode.NotFound;
        }

        public async Task<bool> DeleteAsync(string remoteKey, CancellationToken cancellationToken = default)
        {
            var key = NormalizeKey(remoteKey);
            var encodedPath = "/" + CosUrlEncoder.EncodePath(key);

            using var response = await SendWithRetryAsync(
                    () => CreateRequest(HttpMethod.Delete, BuildObjectUrl(encodedPath), encodedPath, null, null),
                    key,
                    cancellationToken,
                    status => status == HttpStatusCode.NotFound)
                .ConfigureAwait(false);

            return response.StatusCode != HttpStatusCode.NotFound;
        }

        public async Task<IReadOnlyList<CloudRemoteObject>> ListObjectsAsync(
            string prefix,
            CancellationToken cancellationToken = default)
        {
            var results = new List<CloudRemoteObject>();
            string? continuationToken = null;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var query = BuildListQuery(prefix, continuationToken);
                var url = $"{_options.GetScheme()}://{_options.GetHost()}/?{query}";

                using var response = await SendWithRetryAsync(
                        () => CreateRequest(HttpMethod.Get, url, "/", null, null, query),
                        $"list:{prefix}",
                        cancellationToken,
                        timeoutSeconds: Math.Max(_options.TimeoutSeconds, 60))
                    .ConfigureAwait(false);

                var xml = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var (items, truncated, next) = ParseListResponse(xml);
                results.AddRange(items);

                if (!truncated || string.IsNullOrEmpty(next)) break;

                continuationToken = next;
            }

            return results;
        }

        private static string BuildListQuery(string prefix, string? continuationToken)
        {
            var query = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["list-type"] = "2",
                ["max-keys"] = "1000",
                ["prefix"] = prefix ?? string.Empty,
            };

            if (!string.IsNullOrEmpty(continuationToken))
                query["continuation-token"] = continuationToken!;

            // 签名与请求必须使用同一份规范化 query（CosUrlEncoder 已按 key 升序）
            return CosUrlEncoder.CanonicalQuery(query);
        }

        private static (List<CloudRemoteObject> Items, bool IsTruncated, string? NextToken)
            ParseListResponse(string xml)
        {
            var items = new List<CloudRemoteObject>();

            if (string.IsNullOrWhiteSpace(xml))
                return (items, false, null);

            var root = XDocument.Parse(xml).Root;
            if (root == null)
                return (items, false, null);

            foreach (var node in root.Elements().Where(e => e.Name.LocalName == "Contents"))
            {
                var key = ChildValue(node, "Key");
                if (string.IsNullOrEmpty(key))
                    continue;

                _ = long.TryParse(ChildValue(node, "Size"), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out var size);

                var etag = ChildValue(node, "ETag")?.Trim('"');

                DateTimeOffset? lastModified = null;
                if (DateTimeOffset.TryParse(ChildValue(node, "LastModified"), CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal, out var parsed))
                    lastModified = parsed;

                items.Add(new CloudRemoteObject(key!, size, etag, lastModified));
            }

            var truncated = string.Equals(ChildValue(root, "IsTruncated"), "true",
                StringComparison.OrdinalIgnoreCase);

            return (items, truncated, ChildValue(root, "NextContinuationToken"));
        }

        /// <summary>按 LocalName 取子节点，避免 COS 返回带命名空间的 XML 时匹配不到。</summary>
        private static string? ChildValue(XElement parent, string name)
            => parent.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value;

        private async Task<CloudUploadResult> UploadCoreAsync(
            string key,
            string contentType,
            long totalBytes,
            Func<Stream> streamFactory,
            IProgress<CloudUploadProgress>? progress,
            CancellationToken cancellationToken)
        {
            var encodedPath = "/" + CosUrlEncoder.EncodePath(key);
            var url = BuildObjectUrl(encodedPath);
            var stopwatch = Stopwatch.StartNew();

            Func<HttpContent> contentFactory = () =>
            {
                var source = streamFactory();
                var content = new ProgressStreamContent(
                    source, totalBytes,
                    uploaded => progress?.Report(new CloudUploadProgress(key, uploaded, totalBytes)));

                content.Headers.TryAddWithoutValidation("Content-Type", contentType);
                return content;
            };

            using var response = await SendWithRetryAsync(
                    () => CreateRequest(HttpMethod.Put, url, encodedPath, contentType, contentFactory()),
                    key,
                    cancellationToken,
                    timeoutSeconds: GetUploadTimeoutSeconds(totalBytes))
                .ConfigureAwait(false);

            progress?.Report(new CloudUploadProgress(key, totalBytes, totalBytes));

            var etag = response.Headers.ETag?.Tag?.Trim('"');
            stopwatch.Stop();
            return new CloudUploadResult(key, GetUrl(key), totalBytes, etag, stopwatch.Elapsed);
        }

        /// <summary>
        /// 按文件大小估算上传超时：固定超时会误杀大文件，且重试会从头开始。
        /// 这里按最低 256 KB/s 估算，再加上 30 秒余量。
        /// </summary>
        private int GetUploadTimeoutSeconds(long totalBytes)
        {
            const long minBytesPerSecond = 256 * 1024;

            var estimatedSeconds = (int)Math.Ceiling(totalBytes / (double)minBytesPerSecond);
            return Math.Max(_options.TimeoutSeconds, estimatedSeconds + 30);
        }

        private async Task<HttpResponseMessage> SendWithRetryAsync(
            Func<HttpRequestMessage> requestFactory,
            string key,
            CancellationToken cancellationToken,
            Func<HttpStatusCode, bool>? acceptStatus = null,
            int? timeoutSeconds = null)
        {
            var effectiveTimeout = timeoutSeconds ?? _options.TimeoutSeconds;
            Exception? lastError = null;

            for (var attempt = 0; attempt <= _options.MaxRetryCount; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (attempt > 0)
                {
                    var delay = TimeSpan.FromMilliseconds(
                        _options.RetryDelay.TotalMilliseconds * Math.Pow(2, attempt - 1));
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                }

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(effectiveTimeout));

                HttpRequestMessage? request = null;
                try
                {
                    request = requestFactory();

                    var sendTask = SharedClient.SendAsync(
                        request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token);

                    // Mono 下 CTS 在个别网络状态下可能无法中断 socket 读，再加一层超时看门狗
                    var response = await WaitWithWatchdogAsync(sendTask, effectiveTimeout, key)
                        .ConfigureAwait(false);

                    if (response.IsSuccessStatusCode ||
                        (acceptStatus != null && acceptStatus(response.StatusCode)))
                    {
                        return response;
                    }

                    var statusCode = response.StatusCode;
                    var body = await ReadBodySafelyAsync(response, cancellationToken).ConfigureAwait(false);
                    response.Dispose();

                    // 5xx / 429 可重试，其余 4xx（签名、权限、参数错误）直接失败
                    if ((int)statusCode >= 500 || statusCode == HttpStatusCode.TooManyRequests)
                    {
                        lastError = new CloudUploadException(
                            $"COS 服务端错误 {(int)statusCode}：{TrimBody(body)}", (int)statusCode);
                        continue;
                    }

                    throw new CloudUploadException(
                        $"COS 请求失败：'{key}'，HTTP {(int)statusCode}，响应 {TrimBody(body)}", (int)statusCode);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    lastError = new TimeoutException($"请求 '{key}' 超时（{effectiveTimeout} 秒）。");
                }
                catch (TimeoutException ex)
                {
                    lastError = ex;
                }
                catch (HttpRequestException ex)
                {
                    lastError = ex;
                }
                catch (IOException ex)
                {
                    lastError = ex;
                }
                finally
                {
                    request?.Dispose();
                }
            }

            throw new CloudUploadException(
                $"请求 '{key}' 失败，已重试 {_options.MaxRetryCount} 次：{lastError?.Message}", 0, lastError);
        }

        private static async Task<HttpResponseMessage> WaitWithWatchdogAsync(
            Task<HttpResponseMessage> sendTask,
            int timeoutSeconds,
            string key)
        {
            var finished = await Task.WhenAny(
                    sendTask,
                    Task.Delay(TimeSpan.FromSeconds(timeoutSeconds + 10)))
                .ConfigureAwait(false);

            if (finished != sendTask)
            {
                // 观察可能迟到的异常，避免未观察异常
                _ = sendTask.ContinueWith(
                    t => { _ = t.Exception; },
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default);

                // 若原请求最终成功，释放迟到的响应
                _ = sendTask.ContinueWith(
                    t => t.Result.Dispose(),
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnRanToCompletion,
                    TaskScheduler.Default);

                throw new TimeoutException($"请求 '{key}' 超过 {timeoutSeconds + 10} 秒没有响应。");
            }

            return await sendTask.ConfigureAwait(false);
        }

        /// <summary>
        /// 读取错误响应体，最多等 5 秒。避免响应头已到、body 卡住时永久等待。
        /// </summary>
        private static async Task<string> ReadBodySafelyAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            var readTask = response.Content.ReadAsStringAsync();

            var finished = await Task.WhenAny(
                    readTask,
                    Task.Delay(TimeSpan.FromSeconds(5), cancellationToken))
                .ConfigureAwait(false);

            if (finished != readTask)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _ = readTask.ContinueWith(
                    t => { _ = t.Exception; },
                    CancellationToken.None,
                    TaskContinuationOptions.OnlyOnFaulted,
                    TaskScheduler.Default);

                return "<读取响应体超时>";
            }

            return await readTask.ConfigureAwait(false);
        }

        private HttpRequestMessage CreateRequest(
            HttpMethod method,
            string url,
            string encodedPath,
            string? contentType,
            HttpContent? content,
            string canonicalQuery = "")
        {
            var uri = new Uri(url, UriKind.Absolute);
            var request = new HttpRequestMessage(method, uri) { Content = content };
            request.Headers.ExpectContinue = false;

            var signHeaders = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["host"] = uri.IsDefaultPort ? uri.Host : uri.Authority,
            };

            if (!string.IsNullOrEmpty(contentType))
                signHeaders["content-type"] = contentType!;

            // ACL 只在创建/覆盖对象时才有意义；GET 列目录、DELETE 带上反而可能被服务端判为非法参数
            if (!string.IsNullOrEmpty(_options.Acl) && method == HttpMethod.Put)
            {
                signHeaders["x-cos-acl"] = _options.Acl!;
                request.Headers.TryAddWithoutValidation("x-cos-acl", _options.Acl!);
            }

            if (!string.IsNullOrEmpty(_options.SecurityToken))
                request.Headers.TryAddWithoutValidation("x-cos-security-token", _options.SecurityToken!);

            request.Headers.TryAddWithoutValidation(
                "Authorization",
                CosSignatureV5.CreateAuthorization(
                    _options, method.Method, encodedPath, canonicalQuery, signHeaders, DateTimeOffset.UtcNow));

            return request;
        }

        private static HttpClient CreateClient()
        {
            // COS 要求 TLS 1.2，Unity 的 Mono 默认协议可能偏旧
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            // Mono 默认只有 2 个连接，并发上传会排队；100-continue 在某些网络下会长时间等待
            ServicePointManager.DefaultConnectionLimit = 32;
            ServicePointManager.Expect100Continue = false;

            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.None,
            };

            return new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
        }

        private string BuildObjectUrl(string encodedPath)
            => $"{_options.GetScheme()}://{_options.GetHost()}{encodedPath}";

        private string NormalizeKey(string remoteKey)
        {
            if (string.IsNullOrWhiteSpace(remoteKey))
                throw new ArgumentException("remoteKey 不能为空。", nameof(remoteKey));

            var key = remoteKey.Replace('\\', '/').TrimStart('/');
            var prefix = _options.KeyPrefix?.Trim().Trim('/');

            if (!string.IsNullOrEmpty(prefix) &&
                !key.StartsWith(prefix + "/", StringComparison.Ordinal))
            {
                key = $"{prefix}/{key}";
            }

            return key;
        }

        private static string TrimBody(string? body)
        {
            if (string.IsNullOrEmpty(body)) return "<empty>";

            var text = body!.Replace("\r", " ").Replace("\n", " ");
            return text.Length <= 300 ? text : text.Substring(0, 300) + "…";
        }
    }
}
