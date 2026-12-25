#nullable enable
using System;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using UnityEngine;

namespace MvxFramework.Runtime.Binding.Target
{
    /// <summary>
    /// bool ↔ GameObject.SetActive。对标 Android 的 MvxViewVisibleBinding。
    /// GameObject 没有可写的 active 属性（activeSelf 只读），通用属性绑定用不了。
    /// </summary>
    public sealed class MvxGameObjectActiveTargetBinding : MvxTargetBinding
    {
        private readonly GameObject _target;

        public MvxGameObjectActiveTargetBinding(GameObject target) : base(target)
            => _target = target ?? throw new ArgumentNullException(nameof(target));

        public override Type TargetValueType => typeof(bool);
        public override MvxBindingMode DefaultMode => MvxBindingMode.OneWay;

        public override void SetValue(object? value)
        {
            if (_target != null)
                _target.SetActive(value is true);
        }
    }
}