using System;

namespace MvxFramework.Runtime.Hosting.Bootstrap
{
#nullable enable 
    public interface IMvxBootstrapView : IDisposable
    {
        void SetContent(string content);
        void SetProgress(float progress, string content);
        void ShowConfirm(string title, string message, string confirmText, string? cancelText, Action<bool> onConfirm);
    }
}