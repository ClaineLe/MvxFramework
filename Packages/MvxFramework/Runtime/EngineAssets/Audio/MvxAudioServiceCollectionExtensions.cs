#nullable enable
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MvxFramework.Runtime.EngineAssets
{
    public static class MvxAudioServiceCollectionExtensions
    {
        /// <summary>注册音频服务（依赖 IYooAssetLoader 与 IMvxSettingsStore）。</summary>
        public static IServiceCollection AddMvxAudio(this IServiceCollection services)
        {
            services.TryAddSingleton<IMvxAudioService, MvxAudioService>();
            return services;
        }
    }
}