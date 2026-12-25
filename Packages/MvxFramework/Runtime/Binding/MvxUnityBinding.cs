#nullable enable
using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MvvmCross.ViewModels;
using MvxCross.Views;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Hosting;
using MvxFramework.Runtime.Logging;
using MvxFramework.Runtime.Presenters;
using MvxFramework.Runtime.Views;
using UnityEngine;

namespace MvxFramework.Runtime.Binding
{
    public sealed class MvxUnityBinding : IMvxUnityBinding
    {
        private readonly Transform _uiRoot;
        private readonly IReadOnlyList<MvxEngineLayerDefinition> _layers;

        public MvxUnityBinding(Transform uiRoot, IReadOnlyList<MvxEngineLayerDefinition> layers)
        {
            _uiRoot = uiRoot ?? throw new ArgumentNullException(nameof(uiRoot));
            _layers = layers ?? throw new ArgumentNullException(nameof(layers));
        }

        public void Configure(MvxUnityHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.AddMvxBindings();
                services.AddLogging(b =>
                {
                    b.AddProvider(new MvxUnityLoggerProvider());
                    b.SetMinimumLevel(LogLevel.Trace);
                });

                services.UseYooAssetLoader();
                services.AddYooAssetSceneService();
                services.AddMvxAudio();
                services.AddMvxFonts();

                services.TryAddSingleton<IMvxAtlasProvider, MvxAtlasProvider>();
                services.TryAddSingleton<IMvxSpriteLoader, MvxAtlasSpriteLoader>();
                services.TryAddSingleton<MvxSpriteAtlasRequestHandler>();
                services.TryAddSingleton<IMvxEngineLayerHost>(_ => new MvxUnityLayerHost(_uiRoot, _layers));
                services.TryAddSingleton<MvxUnityViewPresenter>();
            });

            builder.UsePresenter<MvxUnityWindowViewPresenter>();

            // 只负责构造；视图映射（程序集扫描）由 MvxEngineHost.Assemble() 显式执行，
            // 不再作为 DI 工厂的副作用。
            builder.UseViewsContainer<MvxUnityEngineViewCreator>(sp =>
                new MvxUnityEngineViewCreator(
                    sp.GetRequiredService<IMvxUnityResourceLoader>(),
                    sp.GetRequiredService<IMvxViewModelLoader>()));
        }
    }
}
