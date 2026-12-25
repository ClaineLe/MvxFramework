using MvvmCross.Commands;
using MvvmCross.ViewModels;

namespace MvxCross.ViewModels
{
    public interface IMvxModalMaskViewModel : IMvxViewModel
    {
        float Alpha { get; }
        
        IMvxAsyncCommand CloseCommand { get; }

        string EmptyTouchDesc { get; }
    }
}