#nullable enable
using System;
using MvvmCross.Exceptions;
using MvvmCross.UI;
using MvxCross.Presenters.Attributes;
using MvxCross.Views;
using MvxFramework.Runtime.ViewModels;

namespace MvvmCross.Plugin.Interactions.Views
{
    public abstract class MvxDialogView<TViewModel> : MvxEngineView<TViewModel>
        where TViewModel : MvxEngineViewModel
    {
        protected virtual bool RequiresModal => true;

        protected sealed override void OnViewDidLoad()
        {
            ValidatePresentation();
            base.OnViewDidLoad();
        }

        protected void SetRowVisible(string rowKey, bool visible)
        {
            if (Require<IMvxVisualNode>(rowKey) is not { } row)
                return;

            row.Visibility = visible ? MvxVisibility.Visible : MvxVisibility.Collapsed;
        }

        private void ValidatePresentation()
        {
            var attr = (MvxEngineRootPresentationAttribute?)Attribute
                .GetCustomAttribute(GetType(), typeof(MvxEngineRootPresentationAttribute));

            if (attr == null)
                throw new MvxException($"{GetType().Name} 未标 MvxEngineRootPresentation");

            if (attr.Closeable)
                throw new MvxException($"{GetType().Name} 不允许 Closeable = true：遮罩点击不能产生结果");

            if (attr.ReplacePrevious)
                throw new MvxException($"{GetType().Name} 不允许 ReplacePrevious = true：Interactions 要求栈式（FILO），新框应压在旧框之上");

            if (RequiresModal && !attr.Modal)
                throw new MvxException($"{GetType().Name} 必须 Modal = true，否则点击会穿透到下层");
        }
    }
}