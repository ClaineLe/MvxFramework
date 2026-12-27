#nullable enable
namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxPromptConfig
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Text { get; set; }
        public string? Placeholder { get; set; }
        public string? OkText { get; set; }
        public string? CancelText { get; set; }
        public int? MaxLength { get; set; }
        public MvxInputType InputType { get; set; } = MvxInputType.Default;
    }
}