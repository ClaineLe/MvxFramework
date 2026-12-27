using System;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using MvvmCross.UI;
using MvxCross.Views;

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
            if (value is MvxVisibility visibility)
                _node.Visibility = visibility;
        }
    }
}