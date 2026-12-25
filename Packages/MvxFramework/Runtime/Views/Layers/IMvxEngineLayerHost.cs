#nullable enable
using System.Collections.Generic;

namespace MvxCross.Views
{
    /// <summary>
    /// 顶层 UI 层的注册表与工厂。
    /// 只管"带（band）"；视图内的槽由宿主 View 自己承载，不在这里创建。
    /// </summary>
    public interface IMvxEngineLayerHost
    {
        /// <summary>已声明的层定义，按 SortingOrder 升序。</summary>
        IReadOnlyList<MvxEngineLayerDefinition> Layers { get; }

        /// <summary>取层（懒创建 + 缓存）。未注册则抛。</summary>
        IMvxEngineLayer Get(string layerName);

        /// <summary>取默认层（承接未标注 attribute 的 View）。</summary>
        IMvxEngineLayer GetDefault();

        /// <summary>预创建所有已声明的层。</summary>
        void EnsureAll();
    }
}