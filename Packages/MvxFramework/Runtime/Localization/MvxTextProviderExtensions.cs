#nullable enable
using MvvmCross.Localization;

namespace MvxFramework.Runtime.Localization
{
    public static class MvxTextProviderExtensions
    {
        public static string Translate(this IMvxTextProvider provider, string key, params object[]? args)
        {
            if (provider == null) return key;
            if (string.IsNullOrEmpty(key)) return string.Empty;

            return args is { Length: > 0 }
                ? provider.GetText(null, null, key, args) ?? key
                : provider.GetText(null, null, key) ?? key;
        }
    }
}