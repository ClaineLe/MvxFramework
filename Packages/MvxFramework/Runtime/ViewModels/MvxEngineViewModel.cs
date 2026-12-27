using MvvmCross.UI;
using MvvmCross.ViewModels;

namespace MvxFramework.Runtime.ViewModels
{
    public abstract class MvxEngineViewModel : MvxViewModel
    {
        private MvxVisibility _visibility = MvxVisibility.Visible;

        /// <summary>
        /// Visible   : 显示
        /// Hidden    : 隐藏但占位（CanvasGroup.alpha = 0，仍参与布局）
        /// Collapsed : 隐藏且不占位（SetActive(false)，退出布局）
        /// </summary>
        public MvxVisibility Visibility
        {
            get => _visibility;
            set => SetProperty(ref _visibility, value);
        }
    }
}