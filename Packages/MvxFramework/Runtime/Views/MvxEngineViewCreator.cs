#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MvvmCross.Exceptions;
using MvvmCross.ViewModels;
using MvvmCross.Views;

namespace MvxCross.Views
{
    public abstract class MvxEngineViewCreator : MvxViewsContainer, IMvxEngineViewCreator
    {
        private readonly IMvxViewModelLoader _viewModelLoader;
        
        protected abstract Task<IMvxVisualNode> LoadVisualNode(System.Type viewType);
        public abstract Task DestroyViewAsync(IMvxEngineView engineView);
        
        protected MvxEngineViewCreator(IMvxViewModelLoader viewModelLoader)
        {
            _viewModelLoader = viewModelLoader ?? throw new ArgumentNullException(nameof(viewModelLoader));
        }
        
        public async Task<IMvxEngineView> CreateViewAsync(MvxViewModelRequest request, IMvxEngineView? parentView = null)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var viewType = GetViewType(request.ViewModelType);

            if (Activator.CreateInstance(viewType) is not IMvxEngineView view)
                throw new MvxException($"View 类型 {viewType.FullName} 未实现 IMvxEngineView");

            view.AttachVisualNode(await LoadVisualNode(viewType));

            if (request is MvxViewModelInstanceRequest instanceRequest)
                view.ViewModel = instanceRequest.ViewModelInstance;
            else
                view.ViewModel = _viewModelLoader.LoadViewModel(request, null);
            
            if (view.ViewModel?.InitializeTask?.Task is { } initializeTask)
                await initializeTask;

            if (parentView != null)
            {
                if (view is not IMvxNestedEngineView nestedEngineView)
                    throw new MvxException(
                        $"视图 {viewType.Name} 被指定了 parentView，但未实现 IMvxNestedEngineView。");

                nestedEngineView.ParentView = parentView;
            }
            
            view.ViewDidLoad();
            
            return view;
        }
    }
}