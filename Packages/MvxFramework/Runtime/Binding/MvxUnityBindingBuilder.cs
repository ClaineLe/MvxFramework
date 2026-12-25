#nullable enable
using System;
using MvvmCross.Binding;
using MvvmCross.Binding.BindingContext;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Binding
{
    public class MvxUnityBindingBuilder : MvxBindingBuilder
    {
        private readonly Action<IMvxBindingNameRegistry>? _fillBindingNames;

        public MvxUnityBindingBuilder(
            Action<IMvxBindingNameRegistry>? fillBindingNames = null)
        {
            _fillBindingNames = fillBindingNames;
        }

        protected override void FillDefaultBindingNames(IMvxBindingNameRegistry registry)
        {
            base.FillDefaultBindingNames(registry);

            registry.AddOrOverwrite(typeof(MvxButton), MvxUnityPropertyBinding.MvxButton_Command);
            registry.AddOrOverwrite(typeof(MvxText), MvxUnityPropertyBinding.MvxText_Text);
            registry.AddOrOverwrite(typeof(MvxImage), MvxUnityPropertyBinding.MvxImage_SpriteName);
            registry.AddOrOverwrite(typeof(Slider), MvxUnityPropertyBinding.Slider_Value);
            registry.AddOrOverwrite(typeof(GameObject), MvxUnityPropertyBinding.GameObject_ActiveSelf);

            _fillBindingNames?.Invoke(registry);
        }
    }
}