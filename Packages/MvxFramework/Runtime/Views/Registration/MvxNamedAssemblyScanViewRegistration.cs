#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using MvvmCross.Base;
using MvvmCross.Exceptions;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    internal sealed class MvxNamedAssemblyScanViewRegistration : IMvxEngineViewRegistration
    {
        private readonly string _assemblyName;

        public MvxNamedAssemblyScanViewRegistration(string assemblyName) => _assemblyName = assemblyName;

        [RequiresUnreferencedCode("Assembly scanning uses reflection")]
        public void Apply(IMvxViewsContainer container, IMvxViewModelTypeFinder? typeFinder)
        {
            if (typeFinder == null)
                throw new MvxException($"装配视图映射需要 IMvxViewModelTypeFinder，但容器里没有。请确认已调用 AddMvxCore()。");

            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => string.Equals(a.GetName().Name, _assemblyName, StringComparison.Ordinal));

            if (assembly == null)
                throw new MvxException($"装配失败：找不到已加载的程序集 '{_assemblyName}'。请确认 AppEntry.ViewAssemblyNames 里名字拼写正确，且该程序集已加载（热更程序集要在装配前 Load）。");

            foreach (var candidateViewType in assembly.ExceptionSafeGetTypes())
            {
                var viewModelType = typeFinder.FindTypeOrNull(candidateViewType);
                if (viewModelType != null)
                    container.Add(viewModelType, candidateViewType);
            }
        }
    }

}