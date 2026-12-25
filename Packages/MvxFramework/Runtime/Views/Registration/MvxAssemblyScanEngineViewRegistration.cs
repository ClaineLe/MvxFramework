#nullable enable
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using MvvmCross.Base;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    internal sealed class MvxAssemblyScanEngineViewRegistration : IMvxEngineViewRegistration
    {
        private readonly Assembly _assembly;

        public MvxAssemblyScanEngineViewRegistration(Assembly assembly)
        {
            _assembly = assembly;
        }
        
        [RequiresUnreferencedCode("Assembly scanning uses reflection")]
        public void Apply(IMvxViewsContainer container, IMvxViewModelTypeFinder? typeFinder)
        {
            if (typeFinder == null) return;

            foreach (var candidateViewType in _assembly.ExceptionSafeGetTypes())
            {
                var viewModelType = typeFinder.FindTypeOrNull(candidateViewType);
                if (viewModelType != null)
                    container.Add(viewModelType, candidateViewType);
            }
        }
    }
}