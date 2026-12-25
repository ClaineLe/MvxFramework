#nullable enable
using System.Threading.Tasks;

namespace MvxCross.Views
{
    /// <summary>
    /// 视图栈的<b>编排</b>契约 —— 引擎内部专用，不对业务公开。
    /// <para>业务只能通过 <see cref="IMvxEngineViewStack"/> 的只读面观察；任何编排都必须经
    /// presenter / <c>IMvxNavigationService</c>，否则会跳过
    /// <c>MvxEngineViewPresenter.DestroyRemovedAsync</c>，导致视图与绑定泄漏、导航事件缺失。</para>
    /// <para>由 <c>MvxEngineViewStack</c> <b>显式实现</b>，因此即使向下转型到具体类型也调不到。</para>
    /// </summary>
    internal interface IMvxEngineStackOperations
    {
        Task<MvxViewChangedResult> PushAsync(IMvxEngineView view, MvxEnginePushIntent intent);
        Task<MvxViewChangedResult> PopAsync();
        Task<MvxViewChangedResult> PopToAsync(IMvxEngineView view);
        Task<MvxViewChangedResult> RemoveAsync(IMvxEngineView view);
        Task<bool> PromoteToTopAsync(IMvxEngineView view);
        Task<MvxViewChangedResult> ClearAsync();
        Task<MvxViewChangedResult> PopToRootAsync();
    }
}