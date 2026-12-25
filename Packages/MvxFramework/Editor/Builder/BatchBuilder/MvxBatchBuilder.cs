using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MvxFramework.Runtime;
using MvxFramework.Runtime.Platform;
using UnityEditor;
using UnityEngine;
using YooAsset;
using YooAsset.Editor;

namespace MvxGame.Editor.Builder
{
#nullable enable
    /// <summary>
    /// bat / CI 的 -executeMethod 入口（Unity 只支持无参静态方法）。
    /// 负责：解析参数 → 编排构建 → 异常转退出码。
    /// </summary>
    public static class MvxBatchBuilder
    {
        private const string LogTag = "[Batch]";

        public static void BuildPlayer() => Run("构建安装包", OnBuildPlayer);

        public static void BuildPatch() => Run("构建补丁包", args => BuildPatchCore(args));

        private static void Run(string taskName, Action<MvxBatchCommandArgs> action)
        {
            try
            {
                var args = MvxBatchCommandArgs.ReadCurrentArgs(Environment.GetCommandLineArgs());
                action(args);
                Debug.Log($"{LogTag} {taskName} 完成");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogTag} {taskName} 失败：\n{ex}");
                EditorApplication.Exit(1);
            }
        }
 
        
        // ═════════════════════ 首包 + Player ═════════════════════

        private static void OnBuildPlayer(MvxBatchCommandArgs args)
        {
            var buildStep = 0;
            MvxBatchValidator.EnsureProfile(args.Profile);
            var environment = MvxBatchValidator.EnsureEnvironment(args.Environment);
            var channel = MvxBatchValidator.EnsureChannel(args.Channel);
            MvxBatchValidator.EnsureExplicitVersionForRelease(args.Version, args.Development);
            StepLog(ref buildStep, $"校验命令行输入参数");
            
            var profile = MvxBuildProfileProvider.Load(args.Profile);
            MvxBatchValidator.EnsureLoginProfile(profile);
            var target = EditorUserBuildSettings.activeBuildTarget;
            if (target != profile.Target)
                throw new InvalidOperationException($"当前 Editor 平台是 {target}，与 profile '{profile.name}' 的 {profile.buildTarget} 不一致。batchmode 下请在命令行加 -buildTarget " + profile.buildTarget + "，或先手动切换平台。");
            
            var version = args.Version;
            if(string.IsNullOrWhiteSpace(version))
                throw new ArgumentException($"version 不能为空");
            
            MvxClientConfigWriter.Apply(profile, environment, channel, version);
            StepLog(ref buildStep, $"完成：刷新客户端配置文件，(profile={profile.name}, target={profile.buildTarget}, appVersion={version})");
           
            
            EditorUserBuildSettings.development = args.Development;
            StepLog(ref buildStep, $"完成：对齐构建开关，(development={args.Development})");
            
            HybridCLR.Commands.PrebuildCommand.GenerateAll();
            StepLog(ref buildStep, $"完成：HybridCLR 全量构建完成（link.xml / AOT strip / 泛型引用）");

            if (!MvxAssemblyGeneratorService.Generate(target, args.Development))
                throw new InvalidOperationException("热更程序集生成失败，详见日志。");
            StepLog(ref buildStep, $"完成：热更程序集已生成：{MvxAssemblyGeneratorService.DefaultOutputFolder}");
            
            
            
            
            // ── 4. 构建资源并写入 StreamingAssets（首包基线）──
            var resPackage = args.ResPackage.Trim();   
            var outputDir = string.Empty;
            var resVersion = string.Empty;
            var builtResources = false;
            if (MvxBatchValidator.ShouldBuildResources(args))
            {
                var tags = NormalizeTags(profile.addressableTags);
                var manifestOnly = tags.Length == 0;
                var copyParams = ResolveCopyParams(profile, tags, resPackage);

                var build = MvxAssetBundleBuilder.BuildCore(
                    packageName: resPackage,
                    clearBuildCache: false,
                    copyOption: EBundledCopyOption.ClearAndCopyByTags,
                    copyParams: copyParams,
                    packageVersion: null,
                    buildOutputRoot: null,
                    persistVersionFile: true,
                    out resVersion);

                outputDir = build.OutputPackageDirectory;
                builtResources = true;

                var totalBundles = CountBundles(outputDir);
                var builtinBundles = CountBundles(GetBuiltinPackageRoot(resPackage));

                if (manifestOnly)
                {
                    // 只带清单是明确配置，0 个 bundle 是预期结果
                    if (builtinBundles != 0)
                        throw new InvalidOperationException($"addressableTags 为空，但 StreamingAssets 里出现了 {builtinBundles} 个 bundle。");

                    StepLog(ref buildStep, $"资源构建完成（仅清单）：package={resPackage}, resVersion={resVersion}, {totalBundles} 个 bundle 全部走 CDN, 输出={outputDir}");
                }
                else
                {
                    StepLog(ref buildStep, $"资源构建完成：package={resPackage}, resVersion={resVersion}, 首包 bundle={builtinBundles}/{totalBundles}, tags={copyParams}, 输出={outputDir}");
                    if (builtinBundles == 0)
                        throw new InvalidOperationException($"首包内容为空：tags='{copyParams}' 没有命中任何 bundle，请检查 profile '{profile.name}' 的 addressableTags。");
                }
            }
            else
            {
                EnsureBuiltinBaseline(resPackage);
                StepLog(ref buildStep, $"跳过资源构建（-skip-res），沿用现有 StreamingAssets 首包基线");
            }

            // ── 5. 部署到本地 CDN：{deploy}/resources/{environment}/{platform}/{package} ──
            var deployDir = string.Empty;

            if (!builtResources)
            {
                StepLog(ref buildStep, "跳过 CDN 部署：本次未构建资源（-skip-res）");
            }
            else if (string.IsNullOrWhiteSpace(args.Deploy))
            {
                StepLog(ref buildStep, "跳过 CDN 部署：未指定 -deploy");
            }
            else
            {
                var platform = ToPlatformFolder(target);
                deployDir = BuildDeployDir(args.Deploy, environment, platform, resPackage);

                var stats = DeployToLocalCdn(outputDir, deployDir, resVersion, resPackage);
                StepLog(ref buildStep,
                    $"部署完成：{deployDir}（新增 {stats.Copied} / 跳过 {stats.Skipped}，" +
                    $"{stats.Bytes / 1024f / 1024f:F2} MB，resVersion={resVersion}）");
            }

            // ── 6. 归档发布记录（只复制清单三件套）──
            if (!string.IsNullOrEmpty(deployDir))
            {
                var record = MvxReleaseArchive.Archive(
                    sourceDir: outputDir,
                    deployDir: deployDir,
                    channel: channel,
                    environment: environment,
                    platform: ToPlatformFolder(target),
                    buildTarget: target,
                    version: resVersion,
                    development: args.Development,
                    packageName: resPackage);
                StepLog(ref buildStep, $"发布记录已归档：{record}");
            }
            
            // ── 7. 打 Player ──
            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
                throw new InvalidOperationException("Build Settings 里没有启用的场景，请在 ProjectSettings/EditorBuildSettings 里勾选。");
        
            var outputPath = ResolvePlayerOutput(
                args, profile, target,
                ToPlatformFolder(target), channel, environment, version, resVersion);

            var options = BuildOptions.None;
            if (args.Development)
                options |= BuildOptions.Development | BuildOptions.AllowDebugging;

            StepLog(ref buildStep, $"开始构建 Player：target={target}, development={args.Development}, output={outputPath}");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                options = options,
            });

            var summary = report.summary;

            // 注意：这里必须全限定，因为 using YooAsset.Editor 里也有一个 BuildResult 类
            if (summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new InvalidOperationException(
                    $"Player 构建失败：result={summary.result}, errors={summary.totalErrors}, " +
                    $"output={summary.outputPath}");

            StepLog(ref buildStep,
                $"Player 构建完成：{summary.result}, 大小={summary.totalSize / 1024f / 1024f:F2} MB, " +
                $"耗时={summary.totalTime.TotalMinutes:F1} 分钟, 输出={outputPath}");

        }

        private static string ResolvePlayerOutput(
            MvxBatchCommandArgs args, MvxBuildProfile profile, BuildTarget target,
            string platform, string channel, string environment,
            string appVersion, string resVersion)
        {
            if (!string.IsNullOrWhiteSpace(args.Output))
            {
                return Path.IsPathRooted(args.Output)
                    ? Path.GetFullPath(args.Output)
                    : Path.GetFullPath(Path.Combine(EditorPathUtility.GetProjectPath(), args.Output));
            }

            var appName = SanitizeFileName(
                !string.IsNullOrWhiteSpace(profile.appName) ? profile.appName
                : !string.IsNullOrWhiteSpace(PlayerSettings.productName) ? PlayerSettings.productName
                : "App");

            var kind = args.Development ? "dev" : "dist";
            var name = $"{appName}_{kind}_r{resVersion}";

            var root = Path.Combine(
                EditorPathUtility.GetProjectPath(), "Build", platform, channel, environment, appVersion);

            return target switch
            {
                BuildTarget.Android => Path.Combine(root, profile.buildAppBundle ? $"{name}.aab" : $"{name}.apk"),
                BuildTarget.StandaloneWindows64 => Path.Combine(root, name, $"{name}.exe"),
                _ => Path.Combine(root, name),      // iOS / WebGL / macOS 输出目录
            };
        }

        private static string SanitizeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new System.Text.StringBuilder(name.Length);
            foreach (var c in name)
                sb.Append(invalid.Contains(c) || char.IsWhiteSpace(c) ? '_' : c);
            return sb.ToString();
        }


        
        // ═════════════════════ 补丁包 ═════════════════════
        internal static PatchBuildResult BuildPatchCore(MvxBatchCommandArgs args)
        {
            var buildStep = 0;

            // ── 1. 参数校验：补丁不依赖 profile（不写 StreamingAssets），但 env / channel / deploy 必须给 ──
            var environment = MvxBatchValidator.EnsureEnvironment(args.Environment);
            var channel = MvxBatchValidator.EnsureChannel(args.Channel);

            if (string.IsNullOrWhiteSpace(args.Deploy))
                throw new ArgumentException(
                    "补丁包必须指定 -deploy（本地 CDN 根目录），否则构建出来的资源无处落地。");

            var resPackage = (args.ResPackage ?? MvxAssetBundleBuilder.RootPackageName).Trim();
            if (string.Equals(resPackage, "all", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException(
                    "-res-package all 暂不支持：每个包要各自构建并递增版本号，请分多次调用。");

            if (!MvxAssetBundleBuilder.HasPackage(resPackage))
                throw new InvalidOperationException(
                    $"资源包 '{resPackage}' 不在 YooAsset 收集器配置里。\n" +
                    $"可用包：{string.Join(", ", MvxAssetBundleBuilder.GetAllPackageNames())}");

            if (!string.IsNullOrWhiteSpace(args.Version) && !MvxAssetBundleBuilder.IsValidVersion(args.Version))
                throw new ArgumentException(
                    $"版本号含非法字符：'{args.Version}'。只允许字母、数字、点、下划线、短横线。");

            var target = EditorUserBuildSettings.activeBuildTarget;
            StepLog(ref buildStep, $"校验命令行输入参数（package={resPackage}, target={target}）");

            // ── 2. 对齐构建开关，必须与出包时一致 ──
            EditorUserBuildSettings.development = args.Development;
            StepLog(ref buildStep, $"完成：对齐构建开关，(development={args.Development})");

            // ── 3. 热更程序集：补丁必须重新生成，否则 dll 与本次资源/代码不一致 ──
            if (!MvxAssemblyGeneratorService.Generate(target, args.Development))
                throw new InvalidOperationException("热更程序集生成失败，详见日志。");
            StepLog(ref buildStep, $"完成：热更程序集已生成：{MvxAssemblyGeneratorService.DefaultOutputFolder}");

            // ── 4. 构建补丁：copyOption=None，绝不改动 StreamingAssets 首包基线 ──
            var build = MvxAssetBundleBuilder.BuildCore(
                packageName: resPackage,
                clearBuildCache: false,
                copyOption: EBundledCopyOption.None,
                copyParams: string.Empty,
                packageVersion: args.Version,
                buildOutputRoot: null,
                persistVersionFile: true,
                out var resVersion);

            var outputDir = build.OutputPackageDirectory;
            var totalBundles = CountBundles(outputDir);
            StepLog(ref buildStep,
                $"补丁资源构建完成：package={resPackage}, resVersion={resVersion}, " +
                $"bundle={totalBundles}, 输出={outputDir}");

            if (totalBundles == 0)
                throw new InvalidOperationException(
                    $"补丁内容为空：{outputDir} 下没有任何 bundle。" +
                    "请确认收集器配置正确，或本次确实有资源改动。");

            // ── 5. 部署到 CDN：{deploy}/resources/{environment}/{platform}/{package} ──
            var platform = ToPlatformFolder(target);
            var deployDir = BuildDeployDir(args.Deploy, environment, platform, resPackage);

            var stats = DeployToLocalCdn(outputDir, deployDir, resVersion, resPackage);
            StepLog(ref buildStep,
                $"部署完成：{deployDir}（新增 {stats.Copied} / 跳过 {stats.Skipped}，" +
                $"{stats.Bytes / 1024f / 1024f:F2} MB，resVersion={resVersion}）");

            // ── 6. 归档发布记录（只复制清单三件套）──
            var record = MvxReleaseArchive.Archive(
                sourceDir: outputDir,
                deployDir: deployDir,
                channel: channel,
                environment: environment,
                platform: platform,
                buildTarget: target,
                version: resVersion,
                development: args.Development,
                packageName: resPackage);
            StepLog(ref buildStep, $"发布记录已归档：{record}");

            Debug.Log(
                $"{LogTag} 补丁包完成：package={resPackage}, resVersion={resVersion}, " +
                $"env={environment}, channel={channel}, platform={platform}, deploy={deployDir}");
            
            return new PatchBuildResult(outputDir, resVersion, totalBundles);
        }

        private static string GetBuiltinPackageRoot(string packageName)
            => Path.Combine(BundleBuilderHelper.GetStreamingAssetsRoot(), packageName);

        private static int CountBundles(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return 0;
            return Directory.EnumerateFiles(dir, "*.bundle", SearchOption.TopDirectoryOnly).Count()
                   + Directory.EnumerateFiles(dir, "*.rawfile", SearchOption.TopDirectoryOnly).Count();
        }

        private static void EnsureBuiltinBaseline(string packageName)
        {
            var versionFile = Path.Combine(
                GetBuiltinPackageRoot(packageName),
                YooAssetConfiguration.GetPackageVersionFileName(packageName));

            if (!File.Exists(versionFile))
                throw new InvalidOperationException(
                    $"跳过了资源构建，但 StreamingAssets 缺少首包基线：\n{versionFile}\n" +
                    "请去掉 -skip-res，或确认 -res-package 正确。");
        }
        
        private static void StepLog(ref int step, string message)
        {
            Debug.Log($"[Batch-({++step}/N)] {message}");
        }
        
        /// <summary>补丁构建结果，供编辑器窗口展示与定位输出目录。</summary>
        internal readonly struct PatchBuildResult
        {
            public readonly string OutputDirectory;
            public readonly string PackageVersion;
            public readonly int BundleCount;

            public PatchBuildResult(string outputDirectory, string packageVersion, int bundleCount)
            {
                OutputDirectory = outputDirectory;
                PackageVersion = packageVersion;
                BundleCount = bundleCount;
            }
        }

        internal static string ToPlatformFolder(BuildTarget target)
            => MvxPlatform.ToFolder(ToPlatformKind(target));

        internal static MvxPlatformKind ToPlatformKind(BuildTarget target) => target switch
        {
            BuildTarget.Android             => MvxPlatformKind.Android,
            BuildTarget.iOS                 => MvxPlatformKind.Ios,
            BuildTarget.WebGL               => MvxPlatformKind.WebGL,
            BuildTarget.StandaloneWindows64 => MvxPlatformKind.Windows,
            BuildTarget.StandaloneOSX       => MvxPlatformKind.MacOS,
            _ => throw new NotSupportedException($"平台 {target} 没有配置 CDN 目录名。"),
        };

        /// <summary>
        /// CDN 实际结构：{root}/resources/{environment}/{platform}/{packageName}
        /// 对应配置里的 resourcePathTemplate = "resources/{environment}/{platform}"。
        /// 注意：没有 channel 段。
        /// </summary>
        internal static string BuildDeployDir(
            string deployRoot, string environment, string platform, string packageName)
        {
            var root = Path.IsPathRooted(deployRoot)
                ? Path.GetFullPath(deployRoot)
                : Path.GetFullPath(Path.Combine(EditorPathUtility.GetProjectPath(), deployRoot));

            return Path.Combine(root, "resources", environment, platform, packageName);
        }

        private static readonly string[] BundlePatterns = { "*.bundle", "*.rawfile" };

        private readonly struct CdnDeployStats
        {
            public readonly int Copied;
            public readonly int Skipped;
            public readonly long Bytes;

            public CdnDeployStats(int copied, int skipped, long bytes)
            {
                Copied = copied;
                Skipped = skipped;
                Bytes = bytes;
            }
        }

        /// <summary>
        /// 顺序固定：① bundle → ② hash → ③ manifest → ④ 版本指针。
        /// 中途失败不会改写版本指针，客户端继续用旧版本。
        /// </summary>
        private static CdnDeployStats DeployToLocalCdn(
            string sourceDir, string deployDir, string resVersion, string packageName)
        {
            if (!Directory.Exists(sourceDir))
                throw new DirectoryNotFoundException($"资源构建输出目录不存在：{sourceDir}");

            var versionName  = YooAssetConfiguration.GetPackageVersionFileName(packageName);
            var hashName     = YooAssetConfiguration.GetPackageHashFileName(packageName, resVersion);
            var manifestName = YooAssetConfiguration.GetManifestBinaryFileName(packageName, resVersion);

            foreach (var name in new[] { versionName, hashName, manifestName })
            {
                var path = Path.Combine(sourceDir, name);
                if (!File.Exists(path))
                    throw new FileNotFoundException($"部署失败，缺少清单文件：{name}", path);
            }

            Directory.CreateDirectory(deployDir);

            var copied = 0;
            var skipped = 0;
            long bytes = 0;

            // ① bundle：HashName 命名即内容寻址，同名同大小直接跳过
            foreach (var pattern in BundlePatterns)
            {
                foreach (var src in Directory.EnumerateFiles(sourceDir, pattern, SearchOption.TopDirectoryOnly))
                {
                    var dst = Path.Combine(deployDir, Path.GetFileName(src));
                    var srcLength = new FileInfo(src).Length;

                    if (File.Exists(dst) && new FileInfo(dst).Length == srcLength)
                    {
                        skipped++;
                        continue;
                    }

                    File.Copy(src, dst, true);
                    copied++;
                    bytes += srcLength;
                }
            }

            // ② hash ③ manifest
            File.Copy(Path.Combine(sourceDir, hashName), Path.Combine(deployDir, hashName), true);
            File.Copy(Path.Combine(sourceDir, manifestName), Path.Combine(deployDir, manifestName), true);

            // ④ 版本指针最后写
            var versionSrc = Path.Combine(sourceDir, versionName);
            var versionDst = Path.Combine(deployDir, versionName);
            var tmp = versionDst + ".tmp";

            try
            {
                File.Copy(versionSrc, tmp, true);
                if (File.Exists(versionDst))
                    File.Replace(tmp, versionDst, null);
                else
                    File.Move(tmp, versionDst);
            }
            catch
            {
                if (File.Exists(versionDst)) File.Delete(versionDst);
                if (File.Exists(tmp)) File.Move(tmp, versionDst);
            }
            finally
            {
                if (File.Exists(tmp)) File.Delete(tmp);
            }

            return new CdnDeployStats(copied, skipped, bytes);
        }

        /// <summary>
        /// 占位标签：addressableTags 为空时用它走 ClearAndCopyByTags，
        /// 效果是“清空首包目录 + 只拷清单和 catalog”，不拷贝任何 bundle。
        /// </summary>
        internal const string ManifestOnlyTag = "__none__";

        private static string[] NormalizeTags(string[] tags)
            => (tags ?? Array.Empty<string>())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Select(t => t.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToArray();

        /// <summary>
        /// 非空 → 拼成 ';' 分隔的 tag 列表；空 → 返回占位标签（首包只带清单）。
        /// </summary>
        private static string ResolveCopyParams(MvxBuildProfile profile, string[] tags, string resPackage)
        {
            var available = BundleCollectorSettingData.Setting?.GetPackageAllTags(resPackage) ?? new List<string>();

            if (tags.Length == 0)
            {
                if (available.Contains(ManifestOnlyTag))
                    throw new InvalidOperationException(
                        $"收集器里存在保留标签 '{ManifestOnlyTag}'，请改名（它用于“首包只带清单”）。");

                Debug.Log($"{LogTag} profile '{profile.name}' 的 addressableTags 为空：" +
                          "首包只内置清单，所有资源走 CDN。");
                return ManifestOnlyTag;
            }

            var missing = tags.Where(t => !available.Contains(t)).ToArray();
            if (missing.Length > 0)
                throw new InvalidOperationException(
                    $"profile '{profile.name}' 的 addressableTags 在资源包 '{resPackage}' 里不存在：" +
                    $"{string.Join(", ", missing)}\n可用标签：{string.Join(", ", available)}");

            return string.Join(";", tags);
        }


    }
}
