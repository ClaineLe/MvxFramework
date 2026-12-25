#nullable enable
using System;
using System.Threading;

namespace MvvmCross.Plugin.Interactions
{
    public interface IMvxProgressDialog : IDisposable
    {
        string? Title { get; set; }
        string? Message { get; set; }
        int? PercentComplete { get; set; }
        bool IsIndeterminate { get; }
        bool IsShowing { get; }
        bool IsCancelled { get; }
        CancellationToken CancellationToken { get; }

        void Show();
        void Hide();
    }
}