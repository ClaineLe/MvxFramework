using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Base;
using MvvmCross.Core;
using MvvmCross.DependencyInjection;
using MvvmCross.Hosting;
using MvvmCross.Presenters;
using MvvmCross.Views;
using MvxCross.Contracts;
using MvxCross.Presenters;
using MvxCross.Views;

namespace MvxFramework.Runtime.Hosting
{
#nullable enable

    public class MvxUnityHostBuilder : MvxHostBuilder
    {
        private bool _enableBindingValidation = true;
        public static MvxUnityHostBuilder CreateBuilder(IMvxUnityAppEntry appEntry) => new MvxUnityHostBuilder(appEntry);

        private MvxUnityHostBuilder(IMvxUnityAppEntry appEntry)
        {
            Services.AddMvxCore(appEntry.ConfigureMvxCore);
            
            // ViewPresenter — 引擎层必须实现 ：IMvxViewPresenter
            Services.TryAddSingleton<IMvxViewPresenter>(sp => sp.GetRequiredService<IMvxEngineViewPresenter>());

            // MvxEngineViewDispatcher → MvxMainThreadAsyncDispatcher → MvxMainThreadDispatcher
            Services.TryAddSingleton<MvxEngineViewDispatcher>();
            Services.TryAddSingleton<IMvxViewDispatcher>(sp => sp.GetRequiredService<MvxEngineViewDispatcher>());
            Services.TryAddSingleton<IMvxMainThreadAsyncDispatcher>(sp => sp.GetRequiredService<MvxEngineViewDispatcher>());
            Services.TryAddSingleton<IMvxMainThreadDispatcher>(sp => sp.GetRequiredService<MvxEngineViewDispatcher>());
        }
        
        /// <summary>
        /// 构建并启动 host，返回持有 host 与容器所有权的句柄。
        /// 调用方负责在引导会话结束时释放句柄（释放即 Reset MvxHost.Current + Dispose provider）。
        /// </summary>
        public async Task<MvxUnityHostHandle> BuildHostAsync()
        {
            if (_enableBindingValidation)
                MvxUnityBindingValidator.Validate(Services);

            var built = Services.BuildServiceProvider();
            var host = CreateHost(built);
            try
            {
                await host.Start();
                return new MvxUnityHostHandle(host, built);
            }
            catch
            {
                if (host is IDisposable disposableHost)
                    disposableHost.Dispose();   // 会 Reset MvxHost.Current + Dispose provider
                else
                    await built.DisposeAsync();
                throw;
            }
        }

        /// <summary>兼容旧调用：构建并启动 host。new 调用请使用 <see cref="BuildHostAsync"/> 以接管释放。</summary>
        public async Task BuildServiceProvider()
        {
            _ = await BuildHostAsync();
        }

        /// <summary>
        /// 接入 App 的静态结构声明（UI 层 / View 程序集 / AppStart）。
        /// 只做注册，不做执行 —— 真正装配发生在 MvxEngineHost.Start() 的装配阶段。
        /// </summary>
        public MvxUnityHostBuilder RegisterViews(IMvxUnityAppEntry appEntry)
        {
            if (appEntry == null)
                throw new ArgumentNullException(nameof(appEntry));

            var internalAssembly = typeof(MvxUnityHostBuilder).Assembly;

            // 1) 框架自带的公共视图（如 MvxModalMaskView）自动参与装配
            Services.AddSingleton<IMvxEngineViewRegistration>(
                new MvxAssemblyScanEngineViewRegistration(internalAssembly));

            var internalAssemblyName = internalAssembly.GetName().Name ?? string.Empty;

            // 2) 业务程序集放后面：同 ViewModel 时业务视图可以覆盖框架默认视图
            foreach (var assemblyName in appEntry.ViewAssemblyNames)
            {
                if (string.IsNullOrWhiteSpace(assemblyName))
                    continue;

                if (string.Equals(assemblyName, internalAssemblyName, StringComparison.Ordinal))
                    continue;

                Services.AddSingleton<IMvxEngineViewRegistration>(
                    new MvxNamedAssemblyScanViewRegistration(assemblyName));
            }

            return this;
        }

        
        public new MvxUnityHostBuilder UsePresenter<T>()
            where T : class, IMvxEngineViewPresenter
        {
            Services.RemoveAll<IMvxEngineViewPresenter>();
            Services.RemoveAll<IMvxViewPresenter>();
            Services.AddSingleton<IMvxEngineViewPresenter, T>();
            Services.AddSingleton<IMvxViewPresenter>(sp => sp.GetRequiredService<IMvxEngineViewPresenter>());
            return this;
        }

