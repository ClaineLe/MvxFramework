#nullable enable
using MvxCross.ViewModels;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.Views
{
    public abstract class MvxListItemView<TViewModel>
        : MvxEngineView<TViewModel>, IMvxNestedEngineView
        where TViewModel : MvxListItemViewModel
    {
        public IMvxEngineView? ParentView { get; set; }
    }
}