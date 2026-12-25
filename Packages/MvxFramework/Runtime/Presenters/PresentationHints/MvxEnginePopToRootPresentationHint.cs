#nullable enable
using MvvmCross.ViewModels;

namespace MvxCross.Presenters.Hints
{
    /// <summary>弹到栈底（≈ MvvmCross MvxPopToRootPresentationHint）。
    /// <para>MVX 作用于"当前导航控制器"；本框架没有全局焦点概念，故默认作用于默认层，
    /// 可用 LayerName 显式指定。</para></summary>
    public class MvxEnginePopToRootPresentationHint : MvxPresentationHint
    {
        public MvxEnginePopToRootPresentationHint(string? layerName = null) => LayerName = layerName;

        public string? LayerName { get; }
    }
}