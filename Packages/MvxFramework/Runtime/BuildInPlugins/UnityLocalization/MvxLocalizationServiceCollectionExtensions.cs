#nullable enable
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Plugin.Messenger;
using MvvmCross.Plugin.Settings;

namespace MvvmCross.Plugin.Localization
{
    public static class MvxLocalizationServiceCollectionExtensions
    {
        public static IServiceCollection AddMvxLocalization(this IServiceCollection services, Action<IServiceProvider, MvxLocalizationOptions>? configure)
        {
            services.TryAddSingleton<MvxLocalizationOptions>(sp =>
            {
                var options = new MvxLocalizationOptions();
                configure?.Invoke(sp, options);
                return options;
            });

            services.TryAddSingleton<IMvxLanguageService>(sp => new MvxLanguageService(
                sp.GetRequiredService<MvxLocalizationOptions>(),
                sp.GetRequiredService<IMvxMessenger>(),
                sp.GetRequiredService<IMvxSettingsStore>()));

            return services;
        }

    }
}
