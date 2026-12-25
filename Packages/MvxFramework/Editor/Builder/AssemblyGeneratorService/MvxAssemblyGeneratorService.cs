using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MvxGame.Editor.Builder
{
    public static class MvxAssemblyGeneratorService
    {
        public const string DefaultOutputFolder = "Assets/GameRes/Assemblies";

        private const string OutputExtension = ".bytes";
        private const string TempRoot = "Library/HotUpdateClr";
        private const string AotMetadataManifestName = "aot-metadata";

        public static bool Generate(
            BuildTarget target,
            bool development,
            string outputFolder = DefaultOutputFolder)
        {
            var generator = new MvxHybridClrAssemblyGenerator();
            var names = Normalize(generator.GetAssemblyNames());

            if (names.Count == 0)
            {
                Debug.LogError($"[HotUpdateCLR] {generator.DisplayName} 没有配置任何热更程序集。");
                return false;
            }

            var tempDir = Path.Combine(TempRoot, "hybrid-clr", target.ToString());
            try
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
                Directory.CreateDirectory(tempDir);

                EditorUtility.DisplayProgressBar(
                    "生成 CLR", $"{generator.DisplayName} 编译 {target} 程序集…", 0.2f);

                generator.Compile(target, development, tempDir);

                EnsureFolder(outputFolder);
                var copied = CopyAssemblies(tempDir, outputFolder, names, out var missing);

                // 额外产出补充元数据 dll + 清单，并清理历史残留
                var aotNames = new List<string>();
                if (!MvxAOTMetadataGenerator.Generate(target, outputFolder, out aotNames))
                    return false;
                MvxAOTMetadataGenerator.Cleanup(outputFolder, aotNames);

                CleanupStale(outputFolder, names, aotNames);

                AssetDatabase.Refresh();

                var missingText = missing.Count > 0 ? $"，缺失：{string.Join(", ", missing)}" : string.Empty;
                Debug.Log($"[HotUpdateCLR] {generator.DisplayName} 完成：" +
                          $"{copied}/{names.Count} 个程序集 → {outputFolder}{missingText}，AOT 元数据 {aotNames.Count} 个");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[HotUpdateCLR] {generator.DisplayName} 生成失败：{ex}");
                return false;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }

            return true;
        }


        private static List<string> Normalize(IReadOnlyList<string> names)
            => names.Where(n => !string.IsNullOrWhiteSpace(n))
                    .Select(n => n.Trim())
                    .Distinct(StringComparer.Ordinal)
                    .ToList();

        private static int CopyAssemblies(
            string tempDir,
            string outputFolder,
            IReadOnlyList<string> names,
            out List<string> missing)
        {
            missing = new List<string>();
            var copied = 0;

            foreach (var name in names)
            {
                var src = Path.Combine(tempDir, name + ".dll");
                if (!File.Exists(src))
                {
                    missing.Add(name);
                    continue;
                }

                File.Copy(src, Path.GetFullPath(Path.Combine(outputFolder, name + OutputExtension)), true);

                var pdb = Path.Combine(tempDir, name + ".pdb");
                if (File.Exists(pdb))
                    File.Copy(pdb, Path.GetFullPath(Path.Combine(outputFolder, name + ".pdb" + OutputExtension)), true);

                copied++;
            }

            return copied;
        }

        private static void CleanupStale(
            string outputFolder,
            IReadOnlyList<string> hotUpdateNames,
            IReadOnlyList<string> aotNames)
        {
            var keepSet = new HashSet<string>(hotUpdateNames, StringComparer.Ordinal);
            foreach (var name in aotNames)
                keepSet.Add(name);

            var abs = Path.GetFullPath(outputFolder);
            if (!Directory.Exists(abs)) return;

            foreach (var file in Directory.EnumerateFiles(abs))
            {
                var fileName = Path.GetFileName(file);

                // 清理历史遗留的裸 dll / pdb
                if (fileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(file);
                    var pdb = Path.ChangeExtension(file, ".pdb");
                    if (File.Exists(pdb)) File.Delete(pdb);
                    Debug.Log($"[HotUpdateCLR] 删除遗留插件：{fileName}");
                    continue;
                }

                if (!fileName.EndsWith(OutputExtension, StringComparison.OrdinalIgnoreCase))
                    continue;

                var name = fileName.Substring(0, fileName.Length - OutputExtension.Length);
                if (name.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase))
                    name = name.Substring(0, name.Length - ".pdb".Length);

                if (!keepSet.Contains(name))
                {
                    File.Delete(file);
                    Debug.Log($"[HotUpdateCLR] 清理过期：{fileName}");
                }
            }
        }


        private static void EnsureFolder(string assetFolder)
        {
            var abs = Path.GetFullPath(assetFolder);
            if (!Directory.Exists(abs)) Directory.CreateDirectory(abs);
            AssetDatabase.Refresh();
        }
    }
}
