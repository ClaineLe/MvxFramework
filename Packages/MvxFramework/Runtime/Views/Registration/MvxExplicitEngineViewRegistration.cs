#nullable enable
using System;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    internal sealed class MvxExplicitEngineViewRegistration : IMvxEngineViewRegistration
    {
        private readonly Type _viewModelType;
        private readonly Type _viewType;

        public MvxExplicitEngineViewRegistration(Type viewModelType, Type viewType)
        {
            _viewModelType = viewModelType;
            _viewType = viewType;
        }
        
        public void Apply(IMvxViewsContainer container, IMvxViewModelTypeFinder? _)
            => container.Add(_viewModelType, _viewType);
    }
}