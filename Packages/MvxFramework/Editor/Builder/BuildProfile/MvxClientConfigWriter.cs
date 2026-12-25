using System;
using System.IO;
using System.Text;
using MvxFramework.Runtime.Bootstrap;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 把构建参数覆写到 Assets/Resources/ClientConfig.json。
    /// 文件缺失或内容损坏时重建，不中断构建。
    /// </summary>
    public static class MvxClientConfigWriter
    {
        public const string ClientConfigPath = "Assets/Resources/" + MvxClientConfig.ResourceName + ".json";

        private const string BackupPath = "Library/MvxBuild/ClientConfig.original.json";

        public static void Apply(MvxBuildProfile profile, string environment, string channel, string appVersion)
        {
            MvxBatchValidator.EnsureLocalizationProfile(profile);

            bool createdDirectory = EnsureDirectory(ClientConfigPath);

            var config = LoadOrCreate();

            BackupOnce();

            config.environment        = environment;
            config.channelName        = channel;
            config.appVersion         = appVersion;
            config.backendHostService  = profile.backendHostService;
            config.backendPathTemplate = profile.backendPathTemplate;
            config.loginMode         = profile.loginMode;
            config.loginHostService  = profile.loginHostService;
            config.loginPathTemplate = profile.loginPathTemplate;
            config.gameHostService   = profile.gameHostService;
            config.gamePathTemplate  = string.IsNullOrWhiteSpace(profile.gamePathTemplate)
                ? "game"
                : profile.gamePathTemplate;
            config.resourceHostServer   = profile.resourceHostServer ?? "";
            config.resourcePathTemplate = profile.resourcePathTemplate ?? "";
            config.initialLanguage      = profile.initialLanguage ?? "";
            config.fallbackLanguage     = profile.fallbackLanguage ?? "";
            config.availableLanguages   = profile.availableLanguages ?? Array.Empty<string>();

            if (config.BuildLoginUrl() is null)
            {
                Debug.LogWarning(
                    $"[Batch] profile '{profile.name}' 未配置登录地址，运行时会启动失败。");
            }

            if (string.IsNullOrWhiteSpace(config.backendHostService))
            {
                Debug.LogWarning(
                    $"[Batch] profile '{profile.name}' 未配置 backendHostService，" +
                    "构建产物将跳过渠道远程配置拉取。");
            }

            File.WriteAllText(ClientConfigPath, JsonUtility.ToJson(config, true), new UTF8Encoding(false));

            if (createdDirectory)
                AssetDatabase.Refresh();        // 让 Unity 先索引新建的 Resources 目录

            AssetDatabase.ImportAsset(ClientConfigPath, ImportAssetOptions.ForceUpdate);

            Debug.Log($"[Batch] ClientConfig 已写入：environment={config.environment}, " +
                      $"channelName={config.channelName}, " +
                      $"appVersion={config.appVersion}, " +
                      $"backendHostService={config.backendHostService ?? "(空)"}");
        }

        /// <summary>文件不存在 / 为空 / 解析失败，一律重建，不抛。</summary>
        private static MvxClientConfig LoadOrCreate()
        {
            if (!File.Exists(ClientConfigPath))
            {
                Debug.LogWarning($"[Batch] {ClientConfigPath} 不存在，已新建。");
                return new MvxClientConfig();
            }

            var text = File.ReadAllText(ClientConfigPath);
            if (string.IsNullOrWhiteSpace(text))
            {
                Debug.LogWarning($"[Batch] {ClientConfigPath} 内容为空，已重建。");
                return new MvxClientConfig();
            }

            try
            {
                var config = JsonUtility.FromJson<MvxClientConfig>(text);
                if (config != null)
                    return config;

                Debug.LogWarning($"[Batch] {ClientConfigPath} 解析结果为 null，已重建。");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Batch] {ClientConfigPath} 解析失败，已重建：{ex.Message}");
            }

            return new MvxClientConfig();
        }

        private static bool EnsureDirectory(string assetPath)
        {
            var dir = Path.GetDirectoryName(assetPath);
            if (string.IsNullOrEmpty(dir) || Directory.Exists(dir))
                return false;

            Directory.CreateDirectory(dir);
            return true;
        }

        private static void BackupOnce()
        {
            if (!File.Exists(ClientConfigPath)) return;   // 没有原文件可备份
            if (File.Exists(BackupPath)) return;

            var dir = Path.GetDirectoryName(BackupPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            File.Copy(ClientConfigPath, BackupPath);
        }
    }
}
