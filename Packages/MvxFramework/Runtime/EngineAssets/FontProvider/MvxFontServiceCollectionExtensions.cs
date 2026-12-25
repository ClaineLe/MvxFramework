#nullable enable
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MvxFramework.Runtime.EngineAssets
{
    public static class MvxFontServiceCollectionExtensions
    {
        /// <summary>
        /// 字体服务的默认注册（空配置，保证 DI 可解析）。
        /// 业务层需要字体 key 时用 <see cref="UseFontOptions"/> 显式覆盖。
        /// </summary>
        public static IServiceCollection AddMvxFonts(this IServiceCollection services)
        {
            services.TryAddSingleton<MvxFontOptions>();
            services.TryAddSingleton<IMvxFontProvider, MvxFontProvider>();
            return services;
        }

        /// <summary>
        /// 显式覆盖字体配置（RemoveAll + AddSingleton，语义同 MvvmCross 的 UseXxx，顺序无关）。
        /// </summary>
        public static IServiceCollection UseFontOptions(this IServiceCollection services, MvxFontOptions options)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            services.RemoveAll<MvxFontOptions>();
            services.AddSingleton(options);
            return services;
        }
    }
}