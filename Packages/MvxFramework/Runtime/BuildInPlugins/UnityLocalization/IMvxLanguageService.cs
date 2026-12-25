#nullable enable
using System;
using System.Collections.Generic;
using MvvmCross.Plugin.Messenger;

namespace MvvmCross.Plugin.Localization
{
    public interface IMvxLanguageService
    {
        MvxLanguage Current { get; }
        event EventHandler<MvxLanguage>? LanguageChanged;
        void Change(MvxLanguage language);
        IReadOnlyList<MvxLanguage> GetAvailableLanguages();

        string GetDisplayName(MvxLanguage language);
    }

    /// <summary>切语言广播。订阅它即可拿到"已切语言"的通知（含 Unity 主线程调度）。</summary>
    public sealed class LanguageChangedMessage : MvxMessage
    {
        public LanguageChangedMessage(object sender, MvxLanguage language) : base(sender) => Language = language;
        public MvxLanguage Language { get; }
    }
}