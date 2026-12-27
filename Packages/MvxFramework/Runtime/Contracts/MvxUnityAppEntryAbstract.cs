using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.DependencyInjection;
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Json;
using MvvmCross.Plugin.Localization;
using MvvmCross.Plugin.Messenger;
using MvvmCross.Plugin.ResourceLoader.Platforms.UnityEngine;
using MvvmCross.Plugin.Settings;
using MvvmCross.Plugin.Visibility.Platforms.UnityEngine;
using MvvmCross.ViewModels;
using MvxCross.Views;
using MvxFramework.Runtime.Bootstrap;
using MvxFramework.Runtime.Localization;
using MvxFramework.Runtime.Platform;

namespace MvxCross.Contracts
{
    public abstract class MvxUnityAppEntryAbstract<TFirstViewModel> : IMvxUnityAppEntry
        where TFirstViewModel : MvxViewModel
    {
        /// <summary>子类覆写以配置本地化选项（默认不改动）。</summary>
        protected virtual void ConfigureLocalization(IServiceProvider sp, MvxLocalizationOptions options)
        {
            var settings = sp.GetRequiredService<IMvxSettingsStore>();
            var clientConfig = sp.GetRequiredService<MvxClientConfig>();

            options.AvailableLanguages.Clear();
            var available = MvxLanguageResolver.ParseAvailable(clientConfig);
            foreach (var language in available)
                options.AvailableLanguages.Add(language);

            var initial = MvxLanguageResolver.ResolveInitial(
                clientConfig,
                available,
                settings.GetLanguage(),
                MvxDeviceLanguage.Detect());

            options.InitialLanguage = initial;
            options.FallbackLanguage = MvxLanguageResolver.ResolveFallback(clientConfig, available, initial);
        }

        public virtual IReadOnlyList<MvxEngineLayerDefinition> Layers
            => Array.Empty<MvxEngineLayerDefinition>();

        public virtual IReadOnlyList<string> ViewAssemblyNames
            => Array.Empty<string>();

        public virtual void ConfigureMvxCore(MvxOptions options)
        {
            options.StartWith<TFirstViewModel>();
        }
        public virtual void ConfigureServices(IServiceCollection services)
        {
            services.AddMvxInteractions();
            services.AddMvxMessenger();
            services.AddMvxResourceLoader();
            services.AddMvxJson();
            services.AddMvxLocalization(ConfigureLocalization);
            services.AddMvxVisibility();
        }
    }
}