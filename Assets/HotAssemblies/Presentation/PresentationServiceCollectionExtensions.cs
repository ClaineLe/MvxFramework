using Microsoft.Extensions.DependencyInjection;
using MvvmCross.DependencyInjection;
using MvxFramework.Runtime.EngineAssets;
using MvxGame.HotAssemblies.Application;
using MvxGame.HotAssemblies.Presentation.ViewModels;

namespace MvxGame.HotAssemblies.Presentation
{
    public static class PresentationServiceCollectionExtensions
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection services)
        {
            services.AddMvxViewModels(typeof(LoginViewModel).Assembly);
            services.UseFontOptions(new MvxFontOptions(GameConstants.FontFallbackKey));
            return services;
        }
    }
}