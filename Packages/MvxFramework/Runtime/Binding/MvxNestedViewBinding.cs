#nullable enable
using System;
using MvvmCross.Exceptions;
using MvvmCross.ViewModels;
using MvxCross.ViewModels;
using MvxCross.Views;

namespace MvxFramework.Runtime.Binding
{
    public sealed class MvxNestedViewBinding<TViewModel, TView>
        where TViewModel : class, IMvxViewModel
        where TView : class, IMvxNestedEngineView, new()
    {
        private readonly IMvxEngineView<TViewModel> _host;
        private readonly string _bindingKey;

        internal MvxNestedViewBinding(IMvxEngineView<TViewModel> host, string bindingKey)
        {
            _host = host;
            _bindingKey = bindingKey;
        }

        public void To<TChildViewModel>(Func<TViewModel, TChildViewModel> selector)
            where TChildViewModel : MvxViewModel, IMvxNestedEngineViewModel
        {
            if (selector == null)
                throw new ArgumentNullException(nameof(selector));

            if (_host.ViewModel is not { } hostViewModel)
                throw new MvxException(
                    $"{_host.GetType().Name} 的 ViewModel 未赋值，无法装配内嵌视图 '{_bindingKey}'");

            var hostNode = _host.VisualNode
                ?? throw new MvxException(
                    $"{_host.GetType().Name} 的 VisualNode 未装配，无法定位内嵌视图 '{_bindingKey}'");

            // 变量需指向内嵌预制体实例的"根"：GameObject 或它上面的 MvxUnityVisualNode 都行
            var node = hostNode.GetVariable<IMvxVisualNode>(_bindingKey)
                ?? throw new MvxException(
                    $"{_host.GetType().Name} 在 '{_bindingKey}' 处找不到节点。" +
                    $"请在该视图根节点的变量表里把 '{_bindingKey}' 指向内嵌预制体实例的根。");

            var nested = new TView();
            nested.AttachVisualNode(node);           // ← 复用已有公开装配点：只认领，其余一概不做

            if (nested is not IMvxEngineView<TChildViewModel> childView)
                throw new MvxException(
                    $"{typeof(TView).Name} 未实现 IMvxEngineView<{typeof(TChildViewModel).Name}>，" +
                    $"请检查 BindNestedView<TView> 与 .To(vm => ...) 是否指向同一对 View/VM。");

            nested.ParentView = _host;
            childView.ViewModel = selector.Invoke(hostViewModel);
            childView.ViewModel.ParentViewModel = _host.ViewModel;
            
            childView.ViewDidLoad();
            _host.AddNestedView(nested);
        }
    }
}
