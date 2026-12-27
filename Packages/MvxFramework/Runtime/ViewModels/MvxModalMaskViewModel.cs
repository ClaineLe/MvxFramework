#nullable enable
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Commands;
using MvvmCross.Hosting;
using MvvmCross.Logging;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.ViewModels
{
    public class MvxModalMaskViewModel : MvxEngineViewModel, IMvxNestedEngineViewModel, IMvxModalMaskViewModel
    {
        public IMvxViewModel? ParentViewModel { get; set; }

        /// <summary>遮罩默认不透明度：既有的模态弹窗都按这个值压暗场景。</summary>
        public const float DefaultAlpha = 0.8f;

        private float _alpha = DefaultAlpha;
        public float Alpha
        {
            get => _alpha;
            set => SetProperty(ref _alpha, value);
        }

        private string _emptyTouchDesc = "点击空白处关闭";
        public string EmptyTouchDesc
        {
            get => _emptyTouchDesc;
            set => SetProperty(ref _emptyTouchDesc, value);
        }
        
        private bool _closeable = true;
        public bool Closeable
        {
            get => _closeable;
            set
            {
                if (SetProperty(ref _closeable, value))
                    CloseCommand.RaiseCanExecuteChanged();
            }
        }

        private IMvxAsyncCommand? _closeCommand;
        public IMvxAsyncCommand CloseCommand => _closeCommand ??= new MvxAsyncCommand(OnClickEmptyExecute, CanClickEmptyExecute);
        
        protected virtual bool CanClickEmptyExecute() => Closeable;
        
        protected virtual async Task OnClickEmptyExecute()
        {
            var logger = MvxLogHost.GetLog<MvxModalMaskViewModel>();
            
            if (ParentViewModel is null)
            {
                logger?.LogWarning("模态遮罩点击被忽略：ParentViewModel 未赋值（是否漏了 BindNestedView？）");
                return;
            }
            
            var navigation = MvxHost.Current?.Services.GetService<IMvxNavigationService>();
            if (navigation is null)
            {
                logger?.LogError("模态遮罩点击失败：容器里没有 IMvxNavigationService");
                return;
            }

            try
            {
                if (!await navigation.Close(ParentViewModel).ConfigureAwait(false))
                    logger?.LogWarning("模态遮罩关闭未命中：{ViewModel}", ParentViewModel.GetType().Name);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "模态遮罩关闭失败");
            }
        }

    }
}