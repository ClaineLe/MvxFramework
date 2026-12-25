#nullable enable
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    public interface IMvxEngineViewRegistration
    {
        void Apply(IMvxViewsContainer container, IMvxViewModelTypeFinder? typeFinder);
    }
}