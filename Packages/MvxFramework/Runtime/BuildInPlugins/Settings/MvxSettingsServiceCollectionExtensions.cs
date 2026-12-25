#nullable enable
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MvvmCross.Plugin.Settings
{
    public static class MvxSettingsServiceCollectionExtensions
    {
        /// <summary>
        /// 平台层接入持久化实现。语义同 MvvmCross 的 UseXxx：RemoveAll + AddSingleton，
        /// 可重复调用、与调用顺序无关，不会留下重复注册。
        /// </summary>
        public static IServiceCollection AddMvxSettings<T>(this IServiceCollection services)
            where T : class, IMvxSettingsStore
        {
            services.RemoveAll<IMvxSettingsStore>();
            services.AddSingleton<IMvxSettingsStore, T>();
            return services;
        }
    }
}