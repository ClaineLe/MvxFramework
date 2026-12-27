using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Exceptions;
using MvvmCross.Hosting;
using MvvmCross.ViewModels;

namespace MvxFramework.Runtime.ViewModels
{
#nullable enable
    public static class MvxViewModelHelper
    {
        private static readonly Lazy<IMvxViewModelLoader?> LazyViewModelLoader = new (() => MvxHost.Current?.Services.GetRequiredService<IMvxViewModelLoader>());
        private static readonly Lazy<IMvxViewModelByNameLookup?> LazyViewModelByNameLookup = new (() => MvxHost.Current?.Services.GetRequiredService<IMvxViewModelByNameLookup>());
        
        public static Type? GetViewModelType(string viewModelName)
        {
            var viewModelByNameLookup = LazyViewModelByNameLookup.Value;
            Type? viewModelType = null;
            return viewModelByNameLookup?.TryLookupByName(viewModelName, out viewModelType) == false ? null : viewModelType;
        }
        
        public static async Task<TViewModel> CreateViewModel<TViewModel>()
            where TViewModel : MvxViewModel
        {
            var viewModelLoader = LazyViewModelLoader.Value;

            var request = MvxViewModelRequest<TViewModel>.GetDefaultRequest();
            var viewModel = viewModelLoader?.LoadViewModel(request, null) as TViewModel
                            ?? throw new MvxException($"创建 ViewModel 失败：{typeof(TViewModel).Name}");
            
            if (viewModel.InitializeTask?.Task is { } initializeTask)
                await initializeTask.ConfigureAwait(false);
            
            return viewModel;
        }
        
        public static async Task<TViewModel> CreateViewModel<TViewModel, TParameter>(TParameter parameter)
            where TViewModel : MvxViewModel 
            where TParameter : notnull
        {
            var viewModelLoader = LazyViewModelLoader.Value;

            var request = MvxViewModelRequest<TViewModel>.GetDefaultRequest();
            var viewModel = viewModelLoader?.LoadViewModel(request, parameter, null) as TViewModel
                            ?? throw new MvxException($"创建 ViewModel 失败：{typeof(TViewModel).Name}");
            
            if (viewModel.InitializeTask?.Task is { } initializeTask)
                await initializeTask.ConfigureAwait(false);
            
            return viewModel;
        }

    }
}