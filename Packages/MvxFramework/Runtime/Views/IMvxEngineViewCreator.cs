#nullable enable
using System.Threading.Tasks;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    public interface IMvxEngineViewCreator : IMvxViewsContainer
    {
        Task<IMvxEngineView> CreateViewAsync(MvxViewModelRequest request, IMvxEngineView? parentView = null);
        Task DestroyViewAsync(IMvxEngineView engineView);
    }
}