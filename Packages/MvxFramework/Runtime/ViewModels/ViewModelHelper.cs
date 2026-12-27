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
        // 不缓存服务实例：Host 热重启后旧容器的单例不可继续使用，必须每次从当前 Host 解析。
        private static IMvxViewModelLoader? GetViewModelLoader()
            => MvxHost.Current?.Services.GetService<IMvxViewModelLoader>();

        private static IMvxViewModelByNameLookup? GetViewModelByNameLookup()
            => MvxHost.Current?.Services.GetService<IMvxViewModelByNameLookup>();

        public static Type? GetViewModelType(string viewModelName)
        {
            var viewModelByNameLookup = GetViewModelByNameLookup();
            Type? viewModelType = null;
            return viewModelByNameLookup?.TryLookupByName(viewModelName, out viewModelType) == false ? null : viewModelType;
        }
        
        public static async Task<TViewModel> CreateViewModel<TViewModel>()
            where TViewModel : MvxViewModel
        {
            var viewModelLoader = GetViewModelLoader();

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
            var viewModelLoader = GetViewModelLoader();

            var request = MvxViewModelRequest<TViewModel>.GetDefaultRequest();
            var viewModel = viewModelLoader?.LoadViewModel(request, parameter, null) as TViewModel
                            ?? throw new MvxException($"创建 ViewModel 失败：{typeof(TViewModel).Name}");
            
            if (viewModel.InitializeTask?.Task is { } initializeTask)
                await initializeTask.ConfigureAwait(false);
            
            return viewModel;
        }

    }
}