using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.DependencyInjection;
using MvxCross.Views;

namespace MvxCross.Contracts
{
    public interface IMvxUnityAppEntry
    {
        IReadOnlyList<MvxEngineLayerDefinition> Layers { get; }
        
        IReadOnlyList<string> ViewAssemblyNames { get; }
        

        void ConfigureMvxCore(MvxOptions options);
        void ConfigureServices(IServiceCollection services);
    }
}