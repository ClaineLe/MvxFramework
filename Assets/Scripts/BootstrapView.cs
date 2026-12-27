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

        private void OnClickConfirm()
        {
            _onAction?.Invoke(true);
            _onAction = null;
            DialogPanel.SetActive(false);
        }

        private void OnClickCancel()
        {
            _onAction?.Invoke(false);
            _onAction = null;
            DialogPanel.SetActive(false);
        }


        public void SetContent(string content)
        {
            this.TxtContent.text = content;
            Debug.Log($"[Mvx] 标题：{content}，进度：{SliderProgress.value:00.00%}，任务：{TxtProgress.text}");
        }

        public void SetProgress(float progress, string content)
        {
            SliderProgress.value = progress;
            TxtProgress.text = content;
            Debug.Log($"[Mvx] 标题：{content}，进度：{SliderProgress.value:00.00%}，任务：{TxtProgress.text}");
        }

        public void ShowConfirm(string title, string message, string confirmText, string? cancelText, Action<bool> onConfirm)
        {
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
            Destroy(gameObject);
        }
    }
}
