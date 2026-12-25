#nullable enable
using System;

/// <summary>MvxLanguage 显示名 / 代码互转（纯 C#，不依赖 UnityEngine）。</summary>
public static class MvxLanguageHelper
{
    public static string GetDisplayName(MvxLanguage language) => language switch
    {
        MvxLanguage.en_US => "English",
        MvxLanguage.zh_CN => "简体中文",
        MvxLanguage.zh_TW => "繁體中文",
        MvxLanguage.ja_JP => "日本語",
        MvxLanguage.ko_KR => "한국어",
        MvxLanguage.fr_FR => "Français",
        MvxLanguage.de_DE => "Deutsch",
        MvxLanguage.ru_RU => "Русский",
        _                 => language.ToString().Replace('_', '-')
    };

    /// <summary>解析枚举名或 BCP 47 代码（大小写不敏感，- 与 _ 等价；拒绝数字串与未定义值）。</summary>
    public static bool TryParse(string? code, out MvxLanguage language)
    {
        language = default;
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var normalized = code.Trim().Replace('-', '_');

        if (int.TryParse(normalized, out _))   // Enum.TryParse 会把 "1" 当数值解析成功
            return false;

        if (!Enum.TryParse(normalized, ignoreCase: true, out language))
            return false;

        if (!Enum.IsDefined(typeof(MvxLanguage), language))
        {
            language = default;
            return false;
        }

        return true;
    }

}