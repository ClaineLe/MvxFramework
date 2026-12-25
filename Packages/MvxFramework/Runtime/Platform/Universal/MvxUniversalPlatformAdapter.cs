using System;
using UnityEngine;

namespace MvxFramework.Runtime.Platform
{
#nullable enable

    public class MvxUniversalPlatformAdapter : IMvxPlatformAdapter
    {
        private const string InstallIdKey = "mvx.platform.client_id";
        private const string InstallIdPrefix = "ci1_";
        
        private string? _installationId;
        public string InstallationId => _installationId ??= ResolveInstallationId();

        protected virtual string ResolveInstallationId()
        {
            var stored = GetPersistent(InstallIdKey);
            if (!string.IsNullOrWhiteSpace(stored))
                return stored;

            var generated = InstallIdPrefix + Guid.NewGuid().ToString("N");
            try
            {
                SetPersistent(InstallIdKey, generated);

                // 多实例/写入失败兜底：以落盘值为准
                var persisted = GetPersistent(InstallIdKey);
                if (!string.IsNullOrWhiteSpace(persisted) && persisted != generated)
                {
                    Debug.LogWarning("[Mvx] InstallationId 被其它实例覆盖，采用落盘值。");
                    return persisted;
                }
            }
            catch (Exception ex)
            {
                // 存储不可用：本次运行内保持稳定，重启会变（符合安装级 ID 的语义）
                Debug.LogWarning($"[Mvx] InstallationId 落盘失败，使用临时值: {ex.Message}");
            }

            return generated;
        }

        /// <summary>
        /// 从启动 URL 的 query 中取值。
        /// - 返回 null：key 不存在，或当前平台没有启动 URL。
        /// - 返回 ""  ：key 存在但无值（?key 或 ?key=）。
        /// - 同 key 多次出现返回第一个；key 大小写敏感（RFC 3986）。
        /// 注意：仅对「启动时」URL 有效（WebGL 页面 URL / 移动端首次 deep link），
        /// 运行中后续 deep link 请监听 Application.deepLinkActivated。
        /// </summary>
        public virtual string? GetLaunchArgument(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            var url = Application.absoluteURL;
            if (string.IsNullOrEmpty(url))
                return null;

            // 去掉 fragment（# 之后不属于 query）
            var hash = url.IndexOf('#');
            if (hash >= 0)
                url = url.Substring(0, hash);

            var q = url.IndexOf('?');
            if (q < 0 || q == url.Length - 1)
                return null;

            // 若需要 form 语义，把这里的 Decode 换成: s.Replace('+', ' ') 再 Unescape
            foreach (var pair in url.Substring(q + 1).Split('&'))
            {
                if (pair.Length == 0)
                    continue;

                var eq = pair.IndexOf('=');
                var rawName = eq < 0 ? pair : pair.Substring(0, eq);

                if (!string.Equals(Uri.UnescapeDataString(rawName), key, StringComparison.Ordinal))
                    continue;

                return eq < 0
                    ? string.Empty
                    : Uri.UnescapeDataString(pair.Substring(eq + 1));   // ← 去掉 Replace('+',' ')
            }

            return null;
        }

        public virtual void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public virtual void OpenUrl(string url) => Application.OpenURL(url);

        public virtual string? GetPersistent(string key, string? defaultValue = null)
            => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : defaultValue;
        
        public virtual void SetPersistent(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
        }

        public virtual void DeletePersistent(string key)
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        public virtual bool HasPersistent(string key)
            => PlayerPrefs.HasKey(key);

        public virtual Rect GetSafeArea() => Screen.safeArea;
    }
}