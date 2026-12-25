#nullable enable
using MvvmCross.Plugin.Settings;

namespace MvxFramework.Runtime.Platform
{
    /// <summary>
    /// 介质 Store 的宿主实现：转发到平台适配器。
    /// 具体介质由平台决定（PlayerPrefs / 小游戏 storage / WebGL localStorage），这里不做判断。
    /// </summary>
    public sealed class PlatformSettingsStore : IMvxSettingsStore
    {
        public string? GetString(string key, string? defaultValue = null)
            => MvxPlatform.Current.GetPersistent(key, defaultValue);

        public void SetString(string key, string value)
            => MvxPlatform.Current.SetPersistent(key, value);

        public bool HasKey(string key)
            => MvxPlatform.Current.HasPersistent(key);

        public void DeleteKey(string key)
            => MvxPlatform.Current.DeletePersistent(key);
    }
}