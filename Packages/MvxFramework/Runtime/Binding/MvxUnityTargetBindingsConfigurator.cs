#nullable enable
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target.Construction;
using MvxCross.Views;
using MvxFramework.Runtime.Binding.Target;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding
{
    /// <summary>
    /// 贴合 MvvmCross 11.0 的 IConfigureMvxTargetBindings 设计：
    /// 通过 DI 注册 target binding 工厂，替代重写 MvxUnityBindingBuilder.FillTargetFactories。
    /// </summary>
    public sealed class MvxUnityTargetBindingsConfigurator : IConfigureMvxTargetBindings
    {
        public void Register(IMvxTargetBindingFactoryRegistry registry)
        {
            registry.RegisterCustomBindingFactory<GameObject>(
                MvxUnityPropertyBinding.GameObject_ActiveSelf,
                go => new MvxGameObjectActiveTargetBinding(go));

            registry.RegisterCustomBindingFactory<MvxButton>(
                MvxUnityPropertyBinding.MvxButton_Command,
                button => new MvxButtonTargetBinding(button));

            registry.RegisterCustomBindingFactory<MvxImage>(
                MvxUnityPropertyBinding.MvxImage_SpriteName,
                image => new MvxImageSpriteTargetBinding(image));
            
            registry.RegisterCustomBindingFactory<IMvxVisualNode>(
                MvxUnityPropertyBinding.MvxVisualNode_Visibility,
                node => new MvxVisualNodeVisibilityTargetBinding(node));
            
            registry.RegisterCustomBindingFactory<Graphic>(
                MvxUnityPropertyBinding.Graphic_Alpha,
                graphic => new MvxGraphicAlphaTargetBinding(graphic));
        }
    }
}