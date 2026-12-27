#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using MvvmCross.Binding.BindingContext;
using MvvmCross.Exceptions;
using MvvmCross.UI;
using MvvmCross.ViewModels;
using MvxCross.ViewModels;
using MvxCross.Views;
using MvxFramework.Runtime.ViewModels;

namespace MvxFramework.Runtime.Binding
{
    /// <summary>
    /// 视图的绑定入口：在 MvvmCross fluent binding 之上，补上
    /// "按 bindingKey 从本视图节点树里取子组件"这一能力。
    ///
    /// <para>于是绑定语句不必先手写 GetNode，也不必给组件起临时变量名：</para>
    /// <code>setter.Bind&lt;Button&gt;("TabButton").For(nameof(Button.onClick)).To(vm => vm.SelectCommand);</code>
    /// </summary>
    public sealed class MvxViewBindingSet<TViewModel>
        where TViewModel : class, IMvxViewModel
    {
        private readonly IMvxEngineView<TViewModel> _view;
        private readonly MvxFluentBindingDescriptionSet<IMvxEngineView<TViewModel>, TViewModel> _inner;

        internal MvxViewBindingSet(
            IMvxEngineView<TViewModel> view,
            MvxFluentBindingDescriptionSet<IMvxEngineView<TViewModel>, TViewModel> inner)
        {
            _view = view;
            _inner = inner;
        }
        
        /// <summary>按 bindingKey 取子组件并开始绑定。</summary>
        public MvxFluentBindingDescription<TChildTarget, TViewModel> Bind<TChildTarget>(string bindingKey)
            where TChildTarget : class
        {
            var node = _view.VisualNode ??
                       throw new MvxException($"{_view.GetType().Name} 的 VisualNode 未装配，无法按 key 取节点");
            var target = node.GetVariable<TChildTarget>(bindingKey) ??
                         throw new MvxException(
                             $"{_view.GetType().Name} 在 '{bindingKey}' 处找不到 {typeof(TChildTarget).Name}");
            return _inner.Bind(target);
        }

        /// <summary>已有组件实例时直接用（等价于底层 <c>Bind(childTarget)</c>）。</summary>
        public MvxFluentBindingDescription<TChildTarget, TViewModel> Bind<TChildTarget>(TChildTarget childTarget)
            where TChildTarget : class
            => _inner.Bind(childTarget);

        /// <summary>绑定视图自身（等价于底层无参 <c>Bind()</c>）。</summary>
        public MvxFluentBindingDescription<IMvxEngineView<TViewModel>, TViewModel> Bind()
            => _inner.Bind();

        public MvxNestedViewBinding<TViewModel, TView> BindNestedView<TView>(string bindingKey)
            where TView : class, IMvxNestedEngineView, new()
        {
            if (string.IsNullOrEmpty(bindingKey))
                throw new ArgumentException("bindingKey 不能为空", nameof(bindingKey));

            return new MvxNestedViewBinding<TViewModel, TView>(_view, bindingKey);
        }

        public void BindNestedViewList<TView, TItemViewModel>(
            IReadOnlyList<TItemViewModel> items,
            string templateKey,
            string? containerKey = null)
            where TView : MvxListItemView<TItemViewModel>, new()
            where TItemViewModel : MvxListItemViewModel
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (string.IsNullOrEmpty(templateKey)) throw new ArgumentException("模板节点名不能为空", nameof(templateKey));

            var hostNode = _view.VisualNode
                           ?? throw new MvxException($"{_view.GetType().Name} 的 VisualNode 未装配，无法装配列表");
            var hostViewModel = _view.ViewModel
                                ?? throw new MvxException($"{_view.GetType().Name} 的 ViewModel 未赋值，无法装配列表");

            var available = string.Join(", ",
                hostNode.GetVariables<IMvxVisualNode>()?.Select(v => v.bindingKey) ?? Enumerable.Empty<string>());

            var template = hostNode.GetVariable<IMvxVisualNode>(templateKey)
                           ?? throw new MvxException(
                               $"{_view.GetType().Name} 找不到模板节点 '{templateKey}'。现有节点变量：[{available}]");

            var container = string.IsNullOrEmpty(containerKey)
                ? hostNode
                : hostNode.GetVariable<IMvxVisualNode>(containerKey)
                  ?? throw new MvxException(
                      $"{_view.GetType().Name} 找不到容器节点 '{containerKey}'。现有节点变量：[{available}]");

            if (ReferenceEquals(template, container))
                throw new MvxException(
                    $"{_view.GetType().Name} 的模板节点与容器节点是同一个（'{templateKey}'），会把克隆体挂进模板自身。请拆成两个节点。");

            template.Visibility = MvxVisibility.Collapsed;

            if (items.Count == 0) return;

            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];

                var itemNode = template.Clone();
                itemNode.AttachTo(container);
                itemNode.Visibility = MvxVisibility.Collapsed;

                var child = new TView();
                child.AttachVisualNode(itemNode);
                child.ParentView = _view;
                child.ViewModel = item;
                item.ParentViewModel = hostViewModel;
                itemNode.SetNodeName($"{typeof(TView).Name}-{item.Identity}");
                child.ViewDidLoad();
                _view.AddNestedView(child);
            }
        }
        
        public void BindObserveContainer(
            string slotKey,
            Action<IMvxEngineView?> onChanged,
            bool notifyCurrent = true)
        {
            if (string.IsNullOrEmpty(slotKey)) throw new ArgumentException("槽名不能为空", nameof(slotKey));
            if (onChanged == null) throw new ArgumentNullException(nameof(onChanged));

            var stack = _view.GetContainer(slotKey);
            var observer = new SlotObserver(stack, onChanged);

            _view.TrackDisposable(observer);          // ← 一行，托管

            if (notifyCurrent)
            {
                try { onChanged(stack.CurrentView); }
                catch { observer.Dispose(); throw; }
            }
        }

        /// <summary>槽订阅句柄。不再需要知道自己属于谁 —— 释放由宿主的 TrackDisposable 统一驱动。</summary>
        private sealed class SlotObserver : IDisposable
        {
            private IMvxEngineViewStack? _stack;
            private Action<IMvxEngineView?>? _onChanged;

            public SlotObserver(IMvxEngineViewStack stack, Action<IMvxEngineView?> onChanged)
            {
                _stack = stack;
                _onChanged = onChanged;
                stack.CurrentViewChanged += HandleCurrentChanged;
            }

            private void HandleCurrentChanged(object? sender, IMvxEngineView? current)
                => _onChanged?.Invoke(current);

            public void Dispose()
            {
                if (_stack is { } stack) { stack.CurrentViewChanged -= HandleCurrentChanged; _stack = null; }
                _onChanged = null;
            }
        }

    }
}
