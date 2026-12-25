using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MvxGame.Editor.Builder;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace MvxFramework.Editor.EngineAssets
{
    #nullable enable
    /// <summary>
    /// 从 Resources/Localization.csv 收集所有语言文案字符，
    /// 用 SimHei.OTF 生成独立的 Static AOT 字体子集（Assets/Resources/Fonts/SimHei_SDF_AOT.asset），
    /// 并把 BootstrapView.prefab / TMP Settings 的字体引用改指向它，
    /// 使首包不再包含 8MB 的 SimHei.OTF。
    /// </summary>
    public sealed class AotFontSubsetBuilder : EditorWindow
    {
        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int TextureWidth = Shader.PropertyToID("_TextureWidth");
        private static readonly int TextureHeight = Shader.PropertyToID("_TextureHeight");
        private static readonly int GradientScale = Shader.PropertyToID("_GradientScale");
        private static readonly int WeightNormal = Shader.PropertyToID("_WeightNormal");
        private static readonly int WeightBold = Shader.PropertyToID("_WeightBold");

        private const string CsvResourcePath = "Localization";
        private const string OutAssetPath = "Assets/Resources/Fonts/SimHei_SDF_AOT.asset";
        private const string SourceFontPath = "Assets/TextMesh Pro/Fonts/SimHei.OTF";
        private const string OldFontPath = "Assets/TextMesh Pro/Fonts/SimHei_SDF.asset";
        private const string BootstrapPrefabPath = "Assets/Resources/BootstrapView.prefab";
        private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        [SerializeField] private int samplingPointSize = 48;
        [SerializeField] private int padding = 8;
        [SerializeField] private int atlasWidth = 1024;
        [SerializeField] private int atlasHeight = 1024;
        [SerializeField] private bool repointReferences = true;

        private string _report = "尚未执行";

        [MenuItem(MvxEditorConstants.AotFontSubsetBuilder)]
        private static void Open()
        {
            var w = GetWindow<AotFontSubsetBuilder>("AOT Font Subset Builder");
            w.minSize = new Vector2(620, 460);
            w.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("AOT 字体子集生成器", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "字符来源：Resources/Localization（Resources.Load<TextAsset>(\"Localization\")）\n" +
                "源字体：Assets/TextMesh Pro/Fonts/SimHei.OTF\n" +
                "输出：Assets/Resources/Fonts/SimHei_SDF_AOT.asset\n" +
                "旧字体（热更用，不改）：Assets/TextMesh Pro/Fonts/SimHei_SDF.asset",
                MessageType.None);

            samplingPointSize = EditorGUILayout.IntField("采样点数 (Sampling Point Size)", samplingPointSize);
            padding = EditorGUILayout.IntField("内边距 (Padding)", padding);
            atlasWidth = EditorGUILayout.IntPopup("图集宽", atlasWidth, new[] { "1024", "2048", "4096" }, new[] { 1024, 2048, 4096 });
            atlasHeight = EditorGUILayout.IntPopup("图集高", atlasHeight, new[] { "1024", "2048", "4096" }, new[] { 1024, 2048, 4096 });
            repointReferences = EditorGUILayout.Toggle("自动改 BootstrapView / TMP Settings 引用", repointReferences);
            EditorGUILayout.Space();

            if (GUILayout.Button("生成（覆盖已有 SimHei_SDF_AOT.asset）", GUILayout.Height(32)))
            {
                if (EditorUtility.DisplayDialog("确认",
                        $"将重建 {OutAssetPath}" + (repointReferences ? "，并改写 AOT 字体引用。" : "。") + "\n继续？",
                        "继续", "取消"))
                {
                    Run();
                }
            }

            if (GUILayout.Button("校验 AOT 依赖（不写盘）"))
            {
                _report = ValidateAotDependencies();
                Repaint();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("报告", EditorStyles.boldLabel);
            using (new EditorGUILayout.ScrollViewScope(new Vector2(0, 0), GUILayout.ExpandHeight(true)))
            {
                EditorGUILayout.SelectableLabel(_report, EditorStyles.textArea, GUILayout.ExpandHeight(true));
            }
        }

        private void Run()
        {
            var sb = new StringBuilder();
            try
            {
                // 1) CSV + BootstrapView 字面文本 → 码点集合
                var csvAsset = Resources.Load<TextAsset>(CsvResourcePath);
                if (csvAsset == null)
                    throw new InvalidOperationException(
                        "找不到 Resources/Localization（Assets/Resources/Localization.csv 或 Packages/MvxFramework/Resources/Localization.csv 均未命中）");

                var csvText = csvAsset.text;
                Resources.UnloadAsset(csvAsset); // text 已是字符串副本，可立即释放

                var codepoints = CollectCodepoints(csvText);
                sb.AppendLine($"字符收集：去重后 {codepoints.Length} 个码点（含 CSV 全语言列 + ASCII 0x20-0x7E + BootstrapView 字面文本）");

                // 2) 源字体
                var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(SourceFontPath);
                if (sourceFont == null)
                    throw new InvalidOperationException($"找不到源字体 {SourceFontPath}");

                // 3) 重建目标资产
                EnsureAssetFolder(OutAssetPath);
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(OutAssetPath) != null)
                    AssetDatabase.DeleteAsset(OutAssetPath);
                AssetDatabase.Refresh();

                var font = TMP_FontAsset.CreateFontAsset(sourceFont, samplingPointSize, padding, GlyphRenderMode.SDFAA, atlasWidth, atlasHeight);
                if (font == null)
                    throw new InvalidOperationException("CreateFontAsset 返回 null（检查源字体 Include Font Data）");

                font.name = Path.GetFileNameWithoutExtension(OutAssetPath);
                AssetDatabase.CreateAsset(font, OutAssetPath);

                // 初始图集与材质必须挂成子资产，否则后续多图集扩容无法 AddObjectToAsset
                var initialAtlas = font.atlasTextures[0];
                initialAtlas.name = font.name + " Atlas";
                AssetDatabase.AddObjectToAsset(initialAtlas, font);

                var mat = font.material;
                mat.name = font.name + " Material";
                var shader = Shader.Find("TextMeshPro/Distance Field");
                if (shader != null) mat.shader = shader;
                mat.SetTexture(MainTex, initialAtlas);
                mat.SetFloat(TextureWidth, atlasWidth);
                mat.SetFloat(TextureHeight, atlasHeight);
                mat.SetFloat(GradientScale, padding + 1);
                mat.SetFloat(WeightNormal, font.normalStyle);
                mat.SetFloat(WeightBold, font.boldStyle);
                AssetDatabase.AddObjectToAsset(mat, font);

                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(OutAssetPath);

                // 4) 烘焙字符（Dynamic 模式下多图集自动追加并挂子资产）
                font.TryAddCharacters(codepoints, out var missing, includeFontFeatures: true);
                
                // TMP 3.0.9：无缺字时 out 参数返回 null
                missing ??= Array.Empty<uint>();

                // 5) 切 Static：清空运行时源字体引用，AOT 资产不再依赖 SimHei.OTF
                font.atlasPopulationMode = AtlasPopulationMode.Static;

                EditorUtility.SetDirty(font);
                foreach (var tex in font.atlasTextures)
                    if (tex != null) EditorUtility.SetDirty(tex);
                if (font.material != null) EditorUtility.SetDirty(font.material);

                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(OutAssetPath);
                font.ReadFontAssetDefinition();

                // 6) 报告
                var atlasCount = font.atlasTextures.Count(t => t != null);
                var newSize = new FileInfo(FullPath(OutAssetPath)).Length;
                var otfSize = File.Exists(FullPath(SourceFontPath)) ? new FileInfo(FullPath(SourceFontPath)).Length : 0;
                var oldSize = File.Exists(FullPath(OldFontPath)) ? new FileInfo(FullPath(OldFontPath)).Length : 0;

                sb.AppendLine($"烘焙：mode={font.atlasPopulationMode}，sourceFontFile={(font.sourceFontFile == null ? "null" : font.sourceFontFile.name)}");
                sb.AppendLine($"图集：{atlasCount} 张 {atlasWidth}x{atlasHeight}，采样 {samplingPointSize}，padding {padding}，字符 {font.characterTable.Count} / 字形 {font.glyphTable.Count}");
                sb.AppendLine($"新资产大小：{newSize / 1024.0 / 1024.0:F2} MB");
                sb.AppendLine($"参考：旧字体资产 {oldSize / 1024.0 / 1024.0:F2} MB + SimHei.OTF {otfSize / 1024.0 / 1024.0:F2} MB；若首包两者都被移除，理论净变化 ≈ {(newSize - oldSize - otfSize) / 1024.0 / 1024.0:F2} MB（编辑态字节，最终以构建报告为准）");
                sb.AppendLine($"缺字：{missing.Length} 个");
                if (missing.Length > 0)
                {
                    foreach (var cp in missing.OrderBy(x => x).Take(200))
                        sb.AppendLine($"    U+{cp:X4}  {char.ConvertFromUtf32((int)cp)}");
                    if (missing.Length > 200)
                        sb.AppendLine($"    ... 其余 {missing.Length - 200} 个省略");
                }

                // 7) 改 AOT 引用
                if (repointReferences)
                    sb.AppendLine("改引用：\n" + RepointAotReferences(font));

                // 8) 依赖校验
                sb.AppendLine(ValidateAotDependencies());
            }
            catch (Exception ex)
            {
                sb.AppendLine("失败：" + ex);
                Debug.LogException(ex);
            }

            _report = sb.ToString();
            Debug.Log("[AOT Font] " + _report);
            Repaint();
        }

        // ───────────── 引用改写 ─────────────

        private static string RepointAotReferences(TMP_FontAsset aotFont)
        {
            var sb = new StringBuilder();

            // BootstrapView.prefab：所有 TMP 文本（MvxText 继承自 TMP_Text）改指新字体
            if (File.Exists(FullPath(BootstrapPrefabPath)))
            {
                var root = PrefabUtility.LoadPrefabContents(BootstrapPrefabPath);
                try
                {
                    var changed = 0;
                    foreach (var tmp in root.GetComponentsInChildren<TMP_Text>(true))
                    {
                        if (tmp.font == aotFont) continue;
                        tmp.font = aotFont;
                        tmp.fontSharedMaterial = aotFont.material;
                        changed++;
                    }

                    if (changed > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, BootstrapPrefabPath);
                        sb.AppendLine($"  BootstrapView.prefab：改写 {changed} 个 TMP 文本的 font / fontSharedMaterial");
                    }
                    else
                    {
                        sb.AppendLine("  BootstrapView.prefab：无需改动");
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            // TMP Settings.m_defaultFontAsset：Resources 下的必带资源，不改会继续把旧字体 + OTF 拉进首包
            var settings = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(TmpSettingsPath);
            if (settings != null)
            {
                var so = new SerializedObject(settings);
                var prop = so.FindProperty("m_defaultFontAsset");
                if (prop != null && prop.objectReferenceValue != aotFont)
                {
                    prop.objectReferenceValue = aotFont;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(settings);
                    AssetDatabase.SaveAssets();
                    sb.AppendLine("  TMP Settings.m_defaultFontAsset → SimHei_SDF_AOT");
                }
                else
                {
                    sb.AppendLine("  TMP Settings.m_defaultFontAsset：无需改动");
                }
            }
            else
            {
                sb.AppendLine($"  警告：找不到 {TmpSettingsPath}");
            }

            return sb.ToString();
        }

        // ───────────── 字符收集 ─────────────

        private static uint[] CollectCodepoints(string csvText)
        {
            var set = new HashSet<int>();

            // ASCII 可打印基线（数字、占位符 {0}/{1}、版本号等）
            for (var c = 0x20; c <= 0x7E; c++)
                set.Add(c);

            // CSV 所有行所有单元格（含表头语言名与 key 列，均为无害字符；空单元格忽略）
            foreach (var row in ReadCsvRows(csvText))
            {
                foreach (var cell in row)
                    AddTextCodepoints(cell, set);
            }

            // BootstrapView.prefab 里 TMP 字面文本（如 "0/100"）
            if (File.Exists(FullPath(BootstrapPrefabPath)))
            {
                var root = PrefabUtility.LoadPrefabContents(BootstrapPrefabPath);
                try
                {
                    foreach (var tmp in root.GetComponentsInChildren<TMP_Text>(true))
                        AddTextCodepoints(tmp.text, set);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            var list = set.ToArray();
            Array.Sort(list);
            var result = new uint[list.Length];
            for (var i = 0; i < list.Length; i++)
                result[i] = (uint)list[i];
            return result;
        }

        private static void AddTextCodepoints(string? text, HashSet<int> set)
        {
            if (text == null || string.IsNullOrEmpty(text)) 
                return;

            for (var i = 0; i < text.Length; i++)
            {
                int cp;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    cp = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                else
                {
                    cp = text[i];
                }

                // 跳过控制字符 / BOM
                if (cp is < 0x20 or >= 0x7F and < 0xA0 or 0xFEFF)
                    continue;

                set.Add(cp);
            }
        }

        private static List<List<string>> ReadCsvRows(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            var inQuotes = false;

            if (string.IsNullOrEmpty(text))
                return rows;

            var start = text[0] == '\uFEFF' ? 1 : 0;
            for (var i = start; i < text.Length; i++)
            {
                var ch = text[i];

                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(ch);
                    }
                    continue;
                }

                if (ch == '"') inQuotes = true;
                else if (ch == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (ch == '\r' || ch == '\n')
                {
                    if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;

                    row.Add(field.ToString());
                    field.Clear();
                    AddRow(rows, row);
                    row = new List<string>();
                }
                else
                {
                    field.Append(ch);
                }
            }

            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                AddRow(rows, row);
            }

            return rows;
        }

        private static void AddRow(List<List<string>> rows, List<string> row)
        {
            if (row.Count == 1 && string.IsNullOrWhiteSpace(row[0]))
                return;
            rows.Add(row);
        }

        // ───────────── 校验 / 路径 ─────────────

        private static string ValidateAotDependencies()
        {
            var sb = new StringBuilder();

            var newFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(OutAssetPath);
            sb.AppendLine(newFont == null
                ? "校验：未生成 SimHei_SDF_AOT.asset"
                : $"校验：新字体 mode={newFont.atlasPopulationMode}，sourceFontFile={(newFont.sourceFontFile == null ? "null" : newFont.sourceFontFile.name)}（需 Static + null）");

            var settings = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(TmpSettingsPath);
            if (settings != null)
            {
                var so = new SerializedObject(settings);
                var def = so.FindProperty("m_defaultFontAsset")?.objectReferenceValue as TMP_FontAsset;
                sb.AppendLine($"校验：TMP Settings.m_defaultFontAsset = {(def != null ? def.name : "null")}");
            }

            if (File.Exists(FullPath(BootstrapPrefabPath)))
            {
                var root = PrefabUtility.LoadPrefabContents(BootstrapPrefabPath);
                try
                {
                    var all = root.GetComponentsInChildren<TMP_Text>(true);
                    var usingNew = all.Count(t => t.font == newFont);
                    sb.AppendLine($"校验：BootstrapView.prefab TMP 文本使用新字体 {usingNew}/{all.Length}");
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            var roots = new List<string> { BootstrapPrefabPath, TmpSettingsPath, "Assets/Bootstrap.unity" };
            foreach (var folder in new[] { "Assets/Resources", "Assets/TextMesh Pro/Resources" })
            {
                if (!AssetDatabase.IsValidFolder(folder)) continue;
                foreach (var guid in AssetDatabase.FindAssets(string.Empty, new[] { folder }))
                    roots.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            var deps = AssetDatabase.GetDependencies(roots.Distinct().ToArray(), true);
            var oldRefs = deps
                .Where(p => string.Equals(p.Replace('\\', '/'), OldFontPath, StringComparison.OrdinalIgnoreCase))
                .ToList();

            sb.AppendLine(oldRefs.Count == 0
                ? "校验：AOT 根资源依赖中未再出现旧 SimHei_SDF.asset"
                : "校验：仍依赖旧 SimHei_SDF.asset，说明还有 AOT 可达资源引用它：" + string.Join(", ", oldRefs));
            sb.AppendLine("提示：编辑器依赖表会把 Static 字体的 m_SourceFontFile_EditorRef（#if UNITY_EDITOR，玩家包不序列化）计成 SimHei.OTF；最终以 DetailedBuildReport / 实包为准。");

            return sb.ToString();
        }

        private static void EnsureAssetFolder(string assetPath)
        {
            var dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(dir) || AssetDatabase.IsValidFolder(dir))
                return;

            var parent = Path.GetDirectoryName(dir)?.Replace('\\', '/');
            var leaf = Path.GetFileName(dir);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(leaf))
                AssetDatabase.CreateFolder(parent, leaf);
        }

        private static string FullPath(string assetPath)
            => Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
    }
}
