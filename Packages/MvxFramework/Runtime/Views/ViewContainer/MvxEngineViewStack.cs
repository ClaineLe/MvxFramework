#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.Logging;
using MvvmCross.UI;
using MvvmCross.ViewModels;

namespace MvxCross.Views
{
    /// <summary>
    /// 视图栈：后进先出，前台 = 栈顶。
    /// <para>可见性不变量：栈顶可见；下层仅当"上一层标记了叠加且上一层可见"时保持可见。
    /// 每次编排后由 <see cref="ReconcileAsync"/> 收敛，不回看历史决策。</para>
    /// <para>z 序：同层 = 压栈顺序（BringToFront / SetAsLastSibling），跨层 = MvxEngineLayerDefinition.SortingOrder。</para>
    /// </summary>
    public class MvxEngineViewStack : IMvxEngineViewStack, IMvxEngineStackOperations, IDisposable
    {
        private class ViewEntry
        {
            public Type ViewType = null!;
            public IMvxEngineView EngineView = null!;
            /// <summary>压栈时是否叠加（保留下层可见）。</summary>
            public bool Overlay;
            /// <summary>复用身份键：压栈时解析后<b>固定</b>，复用（PromoteToTopAsync）不改写它。</summary>
            public string ReuseKey = string.Empty;
            /// <summary>运行时真实显示状态，用于收敛时只翻转差异。</summary>
            public bool IsShown;
        }

        private ILogger? _logger;
        private readonly List<ViewEntry> _viewEntries = new();
        private bool _reconciling;
        private bool _reconcileRequested;

        public IReadOnlyList<IMvxEngineView> Views => _viewEntries.Select(e => e.EngineView).ToList();

        public IMvxVisualNode VisualRoot { get; }

        public MvxEngineViewStack(IMvxVisualNode root)
        {
            _logger = MvxLogHost.GetLog(this.GetType().Name);
            VisualRoot = root ?? throw new ArgumentNullException(nameof(root));
        }

        public IMvxEngineView? CurrentView => _viewEntries.Count > 0 ? _viewEntries[^1].EngineView : null;

        // ─────────────── 编排：显式实现，只对引擎内部可见 ───────────────

        async Task<MvxViewChangedResult> IMvxEngineStackOperations.PushAsync(IMvxEngineView view, MvxEnginePushIntent intent)
        {
            if (view == null)
                throw new ArgumentNullException(nameof(view));

            var viewType = view.GetType();

            var entry = new ViewEntry
            {
                EngineView = view,
                ViewType = viewType,
                Overlay = intent.Overlay,
                ReuseKey = intent.ReuseKey,
            };

            var prev = _viewEntries.Count > 0 ? _viewEntries[^1] : null;

            Attach(entry);
            _viewEntries.Add(entry);

            IReadOnlyList<IMvxEngineView>? removed = null;

            if (intent.ReplacePrevious && prev != null)
            {
                _viewEntries.Remove(prev);
                await HideAsync(prev);
                removed = new[] { prev.EngineView };
            }

            await ReconcileAsync();

            return new MvxViewChangedResult { Removed = removed };
        }

        async Task<MvxViewChangedResult> IMvxEngineStackOperations.PopAsync()
        {
            if (_viewEntries.Count == 0)
                return MvxViewChangedResult.None;

            var top = _viewEntries[^1];
            _viewEntries.RemoveAt(_viewEntries.Count - 1);

            await HideAsync(top);
            await ReconcileAsync();     // 新栈顶自动恢复 —— 原 P1 bug 在此消除

            return new MvxViewChangedResult { Removed = new[] { top.EngineView } };
        }

        async Task<MvxViewChangedResult> IMvxEngineStackOperations.ClearAsync()
        {
            if (_viewEntries.Count == 0)
                return MvxViewChangedResult.None;

            // ToArray：视图的 OnViewWillDisappear 里可能触发业务导航，避免遍历中被改集合
            foreach (var entry in _viewEntries.ToArray())
                await HideAsync(entry);      // 已隐藏的不再重复退场 —— 原 P4 重复回调在此消除

            var result = Clear();
            RaiseCurrentChangedIfNeeded();          // 清空后前台变为 null
            return result;
        }

