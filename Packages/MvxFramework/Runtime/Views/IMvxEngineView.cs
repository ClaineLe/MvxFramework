#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MvvmCross.Base;
using MvvmCross.Binding.BindingContext;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    public interface IMvxEngineView : IMvxView, IMvxBindingContextOwner, IMvxDisposeSource
    {
        IMvxVisualNode? VisualNode { get; }
        void AttachVisualNode(IMvxVisualNode node);
        void DisposeVisualNode();
        void ViewDidLoad();
        Task ViewAppear();
        Task ViewDisappear();
        void ViewDidDispose(bool viewFinishing = true);
        IMvxEngineViewStack GetContainer(string slotKey);
        IReadOnlyCollection<IMvxEngineViewStack> Stacks { get; }
        IReadOnlyList<IMvxNestedEngineView> NestedViews { get; }
        bool AddNestedView(IMvxNestedEngineView nestedView);
        bool RemoveNestedView(IMvxNestedEngineView nestedView);
        void TrackDisposable(IDisposable disposable);
    }
    
    public interface IMvxEngineView<TViewModel> : IMvxEngineView, IMvxView<TViewModel> 
        where TViewModel : class, IMvxViewModel
    {
    }
}
