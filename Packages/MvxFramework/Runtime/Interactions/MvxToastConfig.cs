#nullable enable
using System;

namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxToastConfig
    {
        public MvxToastConfig(string message) => Message = message;

        public string Message { get; }
        public TimeSpan? Duration { get; set; }
        public MvxToastPosition? Position { get; set; }
        public float? BackgroundAlpha { get; set; }
        public string? Icon { get; set; }
    }
}