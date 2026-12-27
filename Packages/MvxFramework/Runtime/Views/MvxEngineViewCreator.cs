#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.Logging;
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
            if (viewType == null)
                throw new MvxException($"找不到 {request.ViewModelType.FullName} 对应的 View");

            IMvxVisualNode? node = null;
            IMvxEngineView? view = null;

            try
            {
                node = await LoadVisualNode(viewType);

                if (Activator.CreateInstance(viewType) is not IMvxEngineView created)
                    throw new MvxException($"View 类型 {viewType.FullName} 未实现 IMvxEngineView");
                view = created;

                view.AttachVisualNode(node);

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
            catch (Exception ex)
            {
                // 创建阶段失败：栈尚未被修改，这里只释放本次尚未提交的半成品，避免节点/VM 泄漏。
                var logger = MvxLogHost.GetLog<MvxEngineViewCreator>();
                logger?.LogError(ex, "创建视图失败，释放已创建的半成品：{ViewType}", viewType.Name);

                if (view != null)
                {
                    try { view.ViewDidDispose(viewFinishing: false); }
                    catch (Exception cleanupEx) { logger?.LogWarning(cleanupEx, "清理视图失败：{ViewType}", viewType.Name); }

                    try { view.DisposeVisualNode(); }
                    catch (Exception cleanupEx) { logger?.LogWarning(cleanupEx, "销毁视图节点失败：{ViewType}", viewType.Name); }
                }
                else if (node != null)
                {
                    try { node.Dispose(); }
                    catch (Exception cleanupEx) { logger?.LogWarning(cleanupEx, "销毁视图节点失败：{ViewType}", viewType.Name); }
                }

                throw;
            }
        }
    }
}