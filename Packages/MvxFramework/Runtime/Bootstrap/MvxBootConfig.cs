using System;
using UnityEngine;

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
        public string resourcePlayMode = "";
        public string bootstrapViewResource = "BootstrapView";
        public string buildInLocalizationResource = "";

        public bool fpsDisplay = true;
        public int targetFrameRate = 30;

        public MvxUnitySettings CreateSettings()
        {
            var settings = MvxUnitySettings.CreateDefault();
            settings.TableAssemblyName = tableAssemblyName ?? string.Empty;
            return settings;
        }

        public static MvxBootConfig LoadFromResources()
        {
            var asset = Resources.Load<TextAsset>(ResourceName);
            if (asset == null)
            {
                throw new InvalidOperationException(
                    $"未找到启动配置 Resources/{DefaultFileName}，请先通过“启动配置”窗口生成。");
            }

            MvxBootConfig config;
            try
            {
                config = JsonUtility.FromJson<MvxBootConfig>(asset.text);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"启动配置 Resources/{DefaultFileName} 解析失败：{ex.Message}", ex);
            }

            if (config == null)
            {
                throw new InvalidOperationException(
                    $"启动配置 Resources/{DefaultFileName} 解析结果为空。");
            }

            config.appEntryTypeFullName ??= "";
            config.hotAssemblyNames ??= Array.Empty<string>();
            config.tableAssemblyName ??= "";
            config.rootPackageName ??= "";
            config.resourcePlayMode ??= "";
            config.bootstrapViewResource ??= "BootstrapView";
            config.buildInLocalizationResource ??= "";
            if (config.targetFrameRate <= 0)
            {
                config.targetFrameRate = 30;
            }

            return config;
        }
    }
}
