#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using MvvmCross.Binding.BindingContext;
using MvvmCross.Exceptions;
using MvvmCross.UI;
using MvvmCross.ViewModels;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.ViewModels;

namespace MvxCross.Views
{
    public abstract class MvxEngineView : IMvxEngineView
    {
        public IReadOnlyCollection<IMvxEngineViewStack> Stacks => _containers.Values.ToArray();

        public object? DataContext
        {
            get => BindingContext.DataContext;
            set => BindingContext.DataContext = value;
        }

        public IMvxViewModel? ViewModel
        {
            get => DataContext as IMvxViewModel;
            set => DataContext = value;
        }
        
        private IMvxBindingContext? _bindingContext;

        public IMvxBindingContext BindingContext
        {
            get
            {
                if (_bindingContext is null)
                    this.CreateBindingContext();
                return _bindingContext ?? throw new MvxException($"视图 {GetType().Name} 的 BindingContext 尚未创建");
            }
            set => _bindingContext = value;
        }

        public event EventHandler? DisposeCalled;
        private bool _isShown;
        
        private bool _disposed;
        protected bool IsDisposed => _disposed;
        
        protected virtual void OnViewDidLoad() { }
        protected virtual Task OnViewWillAppear() => Task.CompletedTask;
        protected virtual Task OnViewDidAppear() => Task.CompletedTask;
        protected virtual Task OnViewWillDisappear() => Task.CompletedTask;
        protected virtual Task OnViewDidDisappear() => Task.CompletedTask;
        protected virtual void OnViewDidDispose() { }

        public IMvxVisualNode? VisualNode { get; private set; }
        private readonly Dictionary<string, IMvxEngineViewStack> _containers = new(StringComparer.Ordinal);

        public void AttachVisualNode(IMvxVisualNode? node) 
            => VisualNode = node;

        public void DisposeVisualNode()
        {
            VisualNode?.Dispose();
            VisualNode = null;
        }
        
        public void ViewDidLoad()
        {
            ViewModel?.ViewCreated();
            this.OnViewDidLoad();
        }
        
        public async Task ViewAppear()
        {
            await this.OnViewWillAppear();
            ViewModel?.ViewAppearing();

            if (VisualNode != null)
            {
                _isShown = true;
                ApplyRootVisibility();
                await VisualNode.AppearAsync();
            }
            
            foreach (var nested in _nestedViews)
                await nested.ViewAppear();

            await this.OnViewDidAppear();
            ViewModel?.ViewAppeared();
        }

        protected void ApplyRootVisibility()
        {
            if (VisualNode is not { } node) return;

            if (!_isShown)
            {
                node.Visibility = MvxVisibility.Collapsed;   // 栈不可见：一律不占位
                return;
            }

            node.Visibility = ViewModel is MvxEngineViewModel vm
                ? vm.Visibility
                : MvxVisibility.Visible;
        }
        public async Task ViewDisappear()
        {
            await this.OnViewWillDisappear();
            ViewModel?.ViewDisappearing();

            foreach (var nested in _nestedViews)
                await nested.ViewDisappear();
            
            if (VisualNode != null)
                await VisualNode.DisappearAsync();
            
            _isShown = false;
            ApplyRootVisibility();
            
            await this.OnViewDidDisappear();
            ViewModel?.ViewDisappeared();
        }

        public void ViewDidDispose(bool viewFinishing = true)
        {
            if (_disposed) 
                return;
            _disposed = true;

            foreach (var nested in _nestedViews) 
                nested.ViewDidDispose(viewFinishing);
            _nestedViews.Clear();
            
            foreach (var container in _containers.Values)
                (container as IDisposable)?.Dispose();
            _containers.Clear();
            
            this.OnViewDidDispose();
            ViewModel?.ViewDestroy(viewFinishing);
            _bindingContext?.ClearAllBindings();

            // 订阅在"对外广播"之前收干净；LIFO（后登记先释放）
            for (var i = _trackedDisposables.Count - 1; i >= 0; i--)
                _trackedDisposables[i].Dispose();
            _trackedDisposables.Clear();

            DisposeCalled?.Invoke(this, EventArgs.Empty);
        }

        
        public IMvxEngineViewStack GetContainer(string slotKey)
        {
            if (_containers.TryGetValue(slotKey, out var container))
                return container;

            var root = VisualNode ?? throw new MvxException($"视图 {GetType().Name} 没有 VisualNode，无法创建容器");

            if (string.IsNullOrEmpty(slotKey))
                return _containers[slotKey] = new MvxEngineViewStack(root);

            var slot = root.GetVariable<IMvxVisualNode>(slotKey);
            if (slot == null)
            {
                var available = root.GetVariables<IMvxVisualNode>()?.Select(v => v.bindingKey) ?? Enumerable.Empty<string>();
                throw new MvxException($"视图 {GetType().Name} 上找不到槽 '{slotKey}'。可用槽：[{string.Join(", ", available)}]");
            }
            return _containers[slotKey] = new MvxEngineViewStack(slot);
        }

        private readonly List<IMvxNestedEngineView> _nestedViews = new();

        public IReadOnlyList<IMvxNestedEngineView> NestedViews => _nestedViews;
        
        public bool AddNestedView(IMvxNestedEngineView nestedView)
        {
            if (nestedView == null)
                throw new ArgumentNullException(nameof(nestedView));

            if (nestedView.VisualNode == null)
                throw new MvxException(
                    $"内嵌视图 {nestedView.GetType().Name} 尚未认领节点，不能登记；" +
                    $"正确顺序：AttachVisualNode → ViewModel 赋值 → ViewDidLoad → AttachNestedView。");

            if (_nestedViews.Any(e => ReferenceEquals(e, nestedView)))
                return false;

            _nestedViews.Add(nestedView);
            return true;
        }

        public bool RemoveNestedView(IMvxNestedEngineView nestedView)
        {
            if (nestedView == null) throw new ArgumentNullException(nameof(nestedView));
            if (!_nestedViews.Remove(nestedView)) 
                return false;

            nestedView.ViewDidDispose();
            nestedView.DisposeVisualNode();
            return true;
        }
        
        private readonly List<IDisposable> _trackedDisposables = new();

        public void TrackDisposable(IDisposable disposable)
        {
            if (disposable == null) throw new ArgumentNullException(nameof(disposable));

            if (_disposed)                 // 已销毁：立刻释放，别静默囤着（否则就是泄漏）
            {
                disposable.Dispose();
                return;
            }

            _trackedDisposables.Add(disposable);
        }
        
        
        protected T Require<T>(string key) where T : class
            => VisualNode?.GetVariable<T>(key)
               ?? throw new MvxException(
                   $"{GetType().Name} 缺少变量 '{key}'（需要 {typeof(T).Name}）");
    }
    
    public class MvxEngineView<TViewModel> : MvxEngineView, IMvxEngineView<TViewModel>
        where TViewModel : MvxEngineViewModel
    {
        public new TViewModel? ViewModel
        {
            get => base.ViewModel as TViewModel; 
            set => base.ViewModel = value;
        }
        
        public MvxFluentBindingDescriptionSet<IMvxEngineView<TViewModel>, TViewModel> CreateBindingSet()
        {
            return this.CreateBindingSet<IMvxEngineView<TViewModel>, TViewModel>();
        }
        protected override void OnViewDidLoad()
        {
            base.OnViewDidLoad();
            var viewModel = ViewModel ?? throw new MvxException($"View {GetType().Name} 的 ViewModel 未赋值");
            viewModel.PropertyChanged += OnPropertyChanged;
            using (var raw = this.CreateBindingSet<IMvxEngineView<TViewModel>, TViewModel>())
            {
                var viewBindingSet = new MvxViewBindingSet<TViewModel>(this, raw);
                OnBindProcess(viewBindingSet);     // 子节点绑定仍然走这里
            }
        } 
        
        protected virtual void OnBindProcess(MvxViewBindingSet<TViewModel> setter)
        {
                        
        }

        protected override void OnViewDidDispose()
        {
            if (ViewModel is { } vm)                          // ← 不抛，静默跳过
                vm.PropertyChanged -= OnPropertyChanged;
            base.OnViewDidDispose();
        }

        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MvxEngineViewModel.Visibility))
                ApplyRootVisibility();
        }
    }
}