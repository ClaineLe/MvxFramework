#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MvvmCross.Binding;
using MvvmCross.Binding.BindingContext;
using MvvmCross.Binding.Bindings.Target.Construction;

namespace MvxFramework.Runtime.Binding
{
    /// <summary>注册 Unity 版 MvvmCross 绑定引擎。必须在 ConfigureServices 里显式调用。</summary>
    public static class MvxUnityBindingServiceCollectionExtensions
    {
        [RequiresUnreferencedCode("Registering Unity binding services uses reflection which may not be preserved during trimming.")]
        public static IServiceCollection AddMvxBindings(
            this IServiceCollection services,
            Action<MvxUnityBindingConfiguration>? configure = null)
        {
            var config = new MvxUnityBindingConfiguration();
            configure?.Invoke(config);

            var builder = new MvxUnityBindingBuilder(config._fillBindingNames);
            builder.DoRegistration(services);
            services.Replace(ServiceDescriptor.Transient<IMvxBindingContext, MvxBindingContext>());

            // 贴合 MvvmCross 11.0：内置工厂 + 用户自定义工厂，统一走 IConfigureMvxTargetBindings
            services.AddSingleton<IConfigureMvxTargetBindings, MvxUnityTargetBindingsConfigurator>();
            foreach (var configureTarget in config._targetBindingConfigurators)
                services.AddSingleton<IConfigureMvxTargetBindings>(
                    new DelegateTargetBindingsConfigurator(configureTarget));
            
            return services;
        }
    }

    /// <summary>对标 MvxAndroidBindingConfiguration，扩展点改用 IConfigureMvxTargetBindings 注册。</summary>
    public sealed class MvxUnityBindingConfiguration
    {
        internal readonly List<Action<IMvxTargetBindingFactoryRegistry>> _targetBindingConfigurators = new();
        internal Action<IMvxBindingNameRegistry> _fillBindingNames = _ => { };

        public MvxUnityBindingConfiguration FillTargetFactories(
            Action<IMvxTargetBindingFactoryRegistry> configure)
        {
            if (configure == null)
                throw new ArgumentNullException(nameof(configure));

            _targetBindingConfigurators.Add(configure);
            return this;
        }

        public MvxUnityBindingConfiguration FillBindingNames(
            Action<IMvxBindingNameRegistry> configure)
        {
            if (configure == null)
                throw new ArgumentNullException(nameof(configure));

            var previous = _fillBindingNames;
            _fillBindingNames = r => { previous(r); configure(r); };
            return this;
        }
    }

    internal sealed class DelegateTargetBindingsConfigurator : IConfigureMvxTargetBindings
    {
        private readonly Action<IMvxTargetBindingFactoryRegistry> _configure;

        public DelegateTargetBindingsConfigurator(Action<IMvxTargetBindingFactoryRegistry> configure)
            => _configure = configure;

        public void Register(IMvxTargetBindingFactoryRegistry registry) => _configure(registry);
    }
}
