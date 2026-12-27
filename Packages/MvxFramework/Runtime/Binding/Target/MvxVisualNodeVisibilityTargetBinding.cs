using System;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using MvvmCross.UI;
using MvxCross.Views;
using MvxFramework.Runtime.Views;

namespace MvxFramework.Runtime.Binding.Target
{
    #nullable enable
    public sealed class MvxVisualNodeVisibilityTargetBinding : MvxTargetBinding
    {
        private readonly IMvxVisualNode _node;

        public MvxVisualNodeVisibilityTargetBinding(IMvxVisualNode node) : base(node)
            => _node = node ?? throw new ArgumentNullException(nameof(node));

        public override Type TargetValueType => typeof(MvxVisibility);
        public override MvxBindingMode DefaultMode => MvxBindingMode.OneWay;

        public override void SetValue(object? value)
        {
            switch (value)
            {
                case MvxVisibility.Visible:   _node.SetVisible(); break;
                case MvxVisibility.Hidden:    _node.SetInvisible(hidden: true); break;   // 占位隐藏
                case MvxVisibility.Collapsed: _node.SetInvisible(hidden: false); break;  // 不占位
            }
        }
    }

}