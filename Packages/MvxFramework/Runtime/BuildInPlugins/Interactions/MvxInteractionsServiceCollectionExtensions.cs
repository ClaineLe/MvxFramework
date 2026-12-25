#nullable enable
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MvvmCross.Plugin.Interactions
{
    public static class MvxInteractionsServiceCollectionExtensions
    {
        public static IServiceCollection AddMvxInteractions(this IServiceCollection services)
        {
            services.TryAddSingleton<IMvxInteractionFacade, MvxInteractionFacade>();
            return services;
        }
    }
}