#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Plugin.Interactions;
using MvvmCross.Plugin.Interactions.ViewModels;
using MvvmCross.Plugin.Interactions.Views;
using MvxCross.EngineAssets;
using MvxCross.Presenters.Attributes;
using MvxCross.Views;
using MvxFramework.Runtime.Asynchronous;
using MvxFramework.Runtime.Binding;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Interactions
{
    [MvxEngineResource("Toast")]
    [MvxEngineRootPresentation(MvxInteractionLayers.Toast, Modal = false, Overlay = true)]
    public sealed class MvxToastDialogView : MvxDialogView<MvxToastDialogViewModel>
    {
        protected override bool RequiresModal => false;

        protected override void OnBindProcess(MvxViewBindingSet<MvxToastDialogViewModel> setter)
        {
            base.OnBindProcess(setter);

            var vm = ViewModel!;

            setter.Bind<MvxText>("MessageText").For(v => v.text).To(v => v.Message);

            if (Require<MvxImage>("Background") is { } background)
                background.color = new Color(background.color.r, background.color.g, background.color.b, vm.BackgroundAlpha);
            
            ApplyPosition(vm.Position);
        }

        private CancellationTokenSource? _autoDismissCts;
        protected override Task OnViewWillAppear()
        {
            var vm = ViewModel;
            if (vm == null) return base.OnViewWillAppear();

            _autoDismissCts = new CancellationTokenSource();
            _ = AutoDismissAsync(vm, _autoDismissCts.Token);
            return base.OnViewWillAppear();
        }

        private async Task AutoDismissAsync(MvxToastDialogViewModel vm, CancellationToken ct)
        {
            try
            {
                await MvxAwaitable.Delay(vm.Duration, ct);
                vm.DismissCommand.Execute();
            }
            catch (OperationCanceledException) { /* 视图已关闭，正常路径 */ }
            catch (Exception ex) { Debug.LogException(ex); }
        }

        protected override void OnViewDidDispose()
        {
            _autoDismissCts?.Cancel();
            _autoDismissCts?.Dispose();
            _autoDismissCts = null;
            base.OnViewDidDispose();
        }
        private void ApplyPosition(MvxToastPosition? position)
        {
            if (Require<IMvxVisualNode>("Content") is not MvxUnityVisualNode content)
                return;

            if (content.transform is not RectTransform rect) return;

            var anchorY = position switch
            {
                MvxToastPosition.Top    => 0.75f,
                MvxToastPosition.Bottom => 0.25f,
                _                       => 0.5f,
            };

            rect.anchorMin = new Vector2(0.5f, anchorY);
            rect.anchorMax = new Vector2(0.5f, anchorY);
            rect.anchoredPosition = Vector2.zero;
        }
    }
}
