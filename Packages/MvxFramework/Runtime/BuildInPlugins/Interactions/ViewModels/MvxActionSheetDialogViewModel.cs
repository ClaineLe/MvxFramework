#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Navigation;
using MvvmCross.Presenters.Attributes;
using MvvmCross.ViewModels;
using MvxCross.Presenters.Attributes;
using MvxCross.ViewModels;

namespace MvvmCross.Plugin.Interactions.ViewModels
{
    public sealed class MvxActionSheetDialogViewModel
        : MvxDialogViewModelBase<MvxActionSheetResult>, IMvxListHost
    {
        private readonly List<MvxActionSheetItemViewModel> _items = new();
        public IReadOnlyList<MvxActionSheetItemViewModel> Items => _items;

        public MvxActionSheetDialogViewModel(IMvxNavigationService navigation) : base(navigation) { }

        private string? _title;
        public string Title 
        { 
            get => _title ?? string.Empty;
            private set => SetProperty(ref _title, value);
        }

        private string? _message;
        public string Message
        {
            get => _message ?? string.Empty;
            private set => SetProperty(ref _message, value);
        }
        private MvxActionSheetConfig? _actionSheetConfig;
        public MvxActionSheetConfig ActionSheetConfig => _actionSheetConfig ?? throw new ArgumentNullException(nameof(_actionSheetConfig));

        public void Prepare(MvxActionSheetConfig config)
        {
            _actionSheetConfig = config;
            
            Title = config.Title ?? string.Empty;
            Message = config.Message ?? string.Empty;

            _items.Clear();

            if (config.Destructive != null)
                _items.Add(Create(config.Destructive, true));

            foreach (var option in config.Options)
                _items.Add(Create(option, false));
        }

        public Task SelectAsync(MvxListItemViewModel item)
        {
            var sheetItem = item as MvxActionSheetItemViewModel;
            var index     = sheetItem is null ? -1 : _items.IndexOf(sheetItem);
            if (sheetItem is null || index < 0)
                return RejectUnknown();

            return CloseWithResultAsync(new MvxActionSheetResult
            {
                IsCancel      = false,
                Id            = sheetItem.Id,
                Index         = index,
                IsDestructive = sheetItem.IsDestructive,
                Text          = sheetItem.Text,
            });
        }
        
        private Task RejectUnknown()
        {
            MvxPluginLog.Instance?.Log(LogLevel.Warning, "ActionSheet 收到不属于本列表的项，按取消处理。");
            return CloseWithResultAsync(new MvxActionSheetResult { IsCancel = true, Index = -1 });
        }
        
        protected override MvxActionSheetResult CreateCanceledResult()
            => new MvxActionSheetResult { IsCancel = true, Index = -1 };

        private static MvxActionSheetItemViewModel Create(MvxActionSheetOption option, bool isDestructive)
        {
            var item = new MvxActionSheetItemViewModel();
            item.Prepare(option, isDestructive);
            return item;
        }
    }
}
