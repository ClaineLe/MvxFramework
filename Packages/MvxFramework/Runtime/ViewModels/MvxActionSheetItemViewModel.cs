#nullable enable
using MvxCross.ViewModels;

namespace MvvmCross.Plugin.Interactions.ViewModels
{
    public sealed class MvxActionSheetItemViewModel : MvxListItemViewModel
    {
        public override string? Identity => Id;
        
        public string Text { get; private set; } = string.Empty;
        public string? Id { get; private set; }
        public string? Icon { get; private set; }
        public bool IsDestructive { get; private set; }

        internal void Prepare(MvxActionSheetOption option, bool isDestructive)
        {
            Text = option.Text;
            Id = option.Id;
            Icon = option.Icon;
            IsDestructive = isDestructive;
        }
    }
}