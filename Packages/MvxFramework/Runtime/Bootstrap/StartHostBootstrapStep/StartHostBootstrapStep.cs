using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Localization;
using MvvmCross.Plugin.Settings;
using MvxCross.Contracts;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.Hosting;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using MvxFramework.Runtime.Platform;
using UnityEngine;
using YooAsset;
using Object = UnityEngine.Object;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    public class StartHostBootstrapStep : IMvxBootstrapStep
    {
        public string Name => MvxL10n.StepStartHost;

        private readonly Transform _uiRoot;
        private readonly IMvxUnityAppEntry _appEntry;
        
        public StartHostBootstrapStep(string appEntryTypeFullName, Transform? uiRoot)
        {
            if (string.IsNullOrWhiteSpace(appEntryTypeFullName))
                throw new ArgumentException(nameof(appEntryTypeFullName));
            
            if (uiRoot == null)
                throw new InvalidOperationException("请在 MvxRuntimeHost 的 Inspector 上指定 UIRoot（通常是 Canvas 下的一个节点）。");

            _uiRoot = uiRoot;
            Object.DontDestroyOnLoad(_uiRoot);
            _appEntry = CreateAppEntryInstance(appEntryTypeFullName);
        }

        private IMvxUnityAppEntry CreateAppEntryInstance(string appEntryTypeFullName)
        {
            Type? appEntryType = null;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                appEntryType = assembly.GetType(appEntryTypeFullName);
                if (appEntryType != null) 
                    break;
            }
            
            if (appEntryType == null)
                throw new ArgumentException($"AppEntryTypeFullName '{appEntryTypeFullName}' not found.");

            if (Activator.CreateInstance(appEntryType) is not IMvxUnityAppEntry appEntry)
                throw new ArgumentException($"AppEntryTypeFullName '{appEntryTypeFullName}' is not a IMvxUnityAppEntry.");
            
            return appEntry;
        }
        
        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            blackboard.TryGet<IMvxBootstrapView>(out var bootstrapView);
            blackboard.TryGet<IMvxTextProvider>(out var textProvider);
            blackboard.TryGet<IMvxUnitySettings>(out var unitySettings);
            if(textProvider == null)
                throw new ArgumentException($"localization is null.");
            bootstrapView?.SetProgress(0.3f, textProvider.Translate(MvxL10n.ProgressCreatingHost));

            if(unitySettings == null)
                throw new ArgumentException($"unitySettings is null.");
                
            bootstrapView?.SetContent(textProvider.Translate(MvxL10n.ProgressHostInit));
            
            var builder = MvxUnityHostBuilder.CreateBuilder(_appEntry);
            
            builder.UseSetting(unitySettings);
            
            bootstrapView?.SetProgress(0.2f, textProvider.Translate(MvxL10n.ProgressLoadingConfig));
            
            builder.RegisterViews(_appEntry);
            bootstrapView?.SetProgress(0.3f, textProvider.Translate(MvxL10n.ProgressLoadingViews));
            
            builder.UseEngine(new MvxUnityBinding(_uiRoot, _appEntry.Layers));
            bootstrapView?.SetProgress(0.4f, textProvider.Translate(MvxL10n.ProgressLoadingCoreServices));
            
            //配置服务
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(_appEntry);          // 注册 AppEntry 本身
                services.AddMvxSettings<PlatformSettingsStore>();
                services.AddSingleton(blackboard.Get<IMvxCoroutineRunner>());
                services.AddSingleton(blackboard.Get<IMvxUpdateSource>());
                services.AddSingleton(blackboard.Get<ResourcePackage>());
                services.AddSingleton(blackboard.Get<MvxClientConfig>());

                if (textProvider is IMvxUnityTextProvider unityTextProvider)
                {
                    services.AddSingleton(textProvider);
                    services.AddSingleton(unityTextProvider);
                }
                
                if (blackboard.TryGet<MvxBackendConfig?>(out var backendConfig) && backendConfig != null)
                    services.AddSingleton(backendConfig);
                
                _appEntry.ConfigureServices(services);
            });
            bootstrapView?.SetProgress(0.8f, textProvider.Translate(MvxL10n.ProgressLoadingBusinessServices));
            
            ct.ThrowIfCancellationRequested();

            var hostHandle = await builder.BuildHostAsync();

            if (!blackboard.TryGet<BootstrapSession>(out var session) || session == null)
            {
                await hostHandle.DisposeAsync();
                throw new InvalidOperationException("引导会话 BootstrapSession 未注入，无法接管 Host 生命周期。");
            }

            session.AttachHost(hostHandle);
        }
    }
}