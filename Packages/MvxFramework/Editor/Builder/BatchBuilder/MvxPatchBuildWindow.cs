#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using YooAsset.Editor;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// 资源包构建窗口：
    ///  - 补丁包：复用 MvxBatchBuilder.BuildPatchCore，与 CI 完全同一条实现；
    ///  - 首包：先重生成热更程序集，再用 MvxAssetBundleBuilder.BuildCore 写入 StreamingAssets 基线。
    /// </summary>
    public sealed class MvxPatchBuildWindow : EditorWindow
    {
        private enum EBuildKind
        {
            Patch = 0,
            FirstPackage = 1,
        }

        private enum ECopyMode
        {
            ByTags = 0,
            All = 1,
            ManifestOnly = 2,
        }

        private const string PrefKind = "Mvx.PatchBuild.Kind";
        private const string PrefPackage = "Mvx.PatchBuild.Package";
        private const string PrefEnv = "Mvx.PatchBuild.Environment";
        private const string PrefChannel = "Mvx.PatchBuild.Channel";
        private const string PrefDeploy = "Mvx.PatchBuild.Deploy";
        private const string PrefDevelopment = "Mvx.PatchBuild.Development";
        private const string PrefCopyMode = "Mvx.PatchBuild.CopyMode";
        private const string PrefTags = "Mvx.PatchBuild.Tags";

        private static readonly string[] KindLabels =
            { "补丁包", "首包（写入 StreamingAssets）" };

        private static readonly string[] CopyModeLabels =
            { "按标签内置", "全量内置", "只带清单" };

        private EBuildKind _kind;
        private ECopyMode _copyMode = ECopyMode.ByTags;

        private string[] _packages = Array.Empty<string>();
        private int _packageIndex;
        private int _envIndex;
        private string _channel = string.Empty;
        private string _deployRoot = string.Empty;
        private string _version = string.Empty;
        private string _tags = "base;lang;zh_CN";
        private bool _development;

        private Vector2 _scroll;
        private bool _building;

        private bool IsFirstPackage => _kind == EBuildKind.FirstPackage;

        private string CurrentPackage => _packages.Length > 0
            ? _packages[_packageIndex]
            : MvxAssetBundleBuilder.RootPackageName;

        [MenuItem(MvxEditorConstants.PatchBuildWindow, false, 201)]
        private static void Open()
        {
            var window = GetWindow<MvxPatchBuildWindow>(true, "资源包构建", true);
            window.minSize = new Vector2(580f, 540f);
        }

        private void OnEnable() => Reload();

        private void Reload()
        {
            _packages = MvxAssetBundleBuilder.GetAllPackageNames().ToArray();

            var lastPackage = EditorPrefs.GetString(PrefPackage, MvxAssetBundleBuilder.RootPackageName);
            _packageIndex = _packages.Length == 0
                ? 0
                : Mathf.Max(0, Array.IndexOf(_packages, lastPackage));

            var lastEnv = EditorPrefs.GetString(PrefEnv, "develop");
            _envIndex = Mathf.Max(0, Array.IndexOf(MvxBatchValidator.Environments, lastEnv));

            _kind = (EBuildKind)Mathf.Clamp(EditorPrefs.GetInt(PrefKind, 0), 0, 1);
            _copyMode = (ECopyMode)Mathf.Clamp(EditorPrefs.GetInt(PrefCopyMode, 0), 0, 2);

            _channel = EditorPrefs.GetString(PrefChannel, "official");
            _deployRoot = EditorPrefs.GetString(PrefDeploy, string.Empty);
            _tags = EditorPrefs.GetString(PrefTags, "base;lang;zh_CN");
            _development = EditorPrefs.GetBool(PrefDevelopment, false);
        }

        private void OnGUI()
        {
            if (Event.current.type == EventType.Layout)
                ReloadPackagesIfEmpty();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField("资源包构建", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                IsFirstPackage
                    ? "首包：会清空并重写 StreamingAssets/yoo/<Package>（含 BuiltinCatalog.bytes），"
                      + "并重新生成热更程序集；不打 Player，也不会自动部署到 CDN。"
                    : "补丁包：与 CI 的 MvxBatchBuilder.BuildPatch 共用同一条实现，"
                      + "只产出补丁目录并部署到 CDN，不会改动 StreamingAssets 首包基线。",
                MessageType.Info);

            using (new EditorGUI.DisabledScope(_building))
            {
                DrawKind();
                EditorGUILayout.Space(8f);
                DrawInputs();
                EditorGUILayout.Space(10f);
                DrawActions();
            }

            EditorGUILayout.EndScrollView();
        }

        /// <summary>窗口开着时可能在 YooAsset 里新增了包，允许刷新一次。</summary>
        private void ReloadPackagesIfEmpty()
        {
            if (_packages.Length > 0) return;
            _packages = MvxAssetBundleBuilder.GetAllPackageNames().ToArray();
            _packageIndex = 0;
        }

        private void DrawKind()
        {
            EditorGUILayout.LabelField("构建类型", EditorStyles.boldLabel);
            _kind = (EBuildKind)GUILayout.Toolbar((int)_kind, KindLabels);
        }

        private void DrawInputs()
        {
            if (_packages.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    "YooAsset 收集器里没有任何资源包，请先在 YooAsset > AssetBundle Collector 配置。",
                    MessageType.Error);
                return;
            }

            var target = EditorUserBuildSettings.activeBuildTarget;
            EditorGUILayout.LabelField("当前平台", target.ToString());
            EditorGUILayout.LabelField("最近构建版本", MvxAssetBundleBuilder.GetLastVersion(CurrentPackage));

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("资源", EditorStyles.boldLabel);
            _packageIndex = EditorGUILayout.Popup("Package", _packageIndex, _packages);

            if (!IsFirstPackage)
            {
                _envIndex = EditorGUILayout.Popup("环境 (env)", _envIndex, MvxBatchValidator.Environments);
                _channel = EditorGUILayout.TextField("渠道 (channel)", _channel);
            }

            EditorGUILayout.Space(6f);

            if (IsFirstPackage)
                DrawFirstPackageInputs();
            else
                DrawPatchInputs();

            _version = EditorGUILayout.TextField("版本号 (留空=自动)", _version);
            _development = EditorGUILayout.Toggle("Development", _development);

            if (!string.IsNullOrWhiteSpace(_version) && !MvxAssetBundleBuilder.IsValidVersion(_version))
                EditorGUILayout.HelpBox(
                    "版本号只允许字母、数字、点、下划线、短横线。", MessageType.Warning);
        }

        private void DrawFirstPackageInputs()
        {
            EditorGUILayout.LabelField("首包", EditorStyles.boldLabel);

            _copyMode = (ECopyMode)EditorGUILayout.Popup("内置策略", (int)_copyMode, CopyModeLabels);

            using (new EditorGUI.DisabledScope(_copyMode != ECopyMode.ByTags))
                _tags = EditorGUILayout.TextField("标签 (tags)", _tags);

            EditorGUILayout.LabelField("写入到", PreviewStreamingAssetsDir());

            if (_copyMode == ECopyMode.ByTags)
            {
                var unknown = GetUnknownTags();
                if (unknown.Length > 0)
                    EditorGUILayout.HelpBox(
                        $"资源包 '{CurrentPackage}' 里没有这些标签：{string.Join(", ", unknown)}",
                        MessageType.Warning);
            }

            EditorGUILayout.HelpBox(
                "首包产物同时保留在 Bundles/<Target>/<Package>/<Version>，需要联网热更时请自行上传该版本目录。",
                MessageType.None);
        }

        private void DrawPatchInputs()
        {
            EditorGUILayout.LabelField("输出", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                _deployRoot = EditorGUILayout.TextField("CDN 根目录 (deploy)", _deployRoot);
                if (GUILayout.Button("...", GUILayout.Width(30f)))
                {
                    var picked = EditorUtility.OpenFolderPanel(
                        "选择本地 CDN 根目录", _deployRoot, string.Empty);
                    if (!string.IsNullOrEmpty(picked))
                        _deployRoot = picked.Replace('\\', '/');
                }
            }

            EditorGUILayout.LabelField("部署到", PreviewDeployDir());
        }

        private void DrawActions()
        {
            using (new EditorGUI.DisabledScope(_building || _packages.Length == 0))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(IsFirstPackage ? "开始构建首包" : "开始构建补丁", GUILayout.Height(30f)))
                        StartBuild();

                    if (GUILayout.Button("打开输出根目录", GUILayout.Height(30f), GUILayout.Width(140f)))
                    {
                        var root = Path.Combine(
                            BundleBuilderHelper.GetDefaultBuildOutputRoot(),
                            EditorUserBuildSettings.activeBuildTarget.ToString());
                        if (Directory.Exists(root)) EditorUtility.RevealInFinder(root);
                    }
                }
            }

            if (_building)
                EditorGUILayout.HelpBox("正在构建（同步执行，界面会卡住），请勿关闭窗口。", MessageType.Warning);
        }

        // ───────────────── 路径预览 ─────────────────

        private string PreviewDeployDir()
        {
            if (string.IsNullOrWhiteSpace(_deployRoot))
                return "(未设置)";

            return MvxBatchBuilder.BuildDeployDir(
                _deployRoot,
                MvxBatchValidator.Environments[_envIndex],
                MvxBatchBuilder.ToPlatformFolder(EditorUserBuildSettings.activeBuildTarget),
                CurrentPackage).Replace('\\', '/');
        }

        private string PreviewStreamingAssetsDir()
            => Path.Combine(BundleBuilderHelper.GetStreamingAssetsRoot(), CurrentPackage)
                   .Replace('\\', '/');

        // ───────────────── 入口分发 ─────────────────

        private void StartBuild()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorUtility.DisplayDialog("资源包构建", "Unity 正在编译或刷新资源，请稍后再试。", "确定");
                return;
            }

            if (_packages.Length == 0)
            {
                EditorUtility.DisplayDialog("资源包构建", "YooAsset 收集器里没有任何资源包。", "确定");
                return;
            }

            if (IsFirstPackage)
                StartFirstPackageBuild();
            else
                StartPatchBuild();
        }

        // ───────────────── 补丁包 ─────────────────

        private void StartPatchBuild()
        {
            string environment, channel, package;
            try
            {
                environment = MvxBatchValidator.EnsureEnvironment(MvxBatchValidator.Environments[_envIndex]);
                channel = MvxBatchValidator.EnsureChannel(_channel);

                if (string.IsNullOrWhiteSpace(_deployRoot))
                    throw new ArgumentException(
                        "补丁包必须指定部署目录（对应 -deploy），否则产物无处落地。");

                package = CurrentPackage;
                if (!MvxAssetBundleBuilder.HasPackage(package))
                    throw new InvalidOperationException(
                        $"资源包 '{package}' 不在 YooAsset 收集器配置里。");

                if (!string.IsNullOrWhiteSpace(_version) && !MvxAssetBundleBuilder.IsValidVersion(_version))
                    throw new ArgumentException(
                        $"版本号含非法字符：'{_version}'。只允许字母、数字、点、下划线、短横线。");
            }
            catch (Exception ex)
            {
                EditorUtility.DisplayDialog("参数错误", ex.Message, "确定");
                return;
            }

            var versionText = string.IsNullOrWhiteSpace(_version) ? "(自动)" : _version.Trim();
            var tip =
                $"package = {package}\n" +
                $"env     = {environment}\n" +
                $"channel = {channel}\n" +
                $"version = {versionText}\n" +
                $"target  = {EditorUserBuildSettings.activeBuildTarget}\n" +
                $"deploy  = {PreviewDeployDir()}\n\n" +
                "构建不会改动 StreamingAssets 首包基线。是否继续？";

            if (!EditorUtility.DisplayDialog("构建补丁包", tip, "开始构建", "取消"))
                return;

            SavePrefs();

            var args = MvxBatchCommandArgs.CreateForPatch(
                environment: environment,
                channel: channel,
                deploy: _deployRoot,
                resPackage: package,
                version: _version,
                development: _development);

            _building = true;
            Repaint();
            try
            {
                // 注意：这里调用的是 BuildPatchCore，不是 BuildPatch，
                // 否则 Run() 里的 EditorApplication.Exit(1) 会直接关掉 Unity。
                var result = MvxBatchBuilder.BuildPatchCore(args);

                var ok = EditorUtility.DisplayDialog(
                    "构建完成",
                    $"版本号：{result.PackageVersion}\n" +
                    $"bundle：{result.BundleCount} 个\n" +
                    $"输出：{result.OutputDirectory}\n" +
                    $"已部署到：{PreviewDeployDir()}",
                    "打开输出目录", "关闭");

                if (ok && !string.IsNullOrEmpty(result.OutputDirectory))
                    EditorUtility.RevealInFinder(result.OutputDirectory);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] 补丁构建失败：{ex}");
                EditorUtility.DisplayDialog("构建失败", ex.Message, "确定");
            }
            finally
            {
                _building = false;
                Repaint();
            }
        }

        // ───────────────── 首包 ─────────────────

        private void StartFirstPackageBuild()
        {
            var package = CurrentPackage;

            if (!MvxAssetBundleBuilder.HasPackage(package))
            {
                EditorUtility.DisplayDialog("参数错误",
                    $"资源包 '{package}' 不在 YooAsset 收集器配置里。", "确定");
                return;
            }

            if (!string.IsNullOrWhiteSpace(_version) && !MvxAssetBundleBuilder.IsValidVersion(_version))
            {
                EditorUtility.DisplayDialog("参数错误",
                    $"版本号含非法字符：'{_version}'。只允许字母、数字、点、下划线、短横线。", "确定");
                return;
            }

            EBundledCopyOption copyOption;
            string copyParams;
            string copySummary;

            switch (_copyMode)
            {
                case ECopyMode.All:
                    copyOption = EBundledCopyOption.ClearAndCopyAll;
                    copyParams = string.Empty;
                    copySummary = "全量内置";
                    break;

                case ECopyMode.ManifestOnly:
                    copyOption = EBundledCopyOption.ClearAndCopyByTags;
                    copyParams = MvxBatchBuilder.ManifestOnlyTag;
                    copySummary = "只带清单（资源全走 CDN）";
                    break;

                default:
                    var tags = ParseTags(_tags);
                    if (tags.Length == 0)
                    {
                        EditorUtility.DisplayDialog("参数错误",
                            "按标签内置时至少要填一个标签，例如 base;lang;zh_CN。", "确定");
                        return;
                    }

                    var unknown = GetUnknownTags();
                    if (unknown.Length > 0)
                    {
                        EditorUtility.DisplayDialog("参数错误",
                            $"资源包 '{package}' 里没有这些标签：{string.Join(", ", unknown)}", "确定");
                        return;
                    }

                    copyOption = EBundledCopyOption.ClearAndCopyByTags;
                    copyParams = string.Join(";", tags);
                    copySummary = $"按标签内置：{copyParams}";
                    break;
            }

            var versionText = string.IsNullOrWhiteSpace(_version) ? "(自动)" : _version.Trim();
            var tip =
                $"package = {package}\n" +
                $"version = {versionText}\n" +
                $"target  = {EditorUserBuildSettings.activeBuildTarget}\n" +
                $"开发标志 = {(_development ? "开" : "关")}\n" +
                $"策略    = {copySummary}\n" +
                $"写入    = {PreviewStreamingAssetsDir()}\n\n" +
                "这会清空并重写首包基线（StreamingAssets），下次出包将内置这批资源。是否继续？";

            if (!EditorUtility.DisplayDialog("构建首包", tip, "开始构建", "取消"))
                return;

            SavePrefs();

            _building = true;
            Repaint();
            try
            {
                var target = EditorUserBuildSettings.activeBuildTarget;

                // 首包里包含 Collectors 的 Assemblies（PackRawFile），
                // 必须先重生成热更程序集，否则内置的是上一次的 dll。
                EditorUserBuildSettings.development = _development;
                if (!MvxAssemblyGeneratorService.Generate(target, _development))
                    throw new InvalidOperationException("热更程序集生成失败，详见日志。");

                var buildResult = MvxAssetBundleBuilder.BuildCore(
                    packageName: package,
                    clearBuildCache: false,
                    copyOption: copyOption,
                    copyParams: copyParams,
                    packageVersion: string.IsNullOrWhiteSpace(_version) ? null : _version.Trim(),
                    buildOutputRoot: null,
                    persistVersionFile: true,
                    out var builtVersion);

                var builtinDir = Path.Combine(BundleBuilderHelper.GetStreamingAssetsRoot(), package);

                Debug.Log($"[Mvx] 首包构建完成：package={package}, version={builtVersion}, " +
                          $"builtin={builtinDir}, output={buildResult.OutputPackageDirectory}");

                var ok = EditorUtility.DisplayDialog(
                    "首包构建完成",
                    $"版本号：{builtVersion}\n" +
                    $"策略：{copySummary}\n" +
                    $"首包目录：{builtinDir.Replace('\\', '/')}\n" +
                    $"版本目录：{buildResult.OutputPackageDirectory}\n\n" +
                    "把 MvxBootstrapHost 的 resourcePlayMode 切到 Offline / Host 即可验证。",
                    "打开首包目录", "关闭");

                if (ok && Directory.Exists(builtinDir))
                    EditorUtility.RevealInFinder(builtinDir);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Mvx] 首包构建失败：{ex}");
                EditorUtility.DisplayDialog("构建失败", ex.Message, "确定");
            }
            finally
            {
                _building = false;
                Repaint();
            }
        }

        // ───────────────── 工具 ─────────────────

        private static string[] ParseTags(string tags)
            => (tags ?? string.Empty)
                .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => t.Length > 0)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

        private string[] GetUnknownTags()
        {
            List<string> available =
                BundleCollectorSettingData.Setting?.GetPackageAllTags(CurrentPackage)
                ?? new List<string>();

            return ParseTags(_tags).Where(t => !available.Contains(t)).ToArray();
        }

        private void SavePrefs()
        {
            EditorPrefs.SetInt(PrefKind, (int)_kind);
            EditorPrefs.SetInt(PrefCopyMode, (int)_copyMode);
            EditorPrefs.SetString(PrefPackage, CurrentPackage);
            EditorPrefs.SetString(PrefEnv, MvxBatchValidator.Environments[_envIndex]);
            EditorPrefs.SetString(PrefChannel, _channel);
            EditorPrefs.SetString(PrefDeploy, _deployRoot);
            EditorPrefs.SetString(PrefTags, _tags);
            EditorPrefs.SetBool(PrefDevelopment, _development);
        }
    }
}
