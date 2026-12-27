#nullable enable
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.Logging;
using MvvmCross.Navigation;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxInteractionFacade : IMvxInteractionFacade
    {
        private readonly IMvxNavigationService _navigation;
        private readonly IMvxViewModelLoader _loader;

        public MvxInteractionFacade(IMvxNavigationService navigation, IMvxViewModelLoader loader)
        {
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
        }

        public Task AlertAsync(string message) => AlertAsync(new MvxAlertConfig { Message = message });

        public Task AlertAsync(MvxAlertConfig config)
            => ShowVoidDialogAsync<MvxAlertDialogViewModel>(vm => vm.Prepare(config));

        public Task<bool> ConfirmAsync(string message) => ConfirmAsync(new MvxConfirmConfig { Message = message });

        public Task<bool> ConfirmAsync(MvxConfirmConfig config)
            => ShowDialogAsync<MvxConfirmDialogViewModel, bool>(vm => vm.Prepare(config));

        public Task<MvxPromptResult> PromptAsync(string message) => PromptAsync(new MvxPromptConfig { Message = message });

        public Task<MvxPromptResult> PromptAsync(MvxPromptConfig config)
            => ShowDialogAsync<MvxPromptDialogViewModel, MvxPromptResult>(vm => vm.Prepare(config));

        public Task<MvxActionSheetResult> ActionSheetAsync(MvxActionSheetConfig config)
            => ShowDialogAsync<MvxActionSheetDialogViewModel, MvxActionSheetResult>(vm => vm.Prepare(config));

        public IMvxToastHandle Toast(string message) => Toast(new MvxToastConfig(message));

        public IMvxToastHandle Toast(MvxToastConfig config)
        {
            var handle = new MvxToastHandle();
            _ = ShowToastCoreAsync(handle, config);
            return handle;
        }

        public Task<IMvxProgressDialog> ShowProgressAsync(MvxProgressDialogConfig config)
            => ShowProgressCoreAsync(config);

        public async Task<TResult> ShowDialogAsync<TViewModel, TResult>(
            Action<TViewModel>? prepare = null,
            Func<TViewModel, Task>? prepareAsync = null)
            where TViewModel : MvxDialogViewModelBase<TResult>
        {
            var vm = await CreateViewModelAsync<TViewModel>();
            prepare?.Invoke(vm);
            if (prepareAsync != null) await prepareAsync(vm);

            if (!await _navigation.Navigate(vm))
                throw new MvxException($"对话框 {typeof(TViewModel).Name} 导航失败：View 未注册或目标层不存在。");

            return await vm.Completion;
        }

        private async Task ShowVoidDialogAsync<TViewModel>(Action<TViewModel>? prepare = null)
            where TViewModel : MvxDialogViewModelBase
        {
            var vm = await CreateViewModelAsync<TViewModel>();
            prepare?.Invoke(vm);

            if (!await _navigation.Navigate(vm))
                throw new MvxException($"对话框 {typeof(TViewModel).Name} 导航失败：View 未注册或目标层不存在。");

            await vm.Completion;
        }

        private async Task<IMvxProgressDialog> ShowProgressCoreAsync(MvxProgressDialogConfig config)
        {
            var vm = await CreateViewModelAsync<MvxProgressDialogViewModel>();
            vm.Prepare(config);

            if (!await _navigation.Navigate(vm))
                throw new MvxException("显示进度对话框失败：View 未注册或目标层不存在。");

            return new MvxProgressDialogHandle(vm);
        }

        private async Task ShowToastCoreAsync(MvxToastHandle handle, MvxToastConfig config)
        {
            try
            {
                var vm = await CreateViewModelAsync<MvxToastDialogViewModel>();
                vm.Prepare(config);

                if (!handle.Attach(vm)) return;

                if (!await _navigation.Navigate(vm))
                    MvxLogHost.GetLog<MvxInteractionFacade>()?.Log(LogLevel.Error, "Toast 导航失败：View 未注册。");
            }
            catch (Exception ex)
            {
                handle.Attach(null);
                MvxLogHost.GetLog<MvxInteractionFacade>()?.Log(LogLevel.Error, ex, "显示 Toast 失败。");
            }
        }

        private async Task<TViewModel> CreateViewModelAsync<TViewModel>() where TViewModel : MvxViewModel
        {
            var request = MvxViewModelRequest<TViewModel>.GetDefaultRequest();

            if (_loader.LoadViewModel(request, null) is not TViewModel vm)
                throw new MvxException($"创建 {typeof(TViewModel).Name} 失败（loader 返回 null 或类型不符）。");

            if (vm.InitializeTask?.Task is { } initializeTask)
                await initializeTask;

            return vm;
        }
    }
}
