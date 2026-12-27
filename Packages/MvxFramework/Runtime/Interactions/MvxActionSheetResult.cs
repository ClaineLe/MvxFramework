#nullable enable
namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxActionSheetResult
    {
        public bool IsCancel { get; set; }
        public string? Id { get; set; }
        public int Index { get; set; }
        public bool IsDestructive { get; set; }
        public string? Text { get; set; }
    }
}