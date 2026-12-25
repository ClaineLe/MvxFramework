using System;
using MvxFramework.Runtime.Localization;

namespace MvxFramework.Runtime.Bootstrap
{
    public static class MvxClientConfigValidator
    {
        public static void Validate(MvxClientConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            var available = MvxLanguageResolver.ParseAvailable(config);

            if (!MvxLanguageHelper.TryParse(config.initialLanguage, out var initial) ||
                !available.Contains(initial))
            {
                throw new InvalidOperationException(
                    $"ClientConfig.initialLanguage 非法或不在 availableLanguages 内：'{config.initialLanguage}'");
            }

            if (!string.IsNullOrWhiteSpace(config.fallbackLanguage) &&
                (!MvxLanguageHelper.TryParse(config.fallbackLanguage, out var fallback) ||
                 !available.Contains(fallback)))
            {
                throw new InvalidOperationException(
                    $"ClientConfig.fallbackLanguage 非法或不在 availableLanguages 内：'{config.fallbackLanguage}'");
            }

            bool hasBackendHost = !string.IsNullOrWhiteSpace(config.backendHostService);
            bool hasBackendPath = !string.IsNullOrWhiteSpace(config.backendPathTemplate);
            if (hasBackendHost != hasBackendPath)
            {
                throw new InvalidOperationException(
                    "ClientConfig.backendHostService 和 backendPathTemplate 必须同时配置或同时留空。");
            }
        }
    }
}