#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.Presenters;
using MvvmCross.Presenters.Attributes;
using MvvmCross.ViewModels;
using MvxCross.Presenters.Attributes;
using MvxCross.Presenters.Hints;
using MvxCross.ViewModels;
using MvxCross.Views;

namespace MvxCross.Presenters
{
    public abstract class MvxEngineViewPresenter : MvxAttributeViewPresenter, IMvxEngineViewPresenter
    {
        private readonly ILogger? _logger;
        private readonly IMvxEngineLayerHost _layerHost;
        private readonly IMvxEngineViewCreator _viewCreator;

        protected virtual Task SetupModalMask(IMvxEngineView view, MvxEngineRootPresentationAttribute attribute) => Task.CompletedTask;

        protected MvxEngineViewPresenter(ILoggerFactory loggerFactory, IMvxEngineLayerHost layerHost, IMvxEngineViewCreator viewCreator)
        {
            _logger = loggerFactory.CreateLogger(nameof(MvxEngineViewPresenter));
            _layerHost = layerHost ?? throw new ArgumentNullException(nameof(layerHost));
            _viewCreator = viewCreator ?? throw new ArgumentNullException(nameof(viewCreator));

            AddPresentationHintHandler<MvxEngineClearPresentationHint>(OnClearHint);
            AddPresentationHintHandler<MvxEngineRemovePresentationHint>(OnRemoveHint);
            AddPresentationHintHandler<MvxEnginePopPresentationHint>(OnPopHint);
            AddPresentationHintHandler<MvxEnginePopToRootPresentationHint>(OnPopToRootHint);
            AddPresentationHintHandler<MvxEnginePagePresentationHint>(OnPageHint);
        }

        public override MvxBasePresentationAttribute CreatePresentationAttribute(Type? viewModelType, Type? viewType)
        {
            var defaultLayer = _layerHost.GetDefault();
            _logger?.LogTrace("View {ViewType} 未标注展示属性，假定为默认层 '{Layer}' 的根视图", viewType?.Name, defaultLayer.Definition.Name);

            return new MvxEngineRootPresentationAttribute(defaultLayer.Definition.Name)
            {
                ViewModelType = viewModelType,
                ViewType = viewType,
            };
        }

        public override void RegisterAttributeTypes()
        {
            AttributeTypesToActionsDictionary.Register<MvxEngineRootPresentationAttribute>(ShowRootView, CloseRootView);
            AttributeTypesToActionsDictionary.Register<MvxEngineChildPresentationAttribute>(ShowChildView, CloseChildView);
        }

        /********************* MvxPresentationHints ************************/
        protected virtual async Task<bool> OnClearHint(MvxEngineClearPresentationHint hint)
        {
            if (hint.LayerName is { } layerName)
            {
                await ClearStackAsync(_layerHost.Get(layerName));
                return true;
            }

            foreach (var definition in _layerHost.Layers)
                await ClearStackAsync(_layerHost.Get(definition.Name));

            return true;
        }

        protected virtual async Task<bool> OnRemoveHint(MvxEngineRemovePresentationHint hint)
        {
            if (!TryFindStack(hint.ViewModelType, out var stack) || stack == null)
            {
                _logger?.LogWarning("移除被忽略：找不到承载 {ViewModelType} 的栈", hint.ViewModelType.Name);
                return false;
            }

            var view = stack.FindView(hint.ViewModelType);
            if (view == null)
                return false;

            var changed = await Ops(stack).RemoveAsync(view);
            await DestroyRemovedAsync(changed.Removed);
            return true;
        }

        protected virtual async Task<bool> OnPopHint(MvxEnginePopPresentationHint hint)
        {
            if (!TryFindStack(hint.ViewModelToPopTo, out var stack) || stack == null)
            {
                _logger?.LogWarning("回退被忽略：找不到承载 {ViewModelType} 的栈", hint.ViewModelToPopTo.Name);
                return false;
            }

            var view = stack.FindView(hint.ViewModelToPopTo);
            if (view == null)
                return false;

            var changed = await Ops(stack).PopToAsync(view);
            await DestroyRemovedAsync(changed.Removed);
            return true;
        }

