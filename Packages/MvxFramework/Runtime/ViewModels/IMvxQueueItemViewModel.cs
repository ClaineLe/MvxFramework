#nullable enable
using System.Threading.Tasks;
using MvvmCross.ViewModels;

namespace MvxFramework.Runtime.ViewModels
{
    /// <summary>
    /// 队列条目最小契约。只描述"能否排队"，不描述"长什么样"。
    /// 广告条目、线索条目各自实现，互不继承。
    /// </summary>
    public interface IMvxQueueItemViewModel : IMvxViewModel
    {
        /// <summary>本条展示完成（玩家确认 / 自动计时 / 动画结束）。</summary>
        Task Completion { get; }

        /// <summary>是否为当前展示的那一条。</summary>
        bool IsCurrent { get; }

        /// <summary>由队列驱动切换当前条；条目内部负责通知界面。</summary>
        void SetCurrent(bool isCurrent);
    }
}