#nullable enable

namespace MvvmCross.Plugin.Settings
{
    public static class MvxSettingsStoreExtensions
    {
        /// <summary>读取持久化语言；不存在或非法返回 null。</summary>
        public static MvxLanguage? GetLanguage(this IMvxSettingsStore store)
            => MvxLanguageHelper.TryParse(store.GetString(MvxSettingsKeys.Language), out var lang) ? lang : null;

        /// <summary>持久化语言（存枚举名，等价于 en_US / zh_CN / zh_TW）。</summary>
        public static void SetLanguage(this IMvxSettingsStore store, MvxLanguage language)
            => store.SetString(MvxSettingsKeys.Language, language.ToString());
    }
}