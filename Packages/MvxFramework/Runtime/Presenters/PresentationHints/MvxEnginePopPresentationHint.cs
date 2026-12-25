#nullable enable
using System;
using MvvmCross.ViewModels;

namespace MvxCross.Presenters.Hints
{
    /// <summary>弹到指定页面，其上全部移除（≈ MvvmCross MvxPopPresentationHint）。</summary>
    public class MvxEnginePopPresentationHint : MvxPresentationHint
    {
        public MvxEnginePopPresentationHint(Type viewModelToPopTo)
            => ViewModelToPopTo = viewModelToPopTo ?? throw new ArgumentNullException(nameof(viewModelToPopTo));

        public Type ViewModelToPopTo { get; }
    }
}