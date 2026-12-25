using UnityEditor;
using UnityEngine;

public static class LocalizationPrefsMenu
{
    [MenuItem("Tools/Localization/Set zh_TW")]
    static void SetZhTw() { PlayerPrefs.SetString("mvx.settings.language", "zh_TW"); PlayerPrefs.Save(); }

    [MenuItem("Tools/Localization/Set en_US")]
    static void SetEnUs() { PlayerPrefs.SetString("mvx.settings.language", "en_US"); PlayerPrefs.Save(); }

    [MenuItem("Tools/Localization/Set invalid")]
    static void SetInvalid() { PlayerPrefs.SetString("mvx.settings.language", "xx"); PlayerPrefs.Save(); }

    [MenuItem("Tools/Localization/Clear")]
    static void Clear() { PlayerPrefs.DeleteKey("mvx.settings.language"); PlayerPrefs.Save(); }
}