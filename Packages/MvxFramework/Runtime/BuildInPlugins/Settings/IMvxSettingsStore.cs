#nullable enable

namespace MvvmCross.Plugin.Settings
{
    /// <summary>用户本地设置的持久化抽象（与渠道/客户端配置这类"构建期配置"区分开）。</summary>
    public interface IMvxSettingsStore
    {
        string? GetString(string key, string? defaultValue = null);
        void SetString(string key, string value);
        bool HasKey(string key);
        void DeleteKey(string key);
    }
}