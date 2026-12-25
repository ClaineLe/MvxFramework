using System;
using System.Collections.Generic;
using System.Linq;
using MvxFramework.Runtime.Bootstrap;

namespace MvxFramework.Runtime.Localization
{
    public static class MvxLanguageResolver
    {
        public static List<MvxLanguage> ParseAvailable(MvxClientConfig config)
        {
            var result = new List<MvxLanguage>();
            var rawList = config.availableLanguages ?? Array.Empty<string>();

            foreach (var raw in rawList)
            {
                if (!MvxLanguageHelper.TryParse(raw, out var language))
                    throw new InvalidOperationException(
                        $"ClientConfig.availableLanguages 含非法语言：'{raw}'");

                if (!result.Contains(language))
                    result.Add(language);
            }

            if (result.Count == 0)
                throw new InvalidOperationException("ClientConfig.availableLanguages 不能为空。");

            return result;
        }

        public static MvxLanguage ResolveInitial(
            MvxClientConfig config,
            IReadOnlyList<MvxLanguage> available,
            MvxLanguage? persisted,
            MvxLanguage? device)
        {
            if (persisted is { } p && available.Contains(p)) return p;
            if (device is { } d && available.Contains(d)) return d;

            if (MvxLanguageHelper.TryParse(config.initialLanguage, out var initial) &&
                available.Contains(initial))
                return initial;

            if (MvxLanguageHelper.TryParse(config.fallbackLanguage, out var fallback) &&
                available.Contains(fallback))
                return fallback;

            return available[0];
        }

        public static MvxLanguage ResolveFallback(
            MvxClientConfig config,
            IReadOnlyList<MvxLanguage> available,
            MvxLanguage defaultLanguage)
        {
            if (MvxLanguageHelper.TryParse(config.fallbackLanguage, out var fallback) &&
                available.Contains(fallback))
                return fallback;

            return defaultLanguage;
        }
    }
}
