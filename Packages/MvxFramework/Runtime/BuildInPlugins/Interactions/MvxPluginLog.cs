#nullable enable
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;

namespace MvvmCross.Plugin.Interactions
{
    internal static class MvxPluginLog
    {
        internal static ILogger? Instance { get; } = MvxLogHost.GetLog("MvxPlugin.Interactions");
    }
}