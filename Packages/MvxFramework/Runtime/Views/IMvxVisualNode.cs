#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MvxCross.Views
{
    /// <summary>
    /// 引擎 UI 树上的一个节点，同时携带"表现"钩子。
    ///
    /// <para><b>结构</b>（主体职责）：父子关系、同层顺序、显隐、生命周期归属。</para>
    /// <para><b>表现</b>（可选）：出现 / 消失 —— 默认空实现，供动画、特效、过渡挂载。</para>
    ///
    /// <para>引擎层只声明"节点能做什么"，具体形态由平台决定：
    /// Unity 侧一个节点就是一个 GameObject，本接口由挂在它上面的组件实现。</para>
    /// </summary>
    public interface IMvxVisualNode : IDisposable
    {
        // ── 结构 ────────────────────────────────────────────────────────

        /// <summary>父节点。null = 未挂载（游离态）。</summary>
        IMvxVisualNode? Parent { get; }

        TComponent? GetVariable<TComponent>(string? bindingKey = null) where TComponent : class;
        (string bindingKey, TComponent component)[]? GetVariables<TComponent>() where TComponent : class;

        void SetNodeName(string nodeName);
        
        /// <summary>
        /// 挂到 <paramref name="parent"/> 下；传 null 表示从树上摘除。
        /// 会把缩放 / 旋转归位，但**不改锚点与尺寸** ——
        /// 需要铺满父容器时再调 <see cref="Stretch"/>。
        /// </summary>
        void AttachTo(IMvxVisualNode? parent);

        /// <summary>铺满父容器（锚点拉伸为 0..1、offset 归零）。</summary>
        void Stretch();

        /// <summary>在同层中置顶（决定同层 z 序）。</summary>
        void BringToFront();

        /// <summary>显隐。不改变结构，也不触发 <see cref="AppearAsync"/> / <see cref="DisappearAsync"/>。</summary>
        void SetVisible(bool visible);

        // ── 表现（可选，默认空实现）────────────────────────────────────

        /// <summary>开始出现。宿主在视图出现时调用。</summary>
        Task AppearAsync();

        /// <summary>开始消失。宿主在视图消失时调用。</summary>
        Task DisappearAsync();

        // ── 生命周期 ────────────────────────────────────────────────────
        // void Dispose() 来自 IDisposable：
        //   释放本节点（连带整棵子树）。Unity 侧 = Destroy 对应的 GameObject。
        //   必须幂等 —— 重复调用安全。
        IMvxVisualNode Clone();
    }
}
