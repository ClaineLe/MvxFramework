using System;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 新机器 / 清空 Library 后的一键初始化：HybridCLR 的本机安装数据。
    /// 用法：
    ///   Unity.exe -batchmode -quit -projectPath ... 
    ///     -executeMethod MvxGame.Editor.Builder.MvxProjectInitializer.InitializeAll
    ///     -mvxInit all|hybrid  [-mvxForce]
    /// </summary>
    public static class MvxProjectInitializer
    {
        private const string LogTag = "[Init]";

        public static void InitializeAll()
        {
            try
            {
                string what = (Read("-mvxInit") ?? "all").Trim().ToLowerInvariant();
                bool force = HasFlag("-mvxForce");

                Debug.Log($"{LogTag} 开始初始化：{what}，force={force}，unity={Application.unityVersion}");

                if (what is "all" or "hybrid")
                    EnsureHybridCLR(force);

                AssetDatabase.Refresh();
                Debug.Log($"{LogTag} 初始化完成：{what}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogTag} 初始化失败：\n{ex}");
                EditorApplication.Exit(1);
            }
        }

        private static void EnsureHybridCLR(bool force)
        {
            var installer = new HybridCLR.Installer.InstallerController();

            if (!force && installer.HasInstalledHybridCLR())
            {
                Debug.Log($"{LogTag} HybridCLR 已安装，跳过（需要重装加 -force）。");
                return;
            }

            Debug.Log($"{LogTag} 安装 HybridCLR：将从 git 拉取 il2cpp_plus / hybridclr，首次约 3-10 分钟 ...");
            installer.InstallDefaultHybridCLR();

            if (!installer.HasInstalledHybridCLR())
                throw new InvalidOperationException(
                    "HybridCLR 安装后校验失败：Library/HybridCLR/.../libil2cpp/hybridclr 不存在。\n" +
                    "请检查日志中 git clone 是否成功（网络 / 代理 / 仓库地址）。");

            Debug.Log($"{LogTag} HybridCLR 安装完成。");
        }

        // ───────────────── 命令行参数 ─────────────────

        private static string Read(string key)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (!string.Equals(args[i], key, StringComparison.OrdinalIgnoreCase))
                    continue;

                var value = args[i + 1];
                return value != null && value.StartsWith("-", StringComparison.Ordinal) ? null : value;
            }
            return null;
        }

        private static bool HasFlag(string key)
        {
            foreach (var arg in Environment.GetCommandLineArgs())
                if (string.Equals(arg, key, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
