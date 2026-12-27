#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using MvxCross.Contracts;
using MvxFramework.Runtime.Bootstrap;
using MvxGame.Editor.Builder;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using Assembly = System.Reflection.Assembly;

namespace MvxFramework.Editor.Bootstrap
{
    /// <summary>启动配置编辑窗口：生成 / 修改 Assets/Resources/BootConfig.json。</summary>
    public sealed class MvxBootConfigWindow : EditorWindow
    {
        private enum AssemblyGroup
        {
            Project,
            Package,
            Other,
            Missing,
        }

        private sealed class AssemblyCandidate
        {
            public string Name = "";
            public AssemblyGroup Group;
        }

        [Serializable]
        private sealed class AsmdefInfo
        {
            public string name = "";
        }

        private static readonly string ConfigAssetPath = "Assets/Resources/" + MvxBootConfig.DefaultFileName;
        private static readonly string LegacyAssetPath = "Assets/Resources/BootConfig.asset";
        private static readonly string[] PlayModeOptions =
        {
            "OfflinePlayMode",
            "HostPlayMode",
            "WebPlayMode",
            "EditorSimulateMode",
        };
        private static readonly string[] PlayModePopupOptions = PlayModeOptions.Concat(new[] { "(自定义)" }).ToArray();
        private static readonly string[] BuiltinProjectAssemblyNames =
        {
            "Assembly-CSharp",
            "Assembly-CSharp-firstpass",
        };

        private MvxBootConfig _config = new();
        private bool _dirty;
        private bool _selectingAssemblies;
        private string _status = "";
        private MessageType _statusType = MessageType.Info;
        private List<string> _errors = new();
        private Vector2 _scroll;
        private List<AssemblyCandidate> _candidates = new();
        private string[] _workingHotAssemblyNames = Array.Empty<string>();

        private string[] ActiveHotAssemblyNames =>
            _selectingAssemblies ? _workingHotAssemblyNames : _config.hotAssemblyNames;

        [MenuItem(MvxEditorConstants.BootConfigWindow, false, 201)]
        private static void Open()
        {
            var window = GetWindow<MvxBootConfigWindow>(true, "启动配置", true);
            window.minSize = new Vector2(640f, 600f);
        }

        private void OnEnable()
        {
            Load();
            RefreshCandidates();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("启动配置（Resources/BootConfig.json）", EditorStyles.boldLabel);
            if (File.Exists(ConfigAssetPath))
            {
                EditorGUILayout.LabelField("文件", ConfigAssetPath);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    $"尚未生成配置文件：{ConfigAssetPath}。填好后点击“保存并生成”。",
                    MessageType.Info);
            }

            if (File.Exists(LegacyAssetPath))
            {
                EditorGUILayout.HelpBox(
                    $"检测到遗留资产 {LegacyAssetPath}（旧 ScriptableObject 版本）。" +
                    "运行时已不读取它，建议删除以免与 JSON 混淆。",
                    MessageType.Warning);
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));

            EditorGUI.BeginChangeCheck();
            DrawEntrySection();
            if (EditorGUI.EndChangeCheck())
            {
                _dirty = true;
            }

            EditorGUILayout.Space();

            EditorGUI.BeginChangeCheck();
            DrawResourceSection();
            EditorGUILayout.Space();
            DrawRuntimeSection();
            if (EditorGUI.EndChangeCheck())
            {
                _dirty = true;
            }

            EditorGUILayout.EndScrollView();

            if (!_selectingAssemblies)
            {
                EditorGUILayout.Space();
                DrawBottomBar();
            }

            if (_dirty)
            {
                EditorGUILayout.HelpBox("有未保存的修改。", MessageType.Warning);
            }

            if (!string.IsNullOrEmpty(_status))
            {
                EditorGUILayout.HelpBox(_status, _statusType);
            }

            foreach (var error in _errors)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
            }
        }

        private void DrawBottomBar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("保存并生成"))
                {
                    Save();
                }

                if (GUILayout.Button("校验"))
                {
                    ValidateAndReport();
                }

                if (GUILayout.Button("重新加载"))
                {
                    Reload();
                }

                using (new EditorGUI.DisabledScope(!File.Exists(ConfigAssetPath)))
                {
                    if (GUILayout.Button("定位文件"))
                    {
                        PingFile();
                    }
                }
            }
        }

        private void DrawRefreshField(string label, string tip, string? value, Action refresh)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.TextField(new GUIContent(label, tip), value ?? "");
                }

                if (GUILayout.Button("刷新", GUILayout.Width(60)))
                {
                    refresh();
                    GUI.FocusControl(null);
                }
            }
        }

        private void DrawAssetField<T>(string label, string tip, string value, Action<string> apply)
            where T : UnityEngine.Object
        {
            var current = string.IsNullOrWhiteSpace(value) ? null : Resources.Load<T>(value);
            var next = EditorGUILayout.ObjectField(new GUIContent(label, tip), current, typeof(T), false) as T;
            if (next == current)
            {
                return;
            }

            if (next == null)
            {
                apply("");
                return;
            }

            var assetPath = AssetDatabase.GetAssetPath(next);
            var resourcePath = ToResourcesPath(assetPath);
            if (string.IsNullOrEmpty(resourcePath))
            {
                _status = $"{label}必须放在 Assets/Resources 下：{assetPath}";
                _statusType = MessageType.Error;
                return;
            }

            apply(resourcePath);
        }

        private void RefreshAppEntryType()
        {
            _errors.Clear();

            var hotAssemblies = new HashSet<string>(ActiveHotAssemblyNames, StringComparer.OrdinalIgnoreCase);
            var candidates = new List<string>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!hotAssemblies.Contains(assembly.GetName().Name ?? ""))
                {
                    continue;
                }

                foreach (var type in GetLoadableTypes(assembly))
                {
                    if (!type.IsAbstract && !type.IsInterface && !type.IsGenericTypeDefinition &&
                        typeof(IMvxUnityAppEntry).IsAssignableFrom(type))
                    {
                        candidates.Add(type.FullName ?? type.Name);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                if (!string.IsNullOrEmpty(_config.appEntryTypeFullName))
                {
                    _config.appEntryTypeFullName = "";
                    _dirty = true;
                }

                _status = "热更程序集中未找到实现 IMvxUnityAppEntry 的类型。";
                _statusType = MessageType.Error;
                return;
            }

            candidates.Sort(StringComparer.Ordinal);
            var selected = candidates.Contains(_config.appEntryTypeFullName ?? "", StringComparer.Ordinal)
                ? _config.appEntryTypeFullName
                : candidates[0];
            if (!string.Equals(_config.appEntryTypeFullName, selected, StringComparison.Ordinal))
            {
                _config.appEntryTypeFullName = selected;
                _dirty = true;
            }

            _status = candidates.Count == 1
                ? $"已从热更程序集刷新 AppEntry：{selected}"
                : $"找到多个 AppEntry 类型，已选择 {selected}（候选：{string.Join(" / ", candidates)}）";
            _statusType = candidates.Count == 1 ? MessageType.Info : MessageType.Warning;
        }

        private void RefreshTableAssembly()
        {
            _errors.Clear();

            var hotAssemblies = new HashSet<string>(ActiveHotAssemblyNames, StringComparer.OrdinalIgnoreCase);
            var markerCandidates = new List<string>();
            var tbCandidates = new List<string>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var asmName = assembly.GetName().Name ?? "";
                if (!hotAssemblies.Contains(asmName))
                {
                    continue;
                }

                var hasTablesType = false;
                var hasTbType = false;
                foreach (var type in GetLoadableTypes(assembly))
                {
                    if (string.Equals(type.FullName, "cfg.Tables", StringComparison.Ordinal))
                    {
                        hasTablesType = true;
                    }

                    if (string.Equals(type.Namespace, "cfg", StringComparison.Ordinal) &&
                        type.Name.StartsWith("Tb", StringComparison.Ordinal))
                    {
                        hasTbType = true;
                    }

                    if (hasTablesType && hasTbType)
                    {
                        break;
                    }
                }

                if (hasTablesType)
                {
                    markerCandidates.Add(asmName);
                }
                else if (hasTbType)
                {
                    tbCandidates.Add(asmName);
                }
            }

            var candidates = markerCandidates.Count > 0 ? markerCandidates : tbCandidates;
            if (candidates.Count == 0)
            {
                if (!string.IsNullOrEmpty(_config.tableAssemblyName))
                {
                    _config.tableAssemblyName = "";
                    _dirty = true;
                }

                _status = "热更程序集中未找到配置表程序集（需要包含 cfg.Tables 或 cfg.Tb* 类型）。";
                _statusType = MessageType.Error;
                return;
            }

            candidates = candidates.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            candidates.Sort(StringComparer.Ordinal);
            var selected = candidates.Contains(_config.tableAssemblyName ?? "", StringComparer.OrdinalIgnoreCase)
                ? _config.tableAssemblyName
                : candidates[0];
            if (!string.Equals(_config.tableAssemblyName, selected, StringComparison.Ordinal))
            {
                _config.tableAssemblyName = selected;
                _dirty = true;
            }

            _status = candidates.Count == 1
                ? $"已从热更程序集刷新配置表程序集：{selected}"
                : $"找到多个配置表程序集，已选择 {selected}（候选：{string.Join(" / ", candidates)}）";
            _statusType = candidates.Count == 1 ? MessageType.Info : MessageType.Warning;
        }

        private void RefreshRootPackageName()
        {
            _errors.Clear();

            var packages = MvxAssetBundleBuilder.GetAllPackageNames();
            if (packages.Count == 0)
            {
                if (!string.IsNullOrEmpty(_config.rootPackageName))
                {
                    _config.rootPackageName = "";
                    _dirty = true;
                }

                _status = "YooAsset 收集器中没有任何资源包，请先在 AssetBundle Collector 中创建资源包。";
                _statusType = MessageType.Error;
                return;
            }

            var candidates = packages.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var current = _config.rootPackageName ?? "";
            var rootName = MvxAssetBundleBuilder.RootPackageName;
            var rootCandidate = candidates.FirstOrDefault(
                p => string.Equals(p, rootName, StringComparison.OrdinalIgnoreCase));
            var currentCandidate = candidates.FirstOrDefault(
                p => string.Equals(p, current, StringComparison.OrdinalIgnoreCase));
            var selected = rootCandidate ?? currentCandidate ?? candidates[0];
            if (!string.Equals(_config.rootPackageName, selected, StringComparison.Ordinal))
            {
                _config.rootPackageName = selected;
                _dirty = true;
            }

            var ambiguous = candidates.Count > 1 && rootCandidate == null;
            _status = ambiguous
                ? $"找到多个资源包且没有 {rootName}，已选择 {selected}（候选：{string.Join(" / ", candidates)}）"
                : $"已从 YooAsset 收集器刷新资源包名：{selected}";
            _statusType = ambiguous ? MessageType.Warning : MessageType.Info;
        }

        private void DrawEntrySection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            _config.hotAssemblyNames ??= Array.Empty<string>();
            if (!_selectingAssemblies)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField("当前热更程序集（按依赖顺序）", EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("程序集选择", GUILayout.Width(100)))
                    {
                        EnterAssemblySelection();
                    }
                }

                if (_config.hotAssemblyNames.Length == 0)
                {
                    EditorGUILayout.HelpBox("尚未选择热更程序集。", MessageType.None);
                }
                else
                {
                    for (var i = 0; i < _config.hotAssemblyNames.Length; i++)
                    {
                        EditorGUILayout.LabelField($"[{i}] {_config.hotAssemblyNames[i]}");
                    }
                }
            }
            else
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField("程序集选择", EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("刷新程序集列表", GUILayout.Width(110)))
                    {
                        RefreshCandidates();
                        GUI.FocusControl(null);
                    }

                    if (GUILayout.Button("保存程序集", GUILayout.Width(110)))
                    {
                        SaveAssemblies();
                    }

                    if (GUILayout.Button("取消选择", GUILayout.Width(90)))
                    {
                        CancelAssemblySelection();
                    }
                }

                EditorGUILayout.Space(2);

                DrawAssemblyGroup("项目程序集（Assets）", AssemblyGroup.Project);
                DrawAssemblyGroup("包程序集（Packages）", AssemblyGroup.Package);
                DrawAssemblyGroup("其他运行时程序集", AssemblyGroup.Other);
                DrawAssemblyGroup("已配置但当前工程未找到", AssemblyGroup.Missing);
            }

            EditorGUILayout.Space(2);

            EditorGUILayout.LabelField("应用与程序集", EditorStyles.boldLabel);

            DrawRefreshField(
                "AppEntry 类型全名",
                "自动从热更程序集查找实现 IMvxUnityAppEntry 的类型（不可编辑）",
                _config.appEntryTypeFullName ?? "",
                RefreshAppEntryType);
            DrawRefreshField(
                "配置表程序集",
                "自动从热更程序集中查找配置表代码所在程序集（不可编辑，可留空）",
                _config.tableAssemblyName ?? "",
                RefreshTableAssembly);

            EditorGUILayout.EndVertical();
        }

        private void EnterAssemblySelection()
        {
            _workingHotAssemblyNames = _config.hotAssemblyNames.ToArray();
            _selectingAssemblies = true;
            _errors.Clear();

            RefreshCandidates();

            _status = "请勾选热更程序集，完成后点击上方“保存程序集”。";
            _statusType = MessageType.Info;
        }

        private void CancelAssemblySelection()
        {
            _workingHotAssemblyNames = Array.Empty<string>();
            _selectingAssemblies = false;
            _errors.Clear();

            _status = "已取消程序集选择。";
            _statusType = MessageType.Info;
            GUI.FocusControl(null);
        }

        private void SaveAssemblies()
        {
            var sorted = SortHotAssemblyNames(_workingHotAssemblyNames);
            var knownAssemblies = GetKnownAssemblyNames();

            _errors.Clear();
            foreach (var asmName in sorted)
            {
                if (!knownAssemblies.Contains(asmName))
                {
                    _errors.Add($"热更程序集不在当前编译结果中：{asmName}");
                }
            }

            if (_errors.Count > 0)
            {
                _status = $"程序集保存失败（{_errors.Count} 项）";
                _statusType = MessageType.Error;
                return;
            }

            if (File.Exists(ConfigAssetPath))
            {
                try
                {
                    var disk = JsonUtility.FromJson<MvxBootConfig>(File.ReadAllText(ConfigAssetPath))
                        ?? throw new InvalidOperationException("配置文件解析结果为空。");

                    Normalize(disk);
                    disk.hotAssemblyNames = sorted;

                    File.WriteAllText(
                        ConfigAssetPath,
                        JsonUtility.ToJson(disk, true),
                        new UTF8Encoding(false));

                    AssetDatabase.Refresh();
                    AssetDatabase.ImportAsset(ConfigAssetPath, ImportAssetOptions.ForceUpdate);

                    _config.hotAssemblyNames = sorted;
                    _workingHotAssemblyNames = Array.Empty<string>();
                    _selectingAssemblies = false;

                    _dirty = !string.Equals(
                        SerializeConfig(_config),
                        SerializeConfig(disk),
                        StringComparison.Ordinal);

                    _status = $"热更程序集已保存到 {ConfigAssetPath}（其他配置未改动）。";
                    _statusType = MessageType.Info;
                    Debug.Log($"[Mvx] BootConfig.hotAssemblyNames 已写入 {ConfigAssetPath}");
                    return;
                }
                catch (Exception ex)
                {
                    _status = $"保存程序集失败：{ex.Message}";
                    _statusType = MessageType.Error;
                    return;
                }
            }

            _config.hotAssemblyNames = sorted;
            _workingHotAssemblyNames = Array.Empty<string>();
            _selectingAssemblies = false;
            _dirty = true;
            _status = "已应用程序集选择；配置文件尚未生成，请填写配置后点击“保存并生成”写入文件。";
            _statusType = MessageType.Info;
        }

        private void DrawAssemblyGroup(string groupTitle, AssemblyGroup group)
        {
            var items = _candidates
                .Where(c => c.Group == group)
                .ToList();

            if (items.Count == 0)
            {
                return;
            }

            var selectedCount = items.Count(c => IsSelected(c.Name));
            EditorGUILayout.LabelField($"{groupTitle}（已选 {selectedCount}/{items.Count}）", EditorStyles.boldLabel);
            foreach (var candidate in items)
            {
                DrawCandidateRow(candidate);
            }
        }

        private void DrawCandidateRow(AssemblyCandidate candidate)
        {
            var selected = IsSelected(candidate.Name);
            var label = candidate.Group == AssemblyGroup.Missing
                ? $"{candidate.Name}（当前工程未找到，保留原配置）"
                : candidate.Name;

            var next = EditorGUILayout.ToggleLeft(label, selected);
            if (next != selected)
            {
                SetSelected(candidate.Name, next);
            }
        }

        private bool IsSelected(string assemblyName) =>
            ActiveHotAssemblyNames.Any(x => string.Equals(x, assemblyName, StringComparison.OrdinalIgnoreCase));

        private void SetSelected(string assemblyName, bool selected)
        {
            var list = _workingHotAssemblyNames.ToList();

            if (selected)
            {
                if (!list.Any(x => string.Equals(x, assemblyName, StringComparison.OrdinalIgnoreCase)))
                {
                    list.Add(assemblyName);
                }
            }
            else
            {
                list.RemoveAll(x => string.Equals(x, assemblyName, StringComparison.OrdinalIgnoreCase));
            }

            _workingHotAssemblyNames = SortHotAssemblyNames(list);
        }

        private static string[] SortHotAssemblyNames(IEnumerable<string> rawNames)
        {
            var names = rawNames
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (names.Count <= 1)
            {
                return names.ToArray();
            }

            var references = GetAssemblyReferences();
            var selected = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
            var ordered = new List<string>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var roots = names
                .OrderBy(n => references.ContainsKey(n) ? 0 : 1)
                .ThenBy(n => n, StringComparer.Ordinal)
                .ToList();

            foreach (var rootName in roots)
            {
                Visit(rootName);
            }

            return ordered.ToArray();

            void Visit(string assemblyName)
            {
                if (!visited.Add(assemblyName))
                {
                    return;
                }

                if (references.TryGetValue(assemblyName, out var refs))
                {
                    foreach (var dependency in refs.OrderBy(d => d, StringComparer.Ordinal))
                    {
                        if (selected.Contains(dependency))
                        {
                            Visit(dependency);
                        }
                    }
                }

                ordered.Add(assemblyName);
            }
        }

        private static Dictionary<string, string[]> GetAssemblyReferences()
        {
            var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

            foreach (var assembly in CompilationPipeline.GetAssemblies(AssembliesType.Player))
            {
                if (string.IsNullOrWhiteSpace(assembly.name))
                {
                    continue;
                }

                result[assembly.name] = assembly.assemblyReferences
                    .Select(r => r.name)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToArray();
            }

            return result;
        }

        private void RefreshCandidates()
        {
            _candidates = new List<AssemblyCandidate>();

            var playerNames = new HashSet<string>(
                CompilationPipeline.GetAssemblies(AssembliesType.Player)
                    .Select(a => a.name)
                    .Where(n => !string.IsNullOrWhiteSpace(n)),
                StringComparer.OrdinalIgnoreCase);

            var discovered = new Dictionary<string, AssemblyGroup>(StringComparer.OrdinalIgnoreCase);

            foreach (var guid in AssetDatabase.FindAssets("t:asmdef", new[] { "Assets", "Packages" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                var asmName = ReadAsmdefName(path);
                if (string.IsNullOrWhiteSpace(asmName) || !playerNames.Contains(asmName))
                {
                    continue;
                }

                var group = path.StartsWith("Assets/", StringComparison.Ordinal)
                    ? AssemblyGroup.Project
                    : path.StartsWith("Packages/", StringComparison.Ordinal)
                        ? AssemblyGroup.Package
                        : AssemblyGroup.Other;

                if (!discovered.TryGetValue(asmName, out var existing) || group < existing)
                {
                    discovered[asmName] = group;
                }
            }

            foreach (var builtin in BuiltinProjectAssemblyNames)
            {
                if (playerNames.Contains(builtin))
                {
                    discovered[builtin] = AssemblyGroup.Project;
                }
            }

            foreach (var pair in discovered
                         .OrderBy(p => p.Value)
                         .ThenBy(p => p.Key, StringComparer.Ordinal))
            {
                _candidates.Add(new AssemblyCandidate
                {
                    Name = pair.Key,
                    Group = pair.Value,
                });
            }

            var added = new HashSet<string>(discovered.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (var asmName in playerNames.OrderBy(n => n, StringComparer.Ordinal))
            {
                if (added.Add(asmName))
                {
                    _candidates.Add(new AssemblyCandidate
                    {
                        Name = asmName,
                        Group = AssemblyGroup.Other,
                    });
                }
            }

            foreach (var existing in ActiveHotAssemblyNames)
            {
                if (!string.IsNullOrWhiteSpace(existing) && added.Add(existing))
                {
                    _candidates.Add(new AssemblyCandidate
                    {
                        Name = existing,
                        Group = AssemblyGroup.Missing,
                    });
                }
            }
        }

        private static string ReadAsmdefName(string path)
        {
            try
            {
                var textAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                var json = textAsset != null ? textAsset.text : File.ReadAllText(path);
                var info = JsonUtility.FromJson<AsmdefInfo>(json);
                if (info != null && !string.IsNullOrWhiteSpace(info.name))
                {
                    return info.name.Trim();
                }
            }
            catch
            {
                // 解析失败时用文件名兜底
            }

            return Path.GetFileNameWithoutExtension(path);
        }

        private void DrawResourceSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("资源与引导", EditorStyles.boldLabel);

            DrawRefreshField(
                "资源包名",
                "自动从 YooAsset 收集器查找根资源包名（不可编辑）",
                _config.rootPackageName ?? "",
                RefreshRootPackageName);

            var mode = _config.resourcePlayMode ?? "";
            var currentIndex = Array.IndexOf(PlayModeOptions, mode);
            var popupIndex = currentIndex >= 0 ? currentIndex : PlayModeOptions.Length;
            var nextIndex = EditorGUILayout.Popup(
                new GUIContent("资源包模式", "仅编辑器内生效，打包后按平台自动决定"),
                popupIndex,
                PlayModePopupOptions);
            if (nextIndex != popupIndex)
            {
                _config.resourcePlayMode = nextIndex < PlayModeOptions.Length
                    ? PlayModeOptions[nextIndex]
                    : "";
                _dirty = true;
                GUI.FocusControl(null);
            }

            if (currentIndex < 0)
            {
                _config.resourcePlayMode = EditorGUILayout.TextField(
                    new GUIContent("  自定义模式"),
                    _config.resourcePlayMode ?? "");
            }

            DrawAssetField<GameObject>(
                "BootstrapView 预制体",
                "从 Project 中拖入 Assets/Resources 下的预制体",
                _config.bootstrapViewResource ?? "",
                v =>
                {
                    _config.bootstrapViewResource = v;
                    _dirty = true;
                });
            DrawAssetField<TextAsset>(
                "内置本地化资源",
                "从 Project 拖入 Assets/Resources 下的本地化 TextAsset（可留空）",
                _config.buildInLocalizationResource ?? "",
                v =>
                {
                    _config.buildInLocalizationResource = v;
                    _dirty = true;
                });

            EditorGUILayout.EndVertical();
        }

        private void DrawRuntimeSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField("运行时", EditorStyles.boldLabel);
            _config.fpsDisplay = EditorGUILayout.Toggle("显示 FPS", _config.fpsDisplay);
            _config.targetFrameRate = Mathf.Max(
                1,
                EditorGUILayout.IntField(new GUIContent("目标帧率"), _config.targetFrameRate));

            EditorGUILayout.EndVertical();
        }

        private void Reload()
        {
            if (_dirty && !EditorUtility.DisplayDialog(
                    "重新加载",
                    "有未保存的修改，确定丢弃并重新读取配置文件吗？",
                    "重新加载",
                    "取消"))
            {
                return;
            }

            Load();
            RefreshCandidates();
        }

        private void Load()
        {
            _errors.Clear();
            _selectingAssemblies = false;
            _workingHotAssemblyNames = Array.Empty<string>();

            try
            {
                if (!File.Exists(ConfigAssetPath))
                {
                    _config = new MvxBootConfig();
                    Normalize(_config);
                    _dirty = false;
                    _status = $"配置尚未生成：{ConfigAssetPath}";
                    _statusType = MessageType.Info;
                    return;
                }

                var config = JsonUtility.FromJson<MvxBootConfig>(File.ReadAllText(ConfigAssetPath))
                    ?? throw new InvalidOperationException("解析结果为空。");

                Normalize(config);
                var originalOrder = config.hotAssemblyNames.ToArray();

                _config = config;
                _config.hotAssemblyNames = SortHotAssemblyNames(_config.hotAssemblyNames);
                _dirty = !originalOrder.SequenceEqual(
                    _config.hotAssemblyNames,
                    StringComparer.OrdinalIgnoreCase);

                _status = _dirty
                    ? $"已读取 {ConfigAssetPath}，并已按依赖顺序重排热更程序集（保存时写回）。"
                    : $"已读取 {ConfigAssetPath}";
                _statusType = MessageType.Info;
            }
            catch (Exception ex)
            {
                _status = $"读取 {ConfigAssetPath} 失败：{ex.Message}";
                _statusType = MessageType.Error;
            }
        }

        private void Save()
        {
            Normalize(_config);
            _config.hotAssemblyNames = SortHotAssemblyNames(_config.hotAssemblyNames);
            if (!ValidateAndReport())
            {
                return;
            }

            try
            {
                var dir = Path.GetDirectoryName(ConfigAssetPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                File.WriteAllText(
                    ConfigAssetPath,
                    JsonUtility.ToJson(_config, true),
                    new UTF8Encoding(false));

                AssetDatabase.Refresh();
                AssetDatabase.ImportAsset(ConfigAssetPath, ImportAssetOptions.ForceUpdate);

                _dirty = false;
                _status = $"已写入 {ConfigAssetPath}";
                _statusType = MessageType.Info;
                Debug.Log($"[Mvx] BootConfig 已写入 {ConfigAssetPath}");
            }
            catch (Exception ex)
            {
                _status = $"写入失败：{ex.Message}";
                _statusType = MessageType.Error;
            }
        }

        private bool ValidateAndReport()
        {
            _errors = CollectErrors();
            var ok = _errors.Count == 0;
            _status = ok ? "校验通过" : $"校验失败（{_errors.Count} 项）";
            _statusType = ok ? MessageType.Info : MessageType.Error;
            return ok;
        }

        private List<string> CollectErrors()
        {
            var errors = new List<string>();
            Normalize(_config);

            if (string.IsNullOrWhiteSpace(_config.appEntryTypeFullName))
            {
                errors.Add("AppEntry 类型全名不能为空。");
            }
            else
            {
                var entryType = FindTypeByFullName(_config.appEntryTypeFullName);
                if (entryType == null)
                {
                    errors.Add($"找不到类型：{_config.appEntryTypeFullName}");
                }
                else if (!typeof(IMvxUnityAppEntry).IsAssignableFrom(entryType) || entryType.IsAbstract)
                {
                    errors.Add($"类型 {_config.appEntryTypeFullName} 未实现 IMvxUnityAppEntry。");
                }
            }

            if (string.IsNullOrWhiteSpace(_config.rootPackageName))
            {
                errors.Add("资源包名不能为空。");
            }
            else if (!MvxAssetBundleBuilder.HasPackage(_config.rootPackageName))
            {
                errors.Add($"资源包不在 YooAsset 收集器配置中：{_config.rootPackageName}");
            }

            if (string.IsNullOrWhiteSpace(_config.resourcePlayMode))
            {
                errors.Add("资源包模式不能为空。");
            }
            else if (Array.IndexOf(PlayModeOptions, _config.resourcePlayMode) < 0)
            {
                errors.Add($"资源包模式未知：'{_config.resourcePlayMode}'，允许值：{string.Join(" / ", PlayModeOptions)}");
            }

            if (string.IsNullOrWhiteSpace(_config.bootstrapViewResource))
            {
                errors.Add("BootstrapView 资源名不能为空。");
            }
            else if (Resources.Load<GameObject>(_config.bootstrapViewResource) == null)
            {
                errors.Add($"Resources 中找不到预制体：{_config.bootstrapViewResource}");
            }

            if (!string.IsNullOrWhiteSpace(_config.buildInLocalizationResource) &&
                Resources.Load<TextAsset>(_config.buildInLocalizationResource) == null)
            {
                errors.Add($"Resources 中找不到 TextAsset：{_config.buildInLocalizationResource}");
            }

            if (_config.targetFrameRate <= 0)
            {
                errors.Add("目标帧率必须大于 0。");
            }

            var knownAssemblies = GetKnownAssemblyNames();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < _config.hotAssemblyNames.Length; i++)
            {
                var asmName = _config.hotAssemblyNames[i];
                if (string.IsNullOrWhiteSpace(asmName))
                {
                    errors.Add($"热更程序集第 {i} 项为空。");
                    continue;
                }

                if (!seen.Add(asmName))
                {
                    errors.Add($"热更程序集重复：{asmName}");
                }

                if (!knownAssemblies.Contains(asmName))
                {
                    errors.Add($"热更程序集不在当前编译结果中：{asmName}");
                }
            }

            if (!string.IsNullOrWhiteSpace(_config.tableAssemblyName) &&
                !knownAssemblies.Contains(_config.tableAssemblyName))
            {
                errors.Add($"配置表程序集不在当前编译结果中：{_config.tableAssemblyName}");
            }

            return errors;
        }

        private static void PingFile()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigAssetPath);
            if (asset != null)
            {
                EditorGUIUtility.PingObject(asset);
            }
        }

        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null).Select(t => t!);
            }
        }

        private static Type? FindTypeByFullName(string fullName) =>
            AppDomain.CurrentDomain
                .GetAssemblies()
                .Select(a => a.GetType(fullName, false))
                .FirstOrDefault(t => t != null);

        private static HashSet<string> GetKnownAssemblyNames() => new(
            CompilationPipeline.GetAssemblies(AssembliesType.Player)
                .Select(a => a.name)
                .Where(n => !string.IsNullOrWhiteSpace(n)),
            StringComparer.OrdinalIgnoreCase);

        private static string ToResourcesPath(string assetPath)
        {
            const string prefix = "Assets/Resources/";
            if (string.IsNullOrEmpty(assetPath) ||
                !assetPath.StartsWith(prefix, StringComparison.Ordinal))
            {
                return "";
            }

            var relative = assetPath.Substring(prefix.Length);
            var extension = Path.GetExtension(relative);
            return string.IsNullOrEmpty(extension)
                ? relative
                : relative.Substring(0, relative.Length - extension.Length);
        }

        private static string SerializeConfig(MvxBootConfig config)
        {
            Normalize(config);
            return JsonUtility.ToJson(config);
        }

        private static void Normalize(MvxBootConfig config)
        {
            config.appEntryTypeFullName ??= "";
            config.hotAssemblyNames ??= Array.Empty<string>();
            for (var i = 0; i < config.hotAssemblyNames.Length; i++)
            {
                config.hotAssemblyNames[i] ??= "";
            }

            config.tableAssemblyName ??= "";
            config.rootPackageName ??= "";
            config.resourcePlayMode ??= "";
            config.bootstrapViewResource ??= "";
            config.buildInLocalizationResource ??= "";
            if (config.targetFrameRate <= 0)
            {
                config.targetFrameRate = 30;
            }
        }
    }
}
