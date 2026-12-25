#nullable enable
using System;
using System.Windows.Input;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding.Target
{
    /// <summary>
    /// 把 ICommand 桥接到 UnityEngine.UI.Button.onClick(UnityEvent)。
    /// 对标 Android 的 MvxViewClickBinding —— Unity 的 onClick
    /// 既不是 CLR 事件（MvxEventNameTargetBinding 要 EventInfo，套不上），
    /// 也不是 ICommand 属性（通用 PropertyInfo 绑定会类型不匹配）。
    /// 显式订阅 UnityEvent，零反射，IL2CPP/小游戏友好。
    /// </summary>
    public sealed class MvxButtonTargetBinding : MvxTargetBinding
    {
        private readonly Button _button;
        private ICommand? _command;

        public MvxButtonTargetBinding(Button button) : base(button)
        {
            _button = button ?? throw new ArgumentNullException(nameof(button));
            _button.onClick.AddListener(OnClick);
        }

        public override Type TargetValueType => typeof(ICommand);
        public override MvxBindingMode DefaultMode => MvxBindingMode.OneWay;

        public override void SetValue(object? value) => _command = value as ICommand;

        private void OnClick()
        {
            if (_command?.CanExecute(null) == true)
                _command.Execute(null);
        }

        protected override void Dispose(bool isDisposing)
        {
            if (isDisposing && _button != null)
                _button.onClick.RemoveListener(OnClick);

            _command = null;
            base.Dispose(isDisposing);
        }
    }
}