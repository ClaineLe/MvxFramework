#nullable enable
using System.Collections.Generic;
using MvvmCross.Localization;

namespace MvxFramework.Runtime.Localization
{
    public interface IMvxUnityTextProvider : IMvxTextProvider
    {
        void AddTexts(MvxLanguage language, IReadOnlyDictionary<string, string> entries);
    }
}