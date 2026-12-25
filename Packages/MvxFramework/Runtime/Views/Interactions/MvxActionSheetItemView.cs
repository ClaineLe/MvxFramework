#nullable enable
using MvvmCross.Plugin.Interactions.ViewModels;
using MvxCross.Views;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.Views.Components;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Interactions
{
    public sealed class MvxActionSheetItemView : MvxListItemView<MvxActionSheetItemViewModel>
    {
        protected override void OnBindProcess(MvxViewBindingSet<MvxActionSheetItemViewModel> setter)
        {
            base.OnBindProcess(setter);

            if(ViewModel == null)
                return;

            setter.Bind<MvxText>("ItemText").To(v => v.Text);
            setter.Bind<MvxButton>("ItemButton").To(v => v.ClickCommand);

            if (!ViewModel.IsDestructive) 
                return;

            if (Require<Graphic>("DestructiveColorSource") is { } source)
                Require<MvxText>("ItemText").color = source.color;
        }
    }
}