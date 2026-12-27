#nullable enable
using System;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding.Target
{
    public sealed class MvxGraphicAlphaTargetBinding : MvxTargetBinding
    {
        private readonly Graphic _graphic;

        public MvxGraphicAlphaTargetBinding(Graphic graphic) : base(graphic)
            => _graphic = graphic ?? throw new ArgumentNullException(nameof(graphic));

        public override Type TargetValueType => typeof(float);
        public override MvxBindingMode DefaultMode => MvxBindingMode.OneWay;

        public override void SetValue(object? value)
        {
            if (value is not float alpha) return;

            var color = _graphic.color;
            color.a = Mathf.Clamp01(alpha);
            _graphic.color = color;
        }
    }
}