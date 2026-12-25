using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using YooAsset;
using YooAsset.Editor;

namespace MvxGame.Editor.Builder
{
    public static class MvxAssetBundleBuilder
    {
        /// <summary>首包（内置到 StreamingAssets）的资源包名，必须与 YooAsset 收集器里的名字一致。</summary>
        public const string RootPackageName = "RootPackage";

        /// <summary>兼容旧调用，等价于 <see cref="RootPackageName"/>。</summary>
        public const string PackageName = RootPackageName;

        private const string VersionFileFolderName = "ProjectSettings";
        private const string RootVersionFileName = "MvxAssetBundleVersion.txt";

        /// <summary>版本号会进文件名和 CDN 目录名，只允许安全字符。</summary>
        private static readonly Regex VersionPattern =
            new Regex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,63}$", RegexOptions.Compiled);

        /// <summary>包名会进目录名和清单文件名，同样只允许安全字符。</summary>
        private static readonly Regex PackageNamePattern =
            new Regex(@"^[A-Za-z0-9][A-Za-z0-9._-]{0,63}$", RegexOptions.Compiled);

        // ───────────────── 包列表 ─────────────────

        /// <summary>从 YooAsset 收集器配置里读出所有资源包名（按配置顺序）。</summary>
        public static List<string> GetAllPackageNames()
        {
            var result = new List<string>();
            var setting = BundleCollectorSettingData.Setting;
            if (setting == null || setting.Packages == null)
                return result;

            foreach (var package in setting.Packages)
            {
                if (package == null || string.IsNullOrWhiteSpace(package.PackageName))
                    continue;

                string name = package.PackageName.Trim();
                if (!result.Contains(name))
                    result.Add(name);
            }
            return result;
        }

        public static bool HasPackage(string packageName)
        {
            if (string.IsNullOrWhiteSpace(packageName))
                return false;
            return GetAllPackageNames().Contains(packageName.Trim());
        }

        /// <summary>校验包名合法且确实存在于收集器配置，避免构建出空包还以为成功。</summary>
        private static string ResolvePackageName(string packageName)
        {
            if (string.IsNullOrWhiteSpace(packageName))
                throw new ArgumentException("资源包名为空。", nameof(packageName));

            packageName = packageName.Trim();
            if (!PackageNamePattern.IsMatch(packageName))
                throw new ArgumentException($"资源包名含非法字符：'{packageName}'。", nameof(packageName));

            if (!HasPackage(packageName))
                throw new InvalidOperationException(
                    $"资源包 '{packageName}' 不在 YooAsset 收集器配置里。\n" +
                    "请先在 YooAsset / AssetBundle Collector 窗口创建该资源包。");

            return packageName;
        }

        // ───────────────── 交互式入口（菜单专用） ─────────────────

