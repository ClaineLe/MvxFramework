#nullable enable
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Base;
using MvxCross.Contracts;
using MvxCross.EngineAssets;
using MvxFramework.Runtime.EngineAssets.YooAssets;

namespace MvxFramework.Runtime.EngineAssets
{
    public static class MvxResourceLoaderServiceCollectionExtensions
    {
        /// <summary>
        /// 覆盖资源加载实现为 YooAsset。
        /// <para>语义是「覆盖」而非「默认」：RemoveAll + AddSingleton，可重复调用、与调用顺序无关。</para>
        /// </summary>
        public static IServiceCollection UseYooAssetLoader(this IServiceCollection services)
        {
            services.RemoveAll<YooAssetLoader>();
            services.RemoveAll<IYooAssetLoader>();
            services.RemoveAll<IMvxUnityResourceLoader>();
            services.RemoveAll<IMvxEngineResourceLoader>();
            services.RemoveAll<IMvxResourceLoader>();

            services.AddSingleton<YooAssetLoader>();
            services.AddSingleton<IYooAssetLoader>(sp => sp.GetRequiredService<YooAssetLoader>());
            services.AddSingleton<IMvxUnityResourceLoader>(sp => sp.GetRequiredService<YooAssetLoader>());
            services.AddSingleton<IMvxEngineResourceLoader>(sp => sp.GetRequiredService<YooAssetLoader>());
            services.AddSingleton<IMvxResourceLoader>(sp => sp.GetRequiredService<YooAssetLoader>());
            return services;
        }

        /// <summary>场景服务默认注册（TryAdd，可重复调用）。</summary>
        public static IServiceCollection AddYooAssetSceneService(this IServiceCollection services)
        {
            services.TryAddSingleton<YooAssetSceneService>();
            services.TryAddSingleton<IMvxSceneService>(sp => sp.GetRequiredService<YooAssetSceneService>());
            return services;
        }
    }
}