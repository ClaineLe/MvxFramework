#nullable enable
using System;
using System.Collections.Generic;
using MvvmCross.ViewModels;

namespace MvxCross.Views
{
    /// <summary>
    /// 视图栈的<b>只读面</b>：业务侧与宿主视图只应看到这一层。
    /// <para>编排（Push / Pop / PopTo / Remove / PromoteToTop / Clear / PopToRoot）在
    /// <c>IMvxEngineStackOperations</c> 里，属引擎内部契约，不对外暴露 ——
    /// 业务走 <c>IMvxNavigationService</c> 或 presentation hint。</para>
    /// </summary>
    public interface IMvxEngineViewStack
    {
        /// <summary>前台（栈顶）视图；空栈为 null。</summary>
        IMvxEngineView? CurrentView { get; }

        /// <summary>当前栈内视图，自底向上。</summary>
        IReadOnlyList<IMvxEngineView> Views { get; }

        IMvxEngineView? FindView(IMvxViewModel viewModel);
        IMvxEngineView? FindView(Type viewType);

        /// <summary>按复用键查找；同键多份时返回最上层（最近压入）的一份（≈ MVX FindFragmentByTag）。</summary>
        IMvxEngineView? FindViewByKey(string reuseKey);

        /// <summary>前台（<see cref="CurrentView"/>）变化通知。
        /// <para>任何途径引起的变化都会触发（压/弹/移除/收敛/清空），供页签栏等 UI 同步选中态。
        /// 处理器会在编排过程中同步执行，<b>不要在处理器里再做导航</b>。</para></summary>
        event EventHandler<IMvxEngineView?>? CurrentViewChanged;
    }
}