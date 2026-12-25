#nullable enable
using UnityEngine;

namespace MvxFramework.Runtime.Platform
{
    /// <summary>设备语言 → MvxLanguage；无法映射返回 null，由调用方回退 ClientConfig.initialLanguage。</summary>
    public static class MvxDeviceLanguage
    {
        public static MvxLanguage? Detect() => FromSystemLanguage(Application.systemLanguage);

        public static MvxLanguage? FromSystemLanguage(SystemLanguage systemLanguage)
        {
            return systemLanguage switch
            {
                SystemLanguage.ChineseSimplified => MvxLanguage.zh_CN,
                SystemLanguage.ChineseTraditional => MvxLanguage.zh_TW,
                SystemLanguage.Chinese => MvxLanguage.zh_CN,
                SystemLanguage.English => MvxLanguage.en_US,
                SystemLanguage.Japanese => MvxLanguage.ja_JP,
                SystemLanguage.Korean => MvxLanguage.ko_KR,
                SystemLanguage.French => MvxLanguage.fr_FR,
                SystemLanguage.German => MvxLanguage.de_DE,
                SystemLanguage.Spanish => MvxLanguage.es_ES,
                SystemLanguage.Russian => MvxLanguage.ru_RU,
                SystemLanguage.Portuguese => MvxLanguage.pt_BR,
                _ => null,
            };
        }
    }
}