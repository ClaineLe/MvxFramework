#nullable enable
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Plugin.Messenger;
using MvvmCross.Plugin.Settings;

namespace MvvmCross.Plugin.Localization
{
    public sealed class MvxLanguageService : IMvxLanguageService
    {
        private readonly IMvxMessenger? _messenger;
        private readonly ILogger? _logger;
        private readonly IMvxSettingsStore _settingsStore;
        private readonly MvxLocalizationOptions _localizationOptions;
        private MvxLanguage _current;

        public MvxLanguageService(MvxLocalizationOptions options,
            IMvxMessenger messenger,
            IMvxSettingsStore settingsStore)
        {
            _logger = MvxLogHost.GetLog(nameof(MvxLanguageService));
            _messenger = messenger; 
            _settingsStore = settingsStore;
            _localizationOptions = options;
            
            _current = options.InitialLanguage;
            _logger?.LogInformation("当前语言为 {Language}", _current);
        }

        public MvxLanguage Current => _current;
        public event EventHandler<MvxLanguage>? LanguageChanged;

        public void Change(MvxLanguage language)
        {
            if(_current == language)
                return;

            _current = language;
            _settingsStore.SetLanguage(_current);
            LanguageChanged?.Invoke(this, language);
            _messenger?.Publish(new LanguageChangedMessage(this, language));
            _logger?.LogInformation("语言已切换为 {Language}", language);
        }

        public IReadOnlyList<MvxLanguage> GetAvailableLanguages()
        {
            return new List<MvxLanguage>(this._localizationOptions.AvailableLanguages);
        }

        public string GetDisplayName(MvxLanguage language)
            => MvxLanguageHelper.GetDisplayName(language);
    }
}