#nullable enable
using System;

namespace MvvmCross.Plugin.Interactions
{
    public static class MvxInteractionDefaults
    {
        public static string AlertOkText { get; set; } = "OK";
        public static string ConfirmOkText { get; set; } = "OK";
        public static string ConfirmCancelText { get; set; } = "Cancel";
        public static string PromptOkText { get; set; } = "OK";
        public static string PromptCancelText { get; set; } = "Cancel";
        public static string ActionSheetCancelText { get; set; } = "Cancel";
        public static string ProgressTitle { get; set; } = "Loading...";
        public static string ProgressCancelText { get; set; } = "Cancel";
        public static TimeSpan ToastDuration { get; set; } = TimeSpan.FromSeconds(2.5);
        
        public static float ToastBackgroundAlpha { get; set; } = 0.8f;
    }
}