        protected virtual async Task<bool> OnPopToRootHint(MvxEnginePopToRootPresentationHint hint)
        {
            var layer = string.IsNullOrEmpty(hint.LayerName)
                ? _layerHost.GetDefault()
                : _layerHost.Get(hint.LayerName!);

            var changed = await Ops(layer).PopToRootAsync();
            await DestroyRemovedAsync(changed.Removed);
            return true;
        }

        /// <summary>切页签：已在容器中只置顶，否则走正常呈现（≈ MVX ChangePagePresentation）。</summary>
        protected virtual async Task<bool> OnPageHint(MvxEnginePagePresentationHint hint)
        {
            var request = new MvxViewModelRequest(hint.ViewModelType);
            var attribute = GetPresentationAttribute(request);      // 只解析 attribute，不实例化 VM

            if (attribute is not MvxEngineChildPresentationAttribute child)
            {
                _logger?.LogWarning("切页被忽略：{ViewModel} 不是子视图呈现（{Attribute}）",
                    hint.ViewModelType.Name, attribute.GetType().Name);
                return false;
            }

            var viewType = ViewsContainer?.GetViewType(hint.ViewModelType);
            if (viewType == null)
            {
                _logger?.LogWarning("切页被忽略：找不到 {ViewModel} 对应的视图类型", hint.ViewModelType.Name);
                return false;
            }

            // 已打开过 → 只置顶（≈ ViewPager.SetCurrentItem）。不创建 VM，避免每次切页都生成垃圾
            if (TryResolveHostSlot(child, out var stack, out _) && stack != null)
            {
                if (stack.FindViewByKey(child.ResolveReuseKey(viewType)) is { } existing
                    && await Ops(stack).PromoteToTopAsync(existing))
                    return true;
            }

            // 没打开过 → 正常呈现（创建 VM + 视图）
            return await ShowChildView(viewType, child, request);
        }

        /********************* MvxPresentationHints ************************/
        /// <summary>
        /// 深度优先遍历所有栈：层 → 层内视图的槽 → 递归进槽内视图的槽
        /// （≈ MVX <c>MvxAndroidViewPresenter.FindFragmentInChildren</c>：先自己，再递归子容器）。
        /// <para>注意：槽由 <see cref="IMvxEngineView.GetContainer"/> 懒创建，
        /// 因此本遍历只覆盖"已经实例化过"的槽 —— 对"查找已存在视图"的场景恰好成立。</para>
        /// </summary>
        private IEnumerable<IMvxEngineViewStack> AllStacks()
        {
            foreach (var definition in _layerHost.Layers)
            {
                foreach (var stack in VisitStack(_layerHost.Get(definition.Name)))
                    yield return stack;
            }
        }

        /// <summary>先返回自身，再递归它的每一个槽。</summary>
        private static IEnumerable<IMvxEngineViewStack> VisitStack(IMvxEngineViewStack stack)
        {
            yield return stack;

            foreach (var view in stack.Views)
            {
                foreach (var slot in view.Stacks)
                {
                    foreach (var nested in VisitStack(slot))
                        yield return nested;
                }
            }
        }


        /// <summary>按 ViewModel 类型定位所在栈；未命中返回 false。</summary>
        private bool TryFindStack(Type viewModelType, out IMvxEngineViewStack? stack)
        {
            foreach (var candidate in AllStacks())
            {
                if (candidate.FindView(viewModelType) != null)
                {
                    stack = candidate;
                    return true;
                }
            }

            stack = null;
            return false;
        }
        /****************************************************************/
        protected virtual async Task<bool> ShowRootView(Type viewType, MvxEngineRootPresentationAttribute attribute, MvxViewModelRequest request)
        {
            ValidateArguments(viewType, attribute, request);
            attribute.Validate();

            return await ShowInStackAsync(
                ResolveLayer(attribute, viewType),
                viewType, attribute, request,
                onCreated: attribute.Modal
                    ? view => SetupModalMask(view, attribute)   // 遮罩必须在入栈前装好
                    : null);
        }

