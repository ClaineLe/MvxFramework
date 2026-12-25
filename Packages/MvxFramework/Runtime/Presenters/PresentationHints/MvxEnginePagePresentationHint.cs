#nullable enable
using System;
using MvvmCross.ViewModels;

namespace MvxCross.Presenters.Hints
{
    /// <summary>切换到指定页签页面（≈ MvvmCross MvxPagePresentationHint）。
    /// <para>页面已在容器中 → 只置顶，不重建 ViewModel、不重复加载；
    /// 尚未呈现过 → 走正常呈现。这样"来回切页签"不会丢状态、不会重复实例化。</para></summary>
    public class MvxEnginePagePresentationHint : MvxPresentationHint
    {
        public MvxEnginePagePresentationHint(Type viewModelType)
            => ViewModelType = viewModelType ?? throw new ArgumentNullException(nameof(viewModelType));

        public Type ViewModelType { get; }
    }
}