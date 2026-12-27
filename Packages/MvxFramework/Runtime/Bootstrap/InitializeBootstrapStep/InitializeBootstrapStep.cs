using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BuildInPlugins.DataTables;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Hosting;
using MvvmCross.Logging;
using MvxCross.Contracts;
using MvxFramework.Runtime.EngineAssets;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;

namespace MvxFramework.Runtime.Bootstrap
{
#nullable enable
    public class InitializeBootstrapStep : IMvxBootstrapStep
    {
        public string Name => MvxL10n.StepInitialize;

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            blackboard.TryGet<IMvxBootstrapView>(out var bootstrapView);

            var services = MvxHost.Current?.Services;
            var logger = MvxLogHost.GetLog<InitializeBootstrapStep>();
            
            services?.GetRequiredService<IMvxUnityAppEntry>();
            var atlasRequestHandler = services?.GetRequiredService<MvxSpriteAtlasRequestHandler>();
            var tableProvider = services?.GetRequiredService<IMvxTableProvider>();
            var fontProvider = services?.GetRequiredService<IMvxFontProvider>();
                
            if(tableProvider == null)
                throw new InvalidOperationException("tableProvider is null");
            
            if(fontProvider == null)
                throw new InvalidOperationException("fontProvider is null");
            
            if(bootstrapView != null)
                tableProvider.ReportProgress = bootstrapView.SetProgress;
            
            logger?.LogInformation("NavigateToFirstViewModel invoked.");
            atlasRequestHandler?.Subscribe();

            await tableProvider.LoadTables();
            tableProvider.ReportProgress = null;
            
            await fontProvider.WarmupAsync(ct);
        }
    }
}