        public new MvxUnityHostBuilder UsePresenter<T>(Func<IServiceProvider, T> factory)
            where T : class, IMvxEngineViewPresenter
        {
            if(factory == null)
                throw new ArgumentNullException(nameof(factory));
            
            Services.RemoveAll<IMvxEngineViewPresenter>();
            Services.RemoveAll<IMvxViewPresenter>();
            Services.AddSingleton<IMvxEngineViewPresenter>(factory);
            Services.AddSingleton<IMvxViewPresenter>(sp => sp.GetRequiredService<IMvxEngineViewPresenter>());
            return this;
        }

        public MvxUnityHostBuilder UseViewsContainer<
            [System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicConstructors)]
            T>()
            where T : class, IMvxEngineViewCreator
        {
            Services.RemoveAll<IMvxViewsContainer>();
            Services.RemoveAll<IMvxEngineViewCreator>();
            //Services.RemoveAll<IMvxCurrentRequest>();
            Services.AddSingleton<T>();
            Services.AddSingleton<IMvxViewsContainer>(sp => sp.GetRequiredService<T>());
            Services.AddSingleton<IMvxEngineViewCreator>(sp => sp.GetRequiredService<T>());
            //Services.AddSingleton<IMvxCurrentRequest>(sp => sp.GetRequiredService<T>());
            return this;
        }

        public MvxUnityHostBuilder UseViewsContainer<T>(Func<IServiceProvider, T> factory)
            where T : class, IMvxEngineViewCreator
        {
            if(factory == null)
                throw new ArgumentNullException(nameof(factory));
            
            Services.RemoveAll<IMvxViewsContainer>();
            Services.RemoveAll<IMvxEngineViewCreator>();
            Services.AddSingleton(factory);
            Services.AddSingleton<IMvxViewsContainer>(sp => sp.GetRequiredService<T>());
            Services.AddSingleton<IMvxEngineViewCreator>(sp => sp.GetRequiredService<T>());
            return this;
        }
        
        /// <summary>
        /// 替换 MvvmCross 默认的 <see cref="IMvxSettings"/>（<c>MvxSettings</c>）注册。
        /// <para>
        /// 与 MvvmCross 的 <c>UseXxx</c> 一致：在本调用之前执行 <c>AddMvxCore()</c> 时默认注册会被跳过，
        /// 之后执行则替换默认实现；内部使用 <c>RemoveAll</c> + <c>AddSingleton</c>，与调用顺序无关。
        /// </para>
        /// </summary>
        public MvxUnityHostBuilder UseSetting<
            [System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(
                System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicConstructors)] T>()
            where T : class, IMvxUnitySettings
        {
            Services.RemoveAll<IMvxSettings>();
            Services.RemoveAll<IMvxUnitySettings>();
            Services.AddSingleton<T>();
            Services.AddSingleton<IMvxSettings>(sp => sp.GetRequiredService<T>());
            Services.AddSingleton<IMvxUnitySettings>(sp => sp.GetRequiredService<T>());
            return this;
        }

        /// <summary>
        /// 用工厂构造实例替换 <see cref="IMvxSettings"/> / <see cref="IMvxUnitySettings"/>
        /// （适合需要初始值 / 依赖注入设置的场景）。
        /// </summary>
        public MvxUnityHostBuilder UseSetting<T>(Func<IServiceProvider, T> factory)
            where T : class, IMvxUnitySettings
        {
            if (factory is null) throw new ArgumentNullException(nameof(factory));
            Services.RemoveAll<IMvxSettings>();
            Services.RemoveAll<IMvxUnitySettings>();
            Services.RemoveAll<T>();
            Services.AddSingleton(factory);
            Services.AddSingleton<IMvxSettings>(sp => sp.GetRequiredService<T>());
            Services.AddSingleton<IMvxUnitySettings>(sp => sp.GetRequiredService<T>());
            return this;
        }
        
        public MvxUnityHostBuilder UseSetting(IMvxUnitySettings settings)
        {
            if (settings is null) 
                throw new ArgumentNullException(nameof(settings));

            _enableBindingValidation = settings.EnableBindingValidation;

            Services.RemoveAll<IMvxSettings>();
            Services.RemoveAll<IMvxUnitySettings>();
            Services.AddSingleton(settings);
            Services.AddSingleton<IMvxSettings>(sp => sp.GetRequiredService<IMvxUnitySettings>());
            return this;
        }

        protected override MvxHost CreateHost(IServiceProvider serviceProvider)
            => new MvxUnityHost(serviceProvider);
        
    }
}