#nullable enable
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Plugin.Interactions;
using MvxCross.Contracts;
using MvxCross.Views;
using MvxGame.HotAssemblies.Application;
using MvxGame.HotAssemblies.Domain;
using MvxGame.HotAssemblies.Infrastructure;
using MvxGame.HotAssemblies.Presentation.ViewModels;

namespace MvxGame.HotAssemblies.Presentation
{
    public sealed class GameEntry : MvxUnityAppEntryAbstract<LoginViewModel>
    {
        public override IReadOnlyList<string> ViewAssemblyNames => new[]
        {
            "MvxGame.Presentation.Views",
        };
        
        public override IReadOnlyList<MvxEngineLayerDefinition> Layers => new[]
        {
            new MvxEngineLayerDefinition("Screen",   100, GameConstants.ReferenceResolutionWidth, GameConstants.ReferenceResolutionHeight, isDefault:true),
            new MvxEngineLayerDefinition("Popup",    200, GameConstants.ReferenceResolutionWidth, GameConstants.ReferenceResolutionHeight),
            new MvxEngineLayerDefinition("Cutscene", 400, GameConstants.ReferenceResolutionWidth, GameConstants.ReferenceResolutionHeight),
            new MvxEngineLayerDefinition(MvxInteractionLayers.Dialog, 600, GameConstants.ReferenceResolutionWidth, GameConstants.ReferenceResolutionHeight),
            new MvxEngineLayerDefinition(MvxInteractionLayers.Toast,  800, GameConstants.ReferenceResolutionWidth, GameConstants.ReferenceResolutionHeight),
        };

        public override void ConfigureServices(IServiceCollection services)
        {
            base.ConfigureServices(services);

            services.AddDomainServices();
            services.AddApplicationServices();
            services.AddInfrastructureServices();
            services.AddPresentationServices();
        }
    }
}