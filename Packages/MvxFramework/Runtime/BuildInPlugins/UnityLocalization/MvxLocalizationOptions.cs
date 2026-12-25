#nullable enable
using System.Collections.Generic;

namespace MvvmCross.Plugin.Localization
{
    public sealed class MvxLocalizationOptions
    {
        public MvxLanguage InitialLanguage  { get; set; }
        public MvxLanguage FallbackLanguage { get; set; }
        public IList<MvxLanguage> AvailableLanguages { get; } = new List<MvxLanguage>();
    }
}