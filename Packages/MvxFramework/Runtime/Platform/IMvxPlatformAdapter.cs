using UnityEngine;

namespace MvxFramework.Runtime.Platform
{
#nullable enable
    public interface IMvxPlatformAdapter
    {
        /// <summary>
        /// 客户端自生成的持久化标识（灰度/白名单用）。
        /// 随机生成、可伪造、重装/清缓存会变，禁止用于风控、账号唯一性或付费去重。
        /// </summary>
        string InstallationId { get; }

        /// <summary>启动参数：WebGL 取 URL query，小游戏取平台 launch options。没有返回 null。</summary>
        string? GetLaunchArgument(string key);

        void Quit();
        
        void OpenUrl(string url);

        
        public string? GetPersistent(string key, string? defaultValue = null);
        
        public void SetPersistent(string key, string value);
        
        public void DeletePersistent(string key);
        
        public bool HasPersistent(string key);
        
        public Rect GetSafeArea();
    }
}