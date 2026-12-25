#nullable enable
using System;
using UnityEditor;

namespace MvxGame.Editor.Cloud
{
    /// <summary>
    /// 编辑器内持久化配置。
    /// 注意：Unity 2022.3 的 FilePathAttribute.Location 只有 PreferencesFolder / ProjectFolder，
    /// 没有 ProjectSettings；这里用 ProjectFolder + 相对项目根目录的路径，
    /// 最终文件为 &lt;Project&gt;/ProjectSettings/CosUploadSettings.asset。
    /// </summary>
    [FilePath("ProjectSettings/CosUploadSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class CosUploadSettings : ScriptableSingleton<CosUploadSettings>
    {
        public string SecretId = string.Empty;
        public string SecretKey = string.Empty;
        public string SecurityToken = string.Empty;
        public string Bucket = string.Empty;
        public string Region = "ap-guangzhou";
        public string Endpoint = string.Empty;
        public string CdnDomain = string.Empty;
        public string KeyPrefix = string.Empty;
        public string Acl = "public-read";

        public string LocalDirectory = string.Empty;
        public bool Recursive = true;
        public bool ExcludeMetaFiles = true;
        public bool SkipExisting;

        /// <summary>差量上传：先列出远端对象，只上传新增/变更的文件。</summary>
        public bool DiffUpload;

        /// <summary>差量模式下删除「远端有、本地无」的对象（镜像同步，慎用）。</summary>
        public bool DeleteRemoteOrphans;

        public int Concurrency = 4;
        public int TimeoutSeconds = 120;
        public int MaxRetryCount = 3;

        public void SaveSettings() => Save(true);

        public CosCloudOptions ToOptions()
        {
            // 密钥也可用环境变量注入，避免写进 ProjectSettings
            var secretId = FirstNonEmpty(SecretId, Environment.GetEnvironmentVariable("COS_SECRET_ID"));
            var secretKey = FirstNonEmpty(SecretKey, Environment.GetEnvironmentVariable("COS_SECRET_KEY"));
            var token = FirstNonEmpty(SecurityToken, Environment.GetEnvironmentVariable("COS_SECURITY_TOKEN"));

            return new CosCloudOptions
            {
                SecretId = secretId,
                SecretKey = secretKey,
                SecurityToken = string.IsNullOrEmpty(token) ? null : token,
                Bucket = Bucket.Trim(),
                Region = Region.Trim(),
                Endpoint = NullIfEmpty(Endpoint),
                CdnDomain = NullIfEmpty(CdnDomain),
                KeyPrefix = NullIfEmpty(KeyPrefix),
                Acl = NullIfEmpty(Acl),
                TimeoutSeconds = Math.Max(1, TimeoutSeconds),
                MaxRetryCount = Math.Max(0, MaxRetryCount),
            };
        }

        private static string FirstNonEmpty(string? value, string? fallback)
            => !string.IsNullOrWhiteSpace(value) ? value!.Trim() : (fallback ?? string.Empty);

        private static string? NullIfEmpty(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value!.Trim();
    }
}