        /// <summary>从栈中任意位置移除（≈ MvvmCross MvxRemovePresentationHint）。</summary>
        async Task<MvxViewChangedResult> IMvxEngineStackOperations.RemoveAsync(IMvxEngineView view)
        {
            var index = _viewEntries.FindIndex(e => ReferenceEquals(e.EngineView, view));
            if (index < 0)
                return MvxViewChangedResult.None;

            var entry = _viewEntries[index];
            _viewEntries.RemoveAt(index);

            await HideAsync(entry);
            await ReconcileAsync();

            return new MvxViewChangedResult { Removed = new[] { entry.EngineView } };
        }

        /// <summary>弹到指定视图（其上全部移除，目标保留；≈ MvvmCross MvxPopPresentationHint）。</summary>
        async Task<MvxViewChangedResult> IMvxEngineStackOperations.PopToAsync(IMvxEngineView view)
        {
            var index = _viewEntries.FindIndex(e => ReferenceEquals(e.EngineView, view));
            if (index < 0 || index == _viewEntries.Count - 1)
                return MvxViewChangedResult.None;

            var removed = _viewEntries.Skip(index + 1).ToList();
            _viewEntries.RemoveRange(index + 1, removed.Count);

            foreach (var entry in removed)
                await HideAsync(entry);

            await ReconcileAsync();

            return new MvxViewChangedResult { Removed = removed.Select(e => e.EngineView).ToList() };
        }

        async Task<bool> IMvxEngineStackOperations.PromoteToTopAsync(IMvxEngineView view)
        {
            var index = _viewEntries.FindIndex(e => ReferenceEquals(e.EngineView, view));
            if (index < 0)
                return false;                        // 不在栈里 → 让调用方去新建

            if (index != _viewEntries.Count - 1)
            {
                var entry = _viewEntries[index];
                _viewEntries.RemoveAt(index);
                _viewEntries.Add(entry);
            }

            await ReconcileAsync();                  // 幂等：已在栈顶时是空操作
            return true;
        }

        /// <summary>弹到栈底，其上全部移除（≈ MvvmCross MvxPopToRootPresentationHint）。</summary>
        async Task<MvxViewChangedResult> IMvxEngineStackOperations.PopToRootAsync()
        {
            if (_viewEntries.Count <= 1)
                return MvxViewChangedResult.None;

            var removed = _viewEntries.Skip(1).ToList();
            _viewEntries.RemoveRange(1, removed.Count);

            foreach (var entry in removed)
                await HideAsync(entry);

            await ReconcileAsync();

            return new MvxViewChangedResult { Removed = removed.Select(e => e.EngineView).ToList() };
        }

        // ─────────────── 只读面 ───────────────

        public IMvxEngineView? FindView(IMvxViewModel viewModel)
        {
            foreach (var entry in _viewEntries)
                if (ReferenceEquals(entry.EngineView.ViewModel, viewModel))
                    return entry.EngineView;
            return null;
        }

        public IMvxEngineView? FindView(Type viewType)
        {
            foreach (var entry in _viewEntries)
                if (ReferenceEquals(entry.ViewType, viewType))
                    return entry.EngineView;
            return null;
        }

        /// <summary>按复用键查找；同键多份时返回最上层（最近压入）的一份（≈ MVX FindFragmentByTag）。</summary>
        public IMvxEngineView? FindViewByKey(string reuseKey)
        {
            if (string.IsNullOrEmpty(reuseKey))
                return null;

            // 自顶向下：同键多实例时取最近压入的那份
            for (var i = _viewEntries.Count - 1; i >= 0; i--)
            {
                if (string.Equals(_viewEntries[i].ReuseKey, reuseKey, StringComparison.Ordinal))
                    return _viewEntries[i].EngineView;
            }

            return null;
        }

        // ─────────────── 内部实现 ───────────────

        private MvxViewChangedResult Clear()
        {
            if (_viewEntries.Count == 0)
                return MvxViewChangedResult.None;

            // Views 每次访问都新建列表，所以这里拿到的是"清空前"的快照
            var result = new MvxViewChangedResult { Removed = Views };
            _viewEntries.Clear();
            return result;
        }

        /// <summary>
        /// 按不变量收敛：只在状态翻转时触发 appear/disappear（幂等）。
        /// 可重入：生命周期回调里再次操作栈时只登记请求，由正在进行的收敛循环统一处理。
        /// 单个视图的生命周期异常只记录日志，不影响栈状态和其他视图。
        /// </summary>
        private async Task ReconcileAsync()
        {
            _reconcileRequested = true;
            if (_reconciling)
                return;

            _reconciling = true;
            try
            {
                while (_reconcileRequested)
                {
                    _reconcileRequested = false;
                    await ReconcileOnceAsync();
                }
            }
            finally
            {
                _reconciling = false;
            }

            RaiseCurrentChangedIfNeeded();
        }

