using System;

namespace MvxFramework.Runtime.Bootstrap
{
    [Serializable]
    public sealed class MvxBootConfig
    {
        public const string ResourceName = "BootConfig";
        public const string DefaultFileName = ResourceName + ".json";
        
        public string appEntryTypeFullName = "";
        public string[] hotAssemblyNames = Array.Empty<string>();
        public string tableAssemblyName = "";

        public string rootPackageName = "";
        public string resourcePlayMode;              // 或 int / 枚举，需 JsonUtility 支持
        public string bootstrapViewResource = "BootstrapView";
        public string buildInLocalizationResource = "";  // 原来是 TextAsset 引用，改为资源路径/名

        public bool fpsDisplay = true;
        public int targetFrameRate = 30;

        public MvxUnitySettings CreateSettings() => new()
        {
            TableAssemblyName = tableAssemblyName ?? string.Empty,
        };
    }
}