        internal static void BuildInteractive(
            bool clearBuildCache,
            EBundledCopyOption copyOption,
            string copyParams,
            string packageName = RootPackageName)
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorUtility.DisplayDialog("构建 AssetBundle", "Unity 正在编译或刷新资源，请稍后再试。", "确定");
                return;
            }

            bool touchStreamingAssets = copyOption != EBundledCopyOption.None;
            if (touchStreamingAssets)
            {
                string root = Path.Combine(BundleBuilderHelper.GetStreamingAssetsRoot(), packageName);
                string tip =
                    $"本次构建会改写 StreamingAssets（首包基线）：\n" +
                    root + "\n\n" +
                    "这会改变下一次打 APK 内置的资源与清单。\n" +
                    "仅需要出热更补丁时，请使用「补丁构建（不改动 StreamingAssets）」。\n\n是否继续？";
                if (!EditorUtility.DisplayDialog("构建 AssetBundle", tip, "继续", "取消"))
                    return;
            }

            BuildResult result;
            try
            {
                result = BuildCore(
                    packageName,
                    clearBuildCache: clearBuildCache,
                    copyOption: copyOption,
                    copyParams: copyParams,
                    packageVersion: null,          // 自动递增 / 时间戳
                    buildOutputRoot: null,         // 默认 Bundles
                    persistVersionFile: true,
                    out _);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] 构建异常：{ex}");
                EditorUtility.DisplayDialog("构建失败", ex.Message, "确定");
                return;
            }

            if (result.OutputPackageDirectory != null)
                EditorUtility.RevealInFinder(result.OutputPackageDirectory);
        }

        /// <summary>构建收集器里的全部资源包（首包优先）。</summary>
        internal static void BuildAllInteractive(
            bool clearBuildCache,
            EBundledCopyOption copyOption,
            string copyParams,
            bool embedDlcToStreamingAssets = false)
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorUtility.DisplayDialog("构建 AssetBundle", "Unity 正在编译或刷新资源，请稍后再试。", "确定");
                return;
            }

            var packageNames = GetAllPackageNames();
            if (packageNames.Count == 0)
            {
                EditorUtility.DisplayDialog("构建 AssetBundle", "YooAsset 收集器里没有任何资源包。", "确定");
                return;
            }

            if (copyOption != EBundledCopyOption.None)
            {
                string tip =
                    $"本次构建会改写 StreamingAssets（首包基线）：\n" +
                    BundleBuilderHelper.GetStreamingAssetsRoot() + "\n\n" +
                    (embedDlcToStreamingAssets
                        ? "所有资源包（含 DLC）都会写入内置目录，安装包体积会变大。\n"
                        : "只写入 RootPackage，DLC 包不会进入内置目录。\n") +
                    "\n是否继续？";
                if (!EditorUtility.DisplayDialog("构建 AssetBundle", tip, "继续", "取消"))
                    return;
            }

            try
            {
                BuildAllPackages(clearBuildCache, copyOption, copyParams, embedDlcToStreamingAssets);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] 构建异常：{ex}");
                EditorUtility.DisplayDialog("构建失败", ex.Message, "确定");
                return;
            }

            string targetRoot = Path.Combine(
                BundleBuilderHelper.GetDefaultBuildOutputRoot(),
                EditorUserBuildSettings.activeBuildTarget.ToString());
            if (Directory.Exists(targetRoot))
                EditorUtility.RevealInFinder(targetRoot);
        }

        // ───────────────── 构建实现 ─────────────────

        /// <summary>
        /// 执行指定资源包的 AssetBundle 构建。失败一律抛异常，调用方决定如何呈现。
        /// </summary>
        public static BuildResult BuildCore(
            string packageName,
            bool clearBuildCache,
            EBundledCopyOption copyOption,
            string copyParams,
            string packageVersion,
            string buildOutputRoot,
            bool persistVersionFile, 
            out string builtPackageVersion)
        {
            packageName = ResolvePackageName(packageName);
            var target = EditorUserBuildSettings.activeBuildTarget;

            bool autoVersion = string.IsNullOrWhiteSpace(packageVersion);
            if (autoVersion)
                packageVersion = GetNextBuildVersion(packageName);
            else
                packageVersion = packageVersion.Trim();
            builtPackageVersion = packageVersion;
            
            if (!VersionPattern.IsMatch(packageVersion))
                throw new ArgumentException(
                    $"版本号含非法字符：'{packageVersion}'。只允许字母、数字、点、下划线、短横线。",
                    nameof(packageVersion));

            if (string.IsNullOrWhiteSpace(buildOutputRoot))
                buildOutputRoot = BundleBuilderHelper.GetDefaultBuildOutputRoot();
            buildOutputRoot = Path.GetFullPath(buildOutputRoot);

            var parameters = new ScriptableBuildParameters
            {
                BuildOutputRoot = buildOutputRoot,
                // 注意：CheckBuildParameters 要求非空，即使 copyOption = None 也必须给值。
                BundledFileRoot = BundleBuilderHelper.GetStreamingAssetsRoot(),
                BuildPipeline = nameof(EBuildPipeline.ScriptableBuildPipeline),
                BuildBundleType = (int)EBundleType.AssetBundle,
                BuildTarget = target,
                PackageName = packageName,
                PackageVersion = packageVersion,
                PackageNote = $"Mvx build: {packageName}@{packageVersion}",

                EnableSharePackRule = true,
                VerifyBuildingResult = true,
                FileNameStyle = EFileNameStyle.HashName,
                CompressOption = ECompressOption.LZ4,

                ClearBuildCacheFiles = clearBuildCache,
                UseAssetDependencyDB = true,

                BundledCopyOption = copyOption,
                BundledCopyParams = copyParams,

                BuiltinShadersBundleName = GetBuiltinShaderBundleName(packageName),
            };

            bool touchStreamingAssets = copyOption != EBundledCopyOption.None;

            Debug.Log($"[Mvx] 开始构建：package={packageName}, target={target}, version={packageVersion}, " +
                      $"copy={copyOption}, tags={copyParams}, touchStreamingAssets={touchStreamingAssets}, " +
                      $"outputRoot={buildOutputRoot}");

            BuildResult result;
            try
            {
                result = new ScriptableBuildPipeline().Run(parameters, true);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"[Mvx] 构建管线异常（{packageName}）：{ex.Message}", ex);
            }

            if (!result.Success)
                throw new InvalidOperationException(
                    $"[Mvx] 构建失败（{packageName}）：[{result.FailedTask}] {result.ErrorInfo}\n{result.ErrorStack}");

            if (persistVersionFile)
                WriteVersion(packageName, packageVersion);

            if (touchStreamingAssets)
                VerifyBuiltinManifest(packageName, packageVersion);

            Debug.Log($"[Mvx] 构建成功：package={packageName}, version={packageVersion}, " +
                      $"output={result.OutputPackageDirectory}，" +
                      (touchStreamingAssets
                          ? "StreamingAssets 已更新（首包基线变更）"
                          : "StreamingAssets 未改动（version 目录可直接上传 CDN）"));

            return result;
        }

        /// <summary>
        /// 构建收集器里的全部资源包。默认只有 RootPackage 会写入 StreamingAssets。
        /// </summary>
        public static List<BuildResult> BuildAllPackages(
            bool clearBuildCache,
            EBundledCopyOption copyOption,
            string copyParams,
            bool embedDlcToStreamingAssets = false,
            bool persistVersionFile = true)
        {
            var packageNames = GetAllPackageNames();
            if (packageNames.Count == 0)
                throw new InvalidOperationException("YooAsset 收集器里没有任何资源包。");

            if (packageNames.Remove(RootPackageName))
                packageNames.Insert(0, RootPackageName);

            var results = new List<BuildResult>(packageNames.Count);
            foreach (var name in packageNames)
            {
                bool isRoot = name == RootPackageName;
                bool touchStreaming = isRoot || embedDlcToStreamingAssets;

                results.Add(BuildCore(
                    name,
                    clearBuildCache,
                    touchStreaming ? copyOption : EBundledCopyOption.None,
                    touchStreaming ? copyParams : string.Empty,
                    packageVersion: null,
                    buildOutputRoot: null,
                    persistVersionFile: persistVersionFile, 
                    out _));
            }
            return results;
        }

        // ───────────────── 校验 / 工具 ─────────────────

        /// <summary>校验首包目录里清单三件套是否齐全（缺了运行时会初始化失败）。</summary>
        private static void VerifyBuiltinManifest(string packageName, string version)
        {
            string root = Path.Combine(BundleBuilderHelper.GetStreamingAssetsRoot(), packageName);
            string versionFile = Path.Combine(root, YooAssetConfiguration.GetPackageVersionFileName(packageName));
            string hashFile = Path.Combine(root, YooAssetConfiguration.GetPackageHashFileName(packageName, version));
            string manifestFile = Path.Combine(root, YooAssetConfiguration.GetManifestBinaryFileName(packageName, version));

            bool ok = File.Exists(versionFile) && File.Exists(hashFile) && File.Exists(manifestFile);
            if (ok)
            {
                Debug.Log($"[Mvx] 首包清单已就绪（{packageName}）：{root}");
                return;
            }

            throw new InvalidOperationException(
                $"[Mvx] 首包清单不完整（{packageName}），运行时会初始化失败：\n" +
                $"  {versionFile}\n  {hashFile}\n  {manifestFile}");
        }

        private static string GetBuiltinShaderBundleName(string packageName)
        {
            var setting = BundleCollectorSettingData.Setting;
            bool uniqueBundleName = setting != null && setting.UniqueBundleName;
            var packRuleResult = DefaultBundlePackRule.CreateShadersPackRuleResult();
            return packRuleResult.GetBundleName(packageName, uniqueBundleName);
        }

        // ───────────────── 版本号（按包独立） ─────────────────

        /// <summary>首包最近一次构建使用的版本号。</summary>
        public static string LastVersion => ReadVersionText(RootPackageName);

        /// <summary>指定资源包最近一次构建使用的版本号。</summary>
        public static string GetLastVersion(string packageName)
        {
            return ReadVersionText(ResolvePackageName(packageName));
        }

        /// <summary>
        /// RootPackage 沿用旧文件（保持既有版本序列）；
        /// DLC 包各用一个独立文件，互不影响。
        /// </summary>
        private static string GetVersionFilePath(string packageName)
        {
            string fileName = packageName == RootPackageName
                ? RootVersionFileName
                : $"MvxAssetBundleVersion.{packageName}.txt";

            return Path.Combine(EditorPathUtility.GetProjectPath(), VersionFileFolderName, fileName);
        }

        /// <summary>
        /// 本地构建的版本号：
        ///  - 上一个是纯数字（旧序列 14/15…）→ 继续 +1，保持向后兼容；
        ///  - 上一个是 CI 写入的发布版本号（如 release.20261017.1）→ 用时间戳，避免把发布号当计数器；
        ///  - 文件为空 → 扫描该包的历史目录取最大值 +1。
        /// </summary>
        private static string GetNextBuildVersion(string packageName)
        {
            string last = ReadVersionText(packageName);

            if (string.IsNullOrEmpty(last))
            {
                int scanned = ScanExistingVersions(packageName);
                return (scanned + 1).ToString();
            }

            if (int.TryParse(last, out int numeric))
            {
                int scanned = ScanExistingVersions(packageName);
                return (Math.Max(numeric, scanned) + 1).ToString();
            }

            return $"local.{DateTime.Now:yyyyMMdd.HHmmss}";
        }

        private static string ReadVersionText(string packageName)
        {
            try
            {
                string path = GetVersionFilePath(packageName);
                if (File.Exists(path))
                    return File.ReadAllText(path).Trim();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Mvx] 读取版本号失败（{packageName}），按空处理：{ex.Message}");
            }
            return string.Empty;
        }

        private static void WriteVersion(string packageName, string version)
        {
            try
            {
                string path = GetVersionFilePath(packageName);
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? VersionFileFolderName);
                File.WriteAllText(path, version);   // 无 BOM、无换行
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] 写入版本号失败（{packageName}）：{ex.Message}");
            }
        }

        private static int ScanExistingVersions(string packageName)
        {
            string root = Path.Combine(
                BundleBuilderHelper.GetDefaultBuildOutputRoot(),
                EditorUserBuildSettings.activeBuildTarget.ToString(),
                packageName);

            if (!Directory.Exists(root))
                return 0;

            var max = 0;
            foreach (var dir in Directory.EnumerateDirectories(root))
            {
                if (int.TryParse(Path.GetFileName(dir), out var value) && value > max)
                    max = value;
            }
            return max;
        }
        /// <summary>版本号是否合法（会进文件名和 CDN 目录名）。</summary>
        public static bool IsValidVersion(string version)
        {
            return !string.IsNullOrWhiteSpace(version) && VersionPattern.IsMatch(version.Trim());
        }

    }
}
