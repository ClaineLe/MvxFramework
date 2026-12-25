using Microsoft.Extensions.DependencyInjection;

namespace MvxGame.HotAssemblies.Domain
{
    public static class DomainServiceCollectionExtensions
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            return services;
        }
    }
}