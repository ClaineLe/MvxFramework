using System;
using MvxFramework.Runtime.Platform;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    [Serializable]
    public class MvxClientConfig
    {
        public const string ResourceName = "ClientConfig";
        public const string DefaultFileName = ResourceName + ".json";

        public string appVersion = "";
        public string environment = "";
        public string channelName = "";
        public string zoneId = "";
        
        public string backendHostService = "";
        public string backendPathTemplate = "";

        public string resourceHostServer = "";
        public string resourcePathTemplate = "";
        
        public string initialLanguage = "";
        public string fallbackLanguage = "";
        public string[] availableLanguages = Array.Empty<string>();
        
        public string loginMode = "";      // "Guest" / "Quick"
        public string loginHostService = "";   // https://jjzw.aslk2018.com
        public string loginPathTemplate = "";  // login/guest 或 login/{channel_name}/quick
        public string gameHostService = "";    // wss://jjzw.aslk2018.com
        public string gamePathTemplate = "game";
        
        private static string EscapeToken(string? value)
            => Uri.EscapeDataString((value ?? string.Empty).Trim());

        public string? BuildUrl(string? hostService, string? template)
        {
            if (string.IsNullOrWhiteSpace(hostService) ||
                string.IsNullOrWhiteSpace(template))
            {
                return null;
            }

            var relative = template.Trim()
                .Replace("{app_version}", EscapeToken(appVersion))
                .Replace("{channel_name}", EscapeToken(channelName))
                .Replace("{environment}", EscapeToken(environment))
                .Replace("{platform}", EscapeToken(MvxPlatform.GetPlatformFolderName()));

            return $"{hostService.TrimEnd('/')}/{relative.TrimStart('/')}";
        }

        public string? BuildBackendUrl(string? timestamp)
        {
            var url = BuildUrl(backendHostService, backendPathTemplate);
            if (string.IsNullOrWhiteSpace(url))
                return null;

            if (string.IsNullOrWhiteSpace(timestamp))
                return url;

            var sep = url.Contains('?') ? '&' : '?';
            return $"{url}{sep}t={Uri.EscapeDataString(timestamp)}";
        }

        public string? BuildResourceUrl()
        {
            if (string.IsNullOrWhiteSpace(resourceHostServer))
                return null;

            if (string.IsNullOrWhiteSpace(resourcePathTemplate))
                return resourceHostServer.TrimEnd('/');

            return BuildUrl(resourceHostServer, resourcePathTemplate);
        }

        public string? BuildLoginUrl()
            => string.IsNullOrWhiteSpace(loginPathTemplate)
                ? null
                : BuildUrl(loginHostService, loginPathTemplate);

        public string? BuildGameUrl()
            => string.IsNullOrWhiteSpace(gamePathTemplate)
                ? null
                : BuildUrl(gameHostService, gamePathTemplate);


    }
}