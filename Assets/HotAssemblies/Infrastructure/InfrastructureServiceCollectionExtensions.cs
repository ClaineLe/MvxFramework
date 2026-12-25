using BuildInPlugins.DataTables;
using cfg;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Plugin.Localization;
using MvxFramework.Runtime;
using MvxFramework.Runtime.EngineAssets.YooAssets;
using MvxFramework.Runtime.Localization;

namespace MvxGame.HotAssemblies.Infrastructure
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.TryAddSingleton<MvxTableProvider<cfg.Tables>>(sp =>
                new MvxTableProvider<cfg.Tables>(
                    sp.GetRequiredService<IYooAssetLoader>(),
                    sp.GetRequiredService<IMvxLanguageService>(),
                    sp.GetRequiredService<IMvxUnityTextProvider>(),
                    sp.GetRequiredService<IMvxUnitySettings>(),
                    loader => new Tables(loader)));

            services.TryAddSingleton<IMvxTableProvider>(sp =>
                sp.GetRequiredService<MvxTableProvider<cfg.Tables>>());
            return services;
        }
    }
}
