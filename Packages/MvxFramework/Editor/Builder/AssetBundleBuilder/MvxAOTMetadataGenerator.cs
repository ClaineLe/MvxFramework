using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HybridCLR;
using HybridCLR.Settings;
using MvxFramework.Runtime;
using MvxFramework.Runtime.Bootstrap;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 生成 HybridCLR 补充元数据产物：
    ///  1. 从 AOTGenericReferences.PatchedAOTAssemblyList 拿到需要补充元数据的 AOT 程序集；
    ///  2. 从 Library/HybridCLR/AssembliesPostIl2CppStrip/{target} 拷贝为 {name}.bytes；
    ///  3. 写出 aot-metadata.json 清单，运行时逐个 LoadMetadataForAOTAssembly。
    /// </summary>
    public static class MvxAOTMetadataGenerator
    {
        private static readonly Regex ListRegex = new(
            @"PatchedAOTAssemblyList\s*=\s*new\s+List<string>\s*\{(?<body>.*?)\};",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex NameRegex = new(
            "\"(?<name>[^\"]+\\.dll)\"",
            RegexOptions.Compiled);

        public static bool Generate(BuildTarget target, string outputFolder, out List<string> copiedNames)
        {
            copiedNames = new List<string>();

            if (!ReadAOTAssemblyNames(out var aotNames))
                return false;

            var aotDllDir = Path.GetFullPath(SettingsUtil.GetAssembliesPostIl2CppStripDir(target));
            if (!Directory.Exists(aotDllDir))
            {
                Debug.LogError(
                    $"[HotUpdateCLR] 找不到裁剪后的 AOT 程序集目录：{aotDllDir}\n" +
                    "请先执行 HybridCLR/Generate/All（或 AotDlls + AOTGenericReference），" +
                    "再生成 CLR 程序集。");
                return false;
            }

            // 防御：热更程序集不参与 AOT，不应出现在补充元数据清单里
            var hotUpdateNames = new HashSet<string>(
                SettingsUtil.HotUpdateAssemblyNamesExcludePreserved, StringComparer.Ordinal);

            var missing = new List<string>();
            foreach (var fileName in aotNames)
            {
                if (hotUpdateNames.Contains(Path.GetFileNameWithoutExtension(fileName)))
                    continue;

                var src = Path.Combine(aotDllDir, fileName);
                if (!File.Exists(src))
                {
                    missing.Add(fileName);
                    continue;
                }

                File.Copy(src, Path.GetFullPath(Path.Combine(outputFolder, fileName + ".bytes")), true);
                copiedNames.Add(fileName);
            }

            if (missing.Count > 0)
            {
                Debug.LogError(
                    $"[HotUpdateCLR] AOT 元数据缺失：{string.Join(", ", missing)}\n" +
                    $"目录：{aotDllDir}\n请重新执行 HybridCLR/Generate/All。");
                return false;
            }

            WriteManifest(outputFolder, copiedNames);
            Debug.Log($"[HotUpdateCLR] AOT 元数据已生成：{copiedNames.Count} 个 → {outputFolder}");
            return true;
        }

        /// <summary>读取 AOTGenericReferences.cs 中的 PatchedAOTAssemblyList。</summary>
        public static bool ReadAOTAssemblyNames(out List<string> names)
        {
            names = new List<string>();

            var relative = HybridCLRSettings.instance.outputAOTGenericReferenceFile;
            var file = Path.GetFullPath(Path.Combine(Application.dataPath, relative));
            if (!File.Exists(file))
            {
                Debug.LogError(
                    $"[HotUpdateCLR] 找不到 AOT 泛型引用文件：{file}\n" +
                    "请先执行 HybridCLR/Generate/All。");
                return false;
            }

            var text = File.ReadAllText(file);
            var listMatch = ListRegex.Match(text);
            if (!listMatch.Success)
            {
                Debug.LogError($"[HotUpdateCLR] 无法从 {file} 解析 PatchedAOTAssemblyList。");
                return false;
            }

            foreach (Match match in NameRegex.Matches(listMatch.Groups["body"].Value))
            {
                var name = match.Groups["name"].Value;
                if (!names.Contains(name))
                    names.Add(name);
            }

            if (names.Count == 0)
            {
                Debug.LogError(
                    $"[HotUpdateCLR] {file} 的 PatchedAOTAssemblyList 为空，" +
                    "通常表示 HybridCLR 生成流程没有跑完。");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 清理上一次构建遗留的 AOT 元数据。
        /// keep 为空时表示当前目标不需要 AOT 元数据。
        /// </summary>
        public static void Cleanup(string outputFolder, IReadOnlyCollection<string> keep)
        {
            var abs = Path.GetFullPath(outputFolder);
            if (!Directory.Exists(abs))
                return;

            foreach (var file in Directory.EnumerateFiles(abs, "*.dll.bytes"))
            {
                var name = Path.GetFileName(file);
                name = name.Substring(0, name.Length - ".bytes".Length);

                if (!keep.Contains(name))
                {
                    File.Delete(file);
                    Debug.Log($"[HotUpdateCLR] 清理过期 AOT 元数据：{Path.GetFileName(file)}");
                }
            }

            var manifest = Path.Combine(abs, MvxRuntimeConstants.AOTMetadataManifestAddress + ".json");
            if (keep.Count == 0 && File.Exists(manifest))
            {
                File.Delete(manifest);
                Debug.Log("[HotUpdateCLR] 清理 AOT 元数据清单（当前目标不使用 HybridCLR）。");
            }
        }

        private static void WriteManifest(string outputFolder, List<string> names)
        {
            var manifest = new MvxHybridClrAOTMetadataManifest
            {
                assemblies = names.ToArray(),
            };

            var path = Path.GetFullPath(Path.Combine(
                outputFolder, MvxRuntimeConstants.AOTMetadataManifestAddress + ".json"));

            File.WriteAllText(path, JsonUtility.ToJson(manifest, true));
        }
    }
}
