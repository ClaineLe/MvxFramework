/// <summary>
/// 项目支持的语言枚举。
/// 命名格式为 {ISO 639-1 语言码}_{ISO 3166-1 地区码}，
/// 与 .NET CultureInfo 的 BCP 47 格式（如 en-US）一一对应，
/// 转换时将下划线替换为连字符即可。
/// 枚举的整数值为项目内部使用的唯一 ID，请勿随意修改已有值，
/// 以免影响存档、网络同步或配置表映射。
/// </summary>
public enum MvxLanguage
{
    /// <summary>英语（美国） - en-US</summary>
    en_US = 0,

    /// <summary>简体中文（中国大陆） - zh-CN</summary>
    zh_CN = 1,

    /// <summary>繁体中文（台湾） - zh-TW</summary>
    zh_TW = 2,

    /// <summary>日语（日本） - ja-JP</summary>
    ja_JP = 3,

    /// <summary>韩语（韩国） - ko-KR</summary>
    ko_KR = 4,

    /// <summary>法语（法国） - fr-FR</summary>
    fr_FR = 5,

    /// <summary>德语（德国） - de-DE</summary>
    de_DE = 6,

    /// <summary>西班牙语（西班牙） - es-ES</summary>
    es_ES = 7,

    /// <summary>俄语（俄罗斯） - ru-RU</summary>
    ru_RU = 8,

    /// <summary>葡萄牙语（巴西） - pt-BR</summary>
    pt_BR = 9,
}