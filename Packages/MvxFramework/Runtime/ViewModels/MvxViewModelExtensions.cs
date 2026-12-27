using System.Threading.Tasks;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.ViewModels
{
#nullable enable
    public static class MvxViewModelExtensions
    {
        public static async Task<TViewModel> CreateNestedViewModel<TViewModel>(this MvxViewModel viewModel)
            where TViewModel : MvxViewModel, IMvxNestedEngineViewModel
        {
            var nestedViewModel = await MvxViewModelHelper.CreateViewModel<TViewModel>();
            nestedViewModel.ParentViewModel = viewModel;
            return nestedViewModel;
        }
        
        public static async Task<TViewModel> CreateNestedViewModel<TViewModel, TParameter>(this MvxViewModel viewModel, TParameter parameter)
            where TViewModel : MvxViewModel, IMvxNestedEngineViewModel
            where TParameter : notnull
        {
            var nestedViewModel = await MvxViewModelHelper.CreateViewModel<TViewModel, TParameter>(parameter);
            nestedViewModel.ParentViewModel = viewModel;
            return nestedViewModel;
        }
    }
}