using System;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Views.Components;
using UnityEngine;
namespace MvxGame.Scripts
{
#nullable enable
    public class BootstrapView : MonoBehaviour, IMvxBootstrapView
    {
        public GameObject DialogPanel;
        public MvxText TxtConfirmTitle;
        public MvxText TxtConfirmMessage;
        public MvxText TxtConfirmBtnLabel;
        public MvxText TxtCancelBtnLabel;
        
        public MvxText TxtContent;
        public MvxText TxtProgress;
        public MvxSlider SliderProgress;
        public MvxButton BtnConfirm;
        public MvxButton BtnCancel;

        private Action<bool>? _onAction;
        private bool _disposed;

        private void Awake()
        {
            DialogPanel.SetActive(false);
        }

        private void OnEnable()
        {
            this.BtnConfirm.onClick.AddListener(OnClickConfirm);
            this.BtnCancel.onClick.AddListener(OnClickCancel);
        }

        private void OnDisable()
        {
            this.BtnConfirm.onClick.RemoveListener(OnClickConfirm);
            this.BtnCancel.onClick.RemoveListener(OnClickCancel);
        }

        private void OnClickConfirm() => CompleteDialog(true);
        private void OnClickCancel() => CompleteDialog(false);

        private void CompleteDialog(bool result)
        {
            var callback = _onAction;
            _onAction = null;
            if (DialogPanel != null)
                DialogPanel.SetActive(false);
            callback?.Invoke(result);
        }

        public void SetContent(string content)
        {
            this.TxtContent.text = content;
        }

        public void SetProgress(float progress, string content)
        {
            SliderProgress.value = progress;
            TxtProgress.text = content;
        }

        public void ShowConfirm(string title, string message, string confirmText, string? cancelText, Action<bool> onConfirm)
        {
            if (_disposed)
            {
                onConfirm(false);
                return;
            }
            
            DialogPanel.SetActive(true);
            this.TxtConfirmTitle.text = title;
            this.TxtConfirmMessage.text = message;
            this.TxtConfirmBtnLabel.text = confirmText;
            
            var hasCancel = !string.IsNullOrEmpty(cancelText);
            this.BtnCancel.gameObject.SetActive(hasCancel);
            if (hasCancel) 
                this.TxtCancelBtnLabel.text = cancelText!;
            
            _onAction = onConfirm;
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;

            var pending = _onAction;
            _onAction = null;
            pending?.Invoke(false);

            if (gameObject != null)
                Destroy(gameObject);
        }
        
        private void OnDestroy()
        {
            _disposed = true;
            var pending = _onAction;
            _onAction = null;
            pending?.Invoke(false);
        }
    }
}
