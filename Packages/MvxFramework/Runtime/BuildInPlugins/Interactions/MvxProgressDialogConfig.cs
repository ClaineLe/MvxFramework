#nullable enable
namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxProgressDialogConfig
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public int? PercentComplete { get; set; }
        public bool AutoShow { get; set; } = true;
        public bool Cancellable { get; set; }
        public string? CancelText { get; set; }
    }
}