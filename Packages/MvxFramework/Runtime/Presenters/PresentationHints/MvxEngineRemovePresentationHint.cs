#nullable enable
using System;
using MvvmCross.ViewModels;

namespace MvxCross.Presenters.Hints
{
    /// <summary>从栈中任意位置移除指定页面（≈ MvvmCross MvxRemovePresentationHint）。</summary>
    public class MvxEngineRemovePresentationHint : MvxPresentationHint
    {
        public MvxEngineRemovePresentationHint(Type viewModelType)
            => ViewModelType = viewModelType ?? throw new ArgumentNullException(nameof(viewModelType));

        public Type ViewModelType { get; }
    }
}