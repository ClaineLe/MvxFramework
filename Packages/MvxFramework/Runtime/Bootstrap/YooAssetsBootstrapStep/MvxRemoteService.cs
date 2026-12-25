#nullable enable
using System.Collections.Generic;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
    public sealed class MvxRemoteService : IRemoteService
    {
        private readonly string _defaultHostServer;
        private readonly string _fallbackHostServer;
        private readonly string _packageName;

        public MvxRemoteService(
            string defaultHostServer,
            string? fallbackHostServer = null,
            string? packageName = null)
        {
            _defaultHostServer = defaultHostServer.TrimEnd('/') ?? string.Empty;
            _fallbackHostServer = string.IsNullOrEmpty(fallbackHostServer)
                ? _defaultHostServer
                : fallbackHostServer.TrimEnd('/');
            _packageName = string.IsNullOrWhiteSpace(packageName) ? string.Empty : packageName.Trim();
        }

        public IReadOnlyList<string> GetRemoteUrls(string fileName)
        {
            string relative = _packageName.Length == 0
                ? fileName
                : $"{_packageName}/{fileName}";

            return new[]
            {
                $"{_defaultHostServer}/{relative}",
                $"{_fallbackHostServer}/{relative}",
            };
        }
    }
}