using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding
{
    /// <summary>Unity 绑定名常量。对标 MvxAndroidPropertyBinding / MvxIosPropertyBinding。</summary>
    internal static class MvxUnityPropertyBinding
    {
        // UnityEvent 类 —— 需要自定义 TargetBinding 桥接
        public const string MvxButton_Command = nameof(MvxButton.Command);
        public const string MvxText_Text = nameof(MvxText.text);
        public const string MvxImage_SpriteName = nameof(MvxImage.SpriteName);
        
        public const string GameObject_ActiveSelf = nameof(GameObject.activeSelf);
        public const string Toggle_OnValueChanged = nameof(Toggle.onValueChanged);
        public const string Slider_OnValueChanged = nameof(Slider.onValueChanged);
        public const string InputField_OnEndEdit  = nameof(InputField.onEndEdit);

        // 真·属性 —— 走通用 PropertyInfo 绑定即可，这里只登记默认名
        public const string Slider_Value          = nameof(Slider.value);
        
        public const string MvxVisualNode_Visibility = "Visibility";   // 或 VisualNode_Visibility

        public const string Graphic_Alpha = "alpha";

    }
}