using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Base;

namespace MvvmCross.Plugin.ResourceLoader.Platforms.UnityEngine
{
    public static class MvxResourceLoaderUnityServiceCollectionExtensions
    {
        public static IServiceCollection AddMvxResourceLoader(this IServiceCollection services)
        {
            services.TryAddTransient<IMvxResourceLoader, MvxUnityResourceLoader>();
            return services;
        }
    }
}