        protected virtual async Task<bool> CloseRootView(IMvxViewModel viewModel, MvxEngineRootPresentationAttribute attribute)
        {
            ValidateArguments(viewModel, attribute);
            return await CloseInStackAsync(ResolveLayer(attribute, viewModel.GetType()), viewModel);
        }

        protected virtual async Task<bool> ShowChildView(Type viewType, MvxEngineChildPresentationAttribute attribute, MvxViewModelRequest request)
        {
            ValidateArguments(viewType, attribute, request);
            attribute.Validate();

            var (stack, hostView) = ResolveHostSlot(attribute, viewType);

            // 子呈现的 VM 也属于宿主视图的“子”：用 attribute 声明的 HostViewType 解析出宿主，
            // 交给 ShowInStackAsync 在装配时补上 ParentViewModel。
            return await ShowInStackAsync(stack, viewType, attribute, request, hostView);
        }

        protected virtual async Task<bool> CloseChildView(IMvxViewModel viewModel, MvxEngineChildPresentationAttribute attribute)
        {
            ValidateArguments(viewModel, attribute);

            if (!TryResolveHostSlot(attribute, out var stack, out _) || stack == null)
            {
                _logger?.LogWarning("关闭被忽略：找不到宿主槽 '{Slot}'（ViewModel: {ViewModel}）",
                    attribute.SlotKey, viewModel.GetType().Name);
                return false;
            }

            return await CloseInStackAsync(stack, viewModel);
        }
        
        protected virtual async Task<bool> ShowInStackAsync(
            IMvxEngineViewStack stack,
            Type viewType,
            MvxEnginePresentationAttribute attribute,
            MvxViewModelRequest request,
            IMvxEngineView? hostView = null,
            Func<IMvxEngineView, Task>? onCreated = null)
        {
            // 复用：命中已有实例则只提升（≈ MVX IsCacheableFragment + FindFragmentByTag + ft.Show）
            if (attribute.IsCacheable)
            {
                var reuseKey = attribute.ResolveReuseKey(viewType);
                if (stack.FindViewByKey(reuseKey) is { } cached)
                {
                    if (await Ops(stack).PromoteToTopAsync(cached))
                    {
                        _logger?.LogTrace("复用已有视图 {ViewType}（复用键 '{ReuseKey}'）", viewType.Name, reuseKey);
                        return true;
                    }

                    _logger?.LogWarning("复用的视图不在容器中，改为新建：{ViewType}（复用键 '{ReuseKey}'）",
                        viewType.Name, reuseKey);
                }
            }

            var view = await _viewCreator.CreateViewAsync(request);

            try
            {
                // 视图已创建（Initialize 已跑完），入栈前补上逻辑父：
                // 静态嵌套/列表由绑定层建立，这里补齐“子呈现”这条路径。
                if (hostView?.ViewModel is { } hostViewModel
                    && view.ViewModel is IMvxNestedEngineViewModel nestedViewModel)
                    nestedViewModel.ParentViewModel = hostViewModel;

                if (onCreated != null)
                    await onCreated(view);

                var changed = await Ops(stack).PushAsync(view, ToPushIntent(attribute, viewType));
                await DestroyRemovedAsync(changed.Removed);
                return true;
            }
            catch (Exception ex)
            {
                // 视图已创建但未能成功提交到栈：释放这个尚未入栈的视图，避免节点/VM 泄漏。
                _logger?.LogError(ex, "呈现视图失败，释放已创建的视图：{View}", view.GetType().Name);
                await SafeDestroyViewAsync(view);
                throw;
            }
        }
        
        private IMvxEngineLayer ResolveLayer(MvxEngineRootPresentationAttribute attribute, Type viewType)
        {
            if (string.IsNullOrEmpty(attribute.LayerName))
                throw new MvxException($"视图 {viewType.Name} 的层目标不合法：LayerName 为空。");

            return _layerHost.Get(attribute.LayerName);
        }

        private (IMvxEngineViewStack Stack, IMvxEngineView HostView) ResolveHostSlot(MvxEngineChildPresentationAttribute attribute, Type viewType)
        {
            if (TryResolveHostSlot(attribute, out var stack, out var hostView) && stack != null && hostView != null)
                return (stack, hostView);

            throw new MvxException(
                $"视图 {viewType.Name} 的宿主 {attribute.HostViewType.Name} 当前不在任何层中，无法呈现到槽 '{attribute.SlotKey}'。");
        }

        private bool TryResolveHostSlot(
            MvxEngineChildPresentationAttribute attribute,
            out IMvxEngineViewStack? stack,
            out IMvxEngineView? hostView)
        {
            stack = null;
            hostView = null;

            // 宿主自己可能就压在某个槽里（宿主页内再开子宿主页）——
            // 只查层这一条栈会漏，必须递归（≈ MVX GetFragmentByViewType → FindFragmentInChildren）。
            foreach (var candidate in AllStacks())
            {
                if (candidate.FindView(attribute.HostViewType) is not { } host)
                    continue;

                hostView = host;
                stack = host.GetContainer(attribute.SlotKey);
                return true;
            }

            return false;
        }

        /********************* 引擎内部契约 ************************/
        /// <summary>只读面 → 引擎内部编排契约。非引擎实现会抛（引擎自建栈不会发生）。</summary>
        private static IMvxEngineStackOperations Ops(IMvxEngineViewStack stack)
            => stack as IMvxEngineStackOperations
               ?? throw new MvxException($"视图栈 {stack.GetType().Name} 未实现 IMvxEngineStackOperations。");

        /// <summary>把 presenter 层的 attribute 翻译成引擎语义（Views 层不再认识 attribute）。</summary>
        private static MvxEnginePushIntent ToPushIntent(MvxEnginePresentationAttribute attribute, Type viewType)
            => new(attribute.ResolveReuseKey(viewType), attribute.ReplacePrevious, attribute.Overlay);

        private async Task ClearStackAsync(IMvxEngineViewStack stack)
        {
            var changed = await Ops(stack).ClearAsync();
            await DestroyRemovedAsync(changed.Removed);
        }

        private async Task DestroyRemovedAsync(IReadOnlyList<IMvxEngineView>? removed)
        {
            if (removed is null)
                return;

            foreach (var view in removed)
                await SafeDestroyViewAsync(view);
        }

        /// <summary>销毁单个视图；任何清理异常只记录，不影响调用方的导航流程。</summary>
        private async Task SafeDestroyViewAsync(IMvxEngineView view)
        {
            try
            {
                // 递归清空它自己的槽（子视图同样走完整退场/销毁生命周期）
                foreach (var container in view.Stacks)
                    await ClearStackAsync(container);

                view.ViewDidDispose();
                await _viewCreator.DestroyViewAsync(view);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "销毁视图失败：{View}", view.GetType().Name);
            }
        }

        /// <summary>按 VM 定位关闭：栈顶 → Pop；非栈顶 → Remove（不再限制"只能关前台"）。</summary>
        protected virtual async Task<bool> CloseInStackAsync(IMvxEngineViewStack stack, IMvxViewModel viewModel)
        {
            var view = stack.FindView(viewModel);
            if (view == null)
            {
                _logger?.LogWarning("关闭被忽略：视图不在容器中（ViewModel: {ViewModel}）", viewModel.GetType().Name);
                return false;
            }

            var changed = ReferenceEquals(stack.CurrentView, view)
                ? await Ops(stack).PopAsync()
                : await Ops(stack).RemoveAsync(view);

            await DestroyRemovedAsync(changed.Removed);
            return true;
        }

        /******************** ValidateArguments ***************************/
        private static void ValidateArguments(Type? viewType, MvxEnginePresentationAttribute? attribute, MvxViewModelRequest? request)
        {
            if (viewType == null)
                throw new ArgumentNullException(nameof(viewType));

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (attribute == null)
                throw new ArgumentNullException(nameof(attribute));
        }

        private static void ValidateArguments(IMvxViewModel? viewModel, MvxEnginePresentationAttribute? attribute)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (attribute == null)
                throw new ArgumentNullException(nameof(attribute));
        }
        /******************** ValidateArguments ***************************/
    }
}
