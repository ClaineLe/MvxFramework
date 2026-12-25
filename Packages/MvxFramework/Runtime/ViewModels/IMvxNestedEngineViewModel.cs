#nullable enable
using MvvmCross.ViewModels;

namespace MvxCross.ViewModels
{
    public interface IMvxNestedEngineViewModel : IMvxViewModel
    {
        IMvxViewModel? ParentViewModel { get; set; }
    }    
}