        private async Task ReconcileOnceAsync()
        {
            // 取快照：生命周期回调里再次操作栈不会破坏本次遍历。
            var entries = _viewEntries.ToArray();
            if (entries.Length == 0)
                return;

            var visible = DeriveVisibility(entries);

            // z 序是提交时同步收敛的不变量：可见节点按逻辑栈序依次置顶。
            // 每次收敛都修正，PromoteToTop/复用/移除后层级不会与栈顺序脱节。
            for (var i = 0; i < entries.Length; i++)
            {
                if (!visible[i]) continue;

                try
                {
                    entries[i].EngineView.VisualNode?.BringToFront();
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "调整视图层级失败：{View}", entries[i].EngineView.GetType().Name);
                }
            }

            for (var i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (entry.IsShown == visible[i])
                    continue;

                entry.IsShown = visible[i];
                try
                {
                    if (visible[i])
                        await entry.EngineView.ViewAppear();
                    else
                        await entry.EngineView.ViewDisappear();
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "视图生命周期执行失败：{View}（{Action}）",
                        entry.EngineView.GetType().Name, visible[i] ? "Appear" : "Disappear");
                }
            }
        }

        /// <summary>visible(top)=true；visible(i)=Overlay(i+1) &amp;&amp; visible(i+1)</summary>
        private static bool[] DeriveVisibility(IReadOnlyList<ViewEntry> entries)
        {
            var result = new bool[entries.Count];
            var show = true;

            for (var i = entries.Count - 1; i >= 0; i--)
            {
                result[i] = show;
                show = show && entries[i].Overlay;
            }

            return result;
        }

        private async Task HideAsync(ViewEntry entry)
        {
            if (!entry.IsShown)
                return;

            entry.IsShown = false;
            try
            {
                await entry.EngineView.ViewDisappear();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "视图隐藏生命周期执行失败：{View}", entry.EngineView.GetType().Name);
            }
        }

        private void Attach(ViewEntry entry)
        {
            var view = entry.EngineView;
            var node = view.VisualNode ?? throw new MvxException($"视图 {view.GetType().Name} 的 VisualNode 为空，无法加入容器");
            node.AttachTo(VisualRoot);
            node.Stretch();
            node.Visibility = MvxVisibility.Collapsed;
            node.BringToFront();
        }

        // ─────────────── 前台变化通知 ───────────────

        public event EventHandler<IMvxEngineView?>? CurrentViewChanged;

        private IMvxEngineView? _notifiedCurrent;

        /// <summary>前台真的变了才通知（幂等）。单个订阅者异常不影响其他订阅者和导航结果。</summary>
        private void RaiseCurrentChangedIfNeeded()
        {
            var current = CurrentView;
            if (ReferenceEquals(current, _notifiedCurrent))
                return;

            _notifiedCurrent = current;
            var handlers = CurrentViewChanged;
            if (handlers == null)
                return;

            foreach (var handler in handlers.GetInvocationList())
            {
                try
                {
                    ((EventHandler<IMvxEngineView?>)handler).Invoke(this, current);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "前台变化通知处理失败：{Current}", current?.GetType().Name);
                }
            }
        }

        public void Dispose()
        {  
            if (_viewEntries.Count == 0)
                return;

            // LIFO：与 ViewDidDispose 内部可释放队列的顺序保持一致
            for (var i = _viewEntries.Count - 1; i >= 0; i--)
            {
                var view = _viewEntries[i].EngineView;
                try
                {
                    view.ViewDidDispose();        // ★ 释放 TrackDisposable —— Toast 的 CTS 在这里被取消
                    view.DisposeVisualNode();     // ★ VisualNode 置空 + Destroy 节点
                }
                catch (Exception ex)
                {
                    // 单个视图销毁失败不阻断其余
                    MvxLogHost.GetLog<MvxEngineViewStack>()?.LogError(ex, "销毁视图失败：{View}", view.GetType().Name);
                }
            }

            _viewEntries.Clear();
            //RaiseCurrentChangedIfNeeded();
            _notifiedCurrent = null;    // 静默：拆卸期不通知订阅者
        }
    }
}
