#nullable enable
using System;

namespace MvxFramework.Runtime.Hosting
{
    public static class MvxUnityHostBuilderExtensions
    {
        public static MvxUnityHostBuilder UseEngine(this MvxUnityHostBuilder builder, IMvxUnityBinding binding)
        {
            if (binding == null) throw new ArgumentNullException(nameof(binding));
            binding.Configure(builder);
            return builder;
        }
    }
}