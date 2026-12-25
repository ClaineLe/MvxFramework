#nullable enable
using System;

namespace MvxGame.Editor.Cloud
{
    public sealed class CosCloudOptions
    {
        public string SecretId { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>STS 临时密钥的 Token；使用长期密钥时留空。</summary>
        public string? SecurityToken { get; set; }

        /// <summary>存储桶全名（含 APPID），如 game-assets-1250000000。</summary>
        public string Bucket { get; set; } = string.Empty;

        /// <summary>地域，如 ap-guangzhou。</summary>
        public string Region { get; set; } = string.Empty;

        /// <summary>自定义访问域名；留空使用 {Bucket}.cos.{Region}.myqcloud.com。</summary>
        public string? Endpoint { get; set; }

        /// <summary>CDN 域名，可带协议，如 https://cdn.example.com。</summary>
        public string? CdnDomain { get; set; }

        /// <summary>对象键统一前缀，如 bundles/1.0.0。</summary>
        public string? KeyPrefix { get; set; }

        public bool UseHttps { get; set; } = true;

        /// <summary>对象 ACL，如 public-read；留空则使用存储桶默认策略。</summary>
        public string? Acl { get; set; }

        public TimeSpan SignatureLifetime { get; set; } = TimeSpan.FromMinutes(30);

        /// <summary>单次请求超时（秒）。</summary>
        public int TimeoutSeconds { get; set; } = 120;

        /// <summary>失败重试次数（不含首次）。</summary>
        public int MaxRetryCount { get; set; } = 3;

        public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);

        public string GetScheme() => UseHttps ? "https" : "http";

        public string GetHost()
        {
            if (!string.IsNullOrWhiteSpace(Endpoint))
            {
                var endpoint = Endpoint!.Trim().TrimEnd('/');
                var index = endpoint.IndexOf("://", StringComparison.Ordinal);
                return index >= 0 ? endpoint.Substring(index + 3) : endpoint;
            }

            if (string.IsNullOrWhiteSpace(Bucket) || string.IsNullOrWhiteSpace(Region))
                throw new InvalidOperationException("CosCloudOptions: 必须配置 Bucket 和 Region（或直接配置 Endpoint）。");

            return $"{Bucket.Trim()}.cos.{Region.Trim().ToLowerInvariant()}.myqcloud.com";
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(SecretId))
                throw new InvalidOperationException("CosCloudOptions: SecretId 不能为空。");
            if (string.IsNullOrWhiteSpace(SecretKey))
                throw new InvalidOperationException("CosCloudOptions: SecretKey 不能为空。");
            if (TimeoutSeconds <= 0)
                throw new InvalidOperationException("CosCloudOptions: TimeoutSeconds 必须大于 0。");
            if (MaxRetryCount < 0)
                throw new InvalidOperationException("CosCloudOptions: MaxRetryCount 不能小于 0。");
            if (SignatureLifetime <= TimeSpan.Zero)
                throw new InvalidOperationException("CosCloudOptions: SignatureLifetime 必须大于 0。");

            _ = GetHost();
        }
    }
}
