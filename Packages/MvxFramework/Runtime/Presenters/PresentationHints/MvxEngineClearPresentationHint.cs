#nullable enable
using MvvmCross.ViewModels;

namespace MvxCross.Presenters.Hints
{
    /// <summary>
    /// 清空容器：把目标层里现有的视图全部移除（由 presenter 负责销毁）。
    /// 用于「换根」、关闭某层所有弹窗等场景。
    /// </summary>
    public class MvxEngineClearPresentationHint : MvxPresentationHint
    {
        /// <summary>目标层名；null = 所有已声明的层。</summary>
        public string? LayerName { get; }

        public MvxEngineClearPresentationHint(string? layerName = null, MvxBundle? body = null)
            : base(body)
            => LayerName = layerName;
    }
}