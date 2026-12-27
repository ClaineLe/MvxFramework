#nullable enable
namespace MvvmCross.Plugin.Interactions
{
    public sealed class MvxActionSheetOption
    {
        public MvxActionSheetOption(string text, string? id = null, string? icon = null)
        {
            Text = text;
            Id = id;
            Icon = icon;
        }

        public string Text { get; }
        public string? Id { get; }
        public string? Icon { get; }
    }
}