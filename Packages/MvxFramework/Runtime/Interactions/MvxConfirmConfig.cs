#nullable enable
namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxConfirmConfig
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? OkText { get; set; }
        public string? CancelText { get; set; }
    }
}