using System;
using System.Collections.Generic;
using System.Linq;
using MvxGame.Editor;
using MvxGame.Editor.Builder;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace MvxFramework.Editor.EngineAssets
{
    /// <summary>
    /// 图集组装工具：
    /// ① 扫描工程内的 SpriteAtlas；
    /// ② 把"源目录"下的 Sprite/Texture 收进图集的 Objects for Packing（追加 / 同步）；
    /// ③ 可选重新打包（SpriteAtlasUtility）。
    /// 默认源目录 = 图集所在目录，契合 SpriteAtlas/&lt;Name&gt;/&lt;Name&gt;.spriteatlas 的布局。
    /// </summary>
    public sealed class SpriteAtlasRefresherWindow : EditorWindow
    {
        private const string LogTag      = "[Mvx Atlas]";
        private const string DefaultRoot = "Assets/RootPackages";

        [SerializeField] private string _rootFolder = DefaultRoot;
        [SerializeField] private BuildTarget _buildTarget = BuildTarget.NoTarget;
        [SerializeField] private bool _addFolderInsteadOfSprites;  // 加入"文件夹"本身 → 后续新增自动包含
        [SerializeField] private bool _skipExisting = true;        // 追加时跳过已成员的项

        private readonly List<SpriteAtlas> _atlases = new List<SpriteAtlas>();
        private readonly Dictionary<string, string> _sourceOverride = new Dictionary<string, string>(); // path -> 源目录
        private readonly Dictionary<string, int> _pending = new Dictionary<string, int>();             // path -> 待加入数

        private Vector2 _scroll;
        private string _status = "未扫描";
        private MessageType _statusType = MessageType.Info;

        // ───────────────────────── 入口 ─────────────────────────

        [MenuItem(MvxEditorConstants.SpriteAtlasRefresherWindow)]
        private static void Open()
        {
            var window = GetWindow<SpriteAtlasRefresherWindow>("Sprite Atlas Refresher");
            window.minSize = new Vector2(820f, 560f);
            window.Show();
        }

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(_rootFolder)) _rootFolder = DefaultRoot;
            if (_buildTarget == BuildTarget.NoTarget) _buildTarget = EditorUserBuildSettings.activeBuildTarget;
            Scan();
        }

        // ───────────────────────── UI ─────────────────────────

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Sprite Atlas Refresher", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUI.BeginChangeCheck();
                _rootFolder = EditorGUILayout.TextField("扫描根目录", _rootFolder);
                if (EditorGUI.EndChangeCheck())
                    SetStatus("根目录已修改，点『扫描』生效。", MessageType.Warning);

                if (GUILayout.Button("选择…", GUILayout.Width(60)))
                {
                    var abs = EditorUtility.OpenFolderPanel("选择根目录", _rootFolder, string.Empty);
                    if (!string.IsNullOrEmpty(abs))
                    {
                        var dataPath = Application.dataPath;
                        _rootFolder = abs.StartsWith(dataPath, StringComparison.Ordinal)
                            ? "Assets" + abs.Substring(dataPath.Length)
                            : abs;
                        SetStatus($"根目录：{_rootFolder}", MessageType.Info);
                    }
                }
            }

            _buildTarget = (BuildTarget)EditorGUILayout.EnumPopup("打包目标平台", _buildTarget);

            using (new EditorGUILayout.HorizontalScope())
            {
                _addFolderInsteadOfSprites = EditorGUILayout.ToggleLeft(
                    new GUIContent("以『文件夹』形式加入（后续新增自动包含）",
                                   "勾选=把源目录本身加为 packable；不勾=逐个 Sprite/Texture 加入"),
                    _addFolderInsteadOfSprites, GUILayout.Width(360));

                _skipExisting = EditorGUILayout.ToggleLeft(
                    new GUIContent("追加时跳过已成员的项"), _skipExisting, GUILayout.Width(200));
            }

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("扫描", GUILayout.Height(26)))      Scan();
                if (GUILayout.Button("预览待加入", GUILayout.Height(26))) Preview();
                if (GUILayout.Button("追加进图集", GUILayout.Height(26))) Apply(add: true);
                if (GUILayout.Button("同步进图集", GUILayout.Height(26))) Apply(add: false);
                if (GUILayout.Button("打包(Pack)", GUILayout.Height(26))) Pack();
            }

            EditorGUILayout.HelpBox(_status, _statusType);
            EditorGUILayout.LabelField($"图集：{_atlases.Count}", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("图集", EditorStyles.toolbarButton, GUILayout.Width(170));
                GUILayout.Label("Packing", EditorStyles.toolbarButton, GUILayout.Width(60));
                GUILayout.Label("Sprites", EditorStyles.toolbarButton, GUILayout.Width(60));
                GUILayout.Label("待加入", EditorStyles.toolbarButton, GUILayout.Width(60));
                GUILayout.Label("源目录（默认=图集所在目录）", EditorStyles.toolbarButton);
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var atlas in _atlases)
            {
                if (atlas == null) continue;
                DrawRow(atlas);
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawRow(SpriteAtlas atlas)
        {
            var path        = AssetDatabase.GetAssetPath(atlas);
            var packing     = SpriteAtlasExtensions.GetPackables(atlas)?.Length ?? 0;
            var spriteCount = GetSpriteCount(atlas);
            _pending.TryGetValue(path, out var pending);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(atlas.name, EditorStyles.label, GUILayout.Width(170)))
                    EditorGUIUtility.PingObject(atlas);

                GUILayout.Label(packing.ToString(), EditorStyles.label, GUILayout.Width(60));
                GUILayout.Label(spriteCount.ToString(),
                    spriteCount > 0 ? EditorStyles.label : EditorStyles.boldLabel, GUILayout.Width(60));
                GUILayout.Label(pending.ToString(),
                    pending > 0 ? EditorStyles.boldLabel : EditorStyles.label, GUILayout.Width(60));

                EditorGUI.BeginChangeCheck();
                var source = EditorGUILayout.TextField(GetSourceFolder(atlas));
                if (EditorGUI.EndChangeCheck())
                {
                    _sourceOverride[path] = source;
                    _pending.Remove(path);
                }
            }
        }

        // ───────────────────────── 操作 ─────────────────────────

        private void Scan()
        {
            _atlases.Clear();
            _pending.Clear();

            if (!AssetDatabase.IsValidFolder(_rootFolder))
            {
                SetStatus($"目录不存在：{_rootFolder}", MessageType.Error);
                Debug.LogError($"{LogTag} 目录不存在：{_rootFolder}");
                return;
            }

            foreach (var guid in AssetDatabase.FindAssets("t:SpriteAtlas", new[] { _rootFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path) is { } atlas)
                    _atlases.Add(atlas);
            }

            _atlases.Sort((a, b) => string.Compare(
                AssetDatabase.GetAssetPath(a), AssetDatabase.GetAssetPath(b), StringComparison.Ordinal));

            Debug.Log($"{LogTag} 扫描 '{_rootFolder}' → {_atlases.Count} 个 SpriteAtlas。");
            SetStatus(_atlases.Count > 0 ? $"扫描完成：{_atlases.Count} 个图集。" : $"未找到图集：{_rootFolder}",
                _atlases.Count > 0 ? MessageType.Info : MessageType.Warning);
        }

        private void Preview()
        {
            _pending.Clear();
            var total = 0;

            foreach (var atlas in _atlases)
            {
                if (atlas == null) continue;
                var path = AssetDatabase.GetAssetPath(atlas);
                var source = CollectSourceObjects(atlas, out var folder);

                if (source.Length == 0)
                {
                    Debug.LogWarning($"{LogTag} {atlas.name}: 源目录没有可加入的资源 → {folder}");
                    continue;
                }

                var existing = new HashSet<Object>(SpriteAtlasExtensions.GetPackables(atlas) ?? Array.Empty<Object>());
                var add = source.Count(o => !existing.Contains(o));
                _pending[path] = add;
                total += add;
            }

            Debug.Log($"{LogTag} 预览：待加入合计 {total} 项。");
            SetStatus($"预览完成：待加入合计 {total} 项（看『待加入』列）。", MessageType.Info);
        }

        /// <summary>add=true → 追加（Add）；add=false → 同步（先 Remove 全部再 Add，等价"整体替换"）。</summary>
        private void Apply(bool add)
        {
            if (_atlases.Count == 0) { WarnEmpty(); return; }

            var touched = 0;
            var applied = 0;

            foreach (var atlas in _atlases)
            {
                if (atlas == null) continue;
                var source = CollectSourceObjects(atlas, out var folder);
                if (source.Length == 0)
                {
                    Debug.LogWarning($"{LogTag} {atlas.name}: 源目录没有资源 → {folder}");
                    continue;
                }

                Object[] toApply = source;
                if (add && _skipExisting)
                {
                    var existing = new HashSet<Object>(SpriteAtlasExtensions.GetPackables(atlas) ?? Array.Empty<Object>());
                    toApply = source.Where(o => !existing.Contains(o)).ToArray();
                }

                if (toApply.Length == 0)
                {
                    Debug.Log($"{LogTag} {atlas.name}: 无变化，跳过。");
                    continue;
                }

                if (add)
                {
                    SpriteAtlasExtensions.Add(atlas, toApply);
                }
                else
                {
                    // 等价于 SetPackables：先移出全部现有 packable，再加入源目录内容
                    var current = SpriteAtlasExtensions.GetPackables(atlas);
                    if (current is { Length: > 0 })
                        SpriteAtlasExtensions.Remove(atlas, current);

                    SpriteAtlasExtensions.Add(atlas, source);
                }

                EditorUtility.SetDirty(atlas);
                touched++;
                applied += toApply.Length;
                Debug.Log($"{LogTag} {atlas.name}: {(add ? "追加" : "同步")} {toApply.Length} 项（源：{folder}）。");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Scan();
            SetStatus($"{(add ? "追加" : "同步")}完成：{touched} 个图集，共 {applied} 项。", MessageType.Info);
        }

        private void Pack()
        {
            if (_atlases.Count == 0) { WarnEmpty(); return; }
            try
            {
                SpriteAtlasUtility.PackAllAtlases(_buildTarget);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"{LogTag} PackAllAtlases({_buildTarget}) 完成。");
                Scan();
                SetStatus($"已打包（{_buildTarget}）。", MessageType.Info);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogTag} 打包失败：{ex}");
                SetStatus($"打包失败：{ex.Message}", MessageType.Error);
            }
        }

        // ───────────────────────── 工具 ─────────────────────────

        private string GetSourceFolder(SpriteAtlas atlas)
        {
            var path = AssetDatabase.GetAssetPath(atlas);
            if (_sourceOverride.TryGetValue(path, out var custom) && !string.IsNullOrEmpty(custom))
                return custom;

            var dir = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
            return string.IsNullOrEmpty(dir) ? _rootFolder : dir;
        }

        private Object[] CollectSourceObjects(SpriteAtlas atlas, out string sourceFolder)
        {
            sourceFolder = GetSourceFolder(atlas);
            if (!AssetDatabase.IsValidFolder(sourceFolder))
                return Array.Empty<Object>();

            if (_addFolderInsteadOfSprites)
            {
                return AssetDatabase.LoadAssetAtPath<DefaultAsset>(sourceFolder) is { } folder
                    ? new Object[] { folder }
                    : Array.Empty<Object>();
            }

            var list = new List<Object>();
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { sourceFolder }))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(p) is { } tex)
                    list.Add(tex);
            }
            return list.ToArray();
        }

        private void WarnEmpty()
        {
            Debug.LogWarning($"{LogTag} 当前没有图集，先『扫描』并检查根目录：{_rootFolder}");
            SetStatus($"没有图集可操作：{_rootFolder}", MessageType.Warning);
        }

        private void SetStatus(string message, MessageType type)
        {
            _status = message;
            _statusType = type;
            Repaint();
        }

        private static int GetSpriteCount(SpriteAtlas atlas)
        {
            try { return atlas.spriteCount; }
            catch { return 0; }
        }
    }
}
