#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using MvxFramework.Runtime.Views;
using MvxFramework.Runtime.Views.Components;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MvxFramework.Editor.ViewGeneration
{
    /// <summary>生成 View / ViewModel / Prefab 三件套的请求参数。</summary>
    public sealed class MvxViewGenerationRequest
    {
        /// <summary>输入的名称，允许带 View / ViewModel 后缀，例如 Lobby、LobbyView。</summary>
        public string ViewName = "";

        /// <summary>View 基类。</summary>
        public MvxViewBaseOption ViewBase = MvxViewGenerationConfig.ViewBaseOptions[0];

        /// <summary>ViewModel 基类。</summary>
        public MvxViewModelBaseOption ViewModelBase = MvxViewGenerationConfig.ViewModelBaseOptions[0];

        public string LayerName = MvxViewGenerationConfig.DefaultLayerName;

        // 根呈现属性（MvxEnginePresentationAttribute 系列）
        public bool Overlay;
        public bool IsCacheable;
        public bool ReplacePrevious;

        public bool Modal;
        public bool Closeable = true;
        public float MaskAlpha = MvxViewGenerationConfig.DefaultMaskAlpha;

        public string Tag = "";

        /// <summary>可选：覆盖 View 的资源 Key；留空或与 View 类名相同则不生成 MvxEngineResource。</summary>
        public string AssetKey = "";

        public string ViewOutputFolder = MvxViewGenerationConfig.ViewOutputFolder;
        public string ViewModelOutputFolder = MvxViewGenerationConfig.ViewModelOutputFolder;
        public string PrefabOutputFolder = MvxViewGenerationConfig.PrefabOutputFolder;
        public string ViewNamespace = MvxViewGenerationConfig.ViewNamespace;
        public string ViewModelNamespace = MvxViewGenerationConfig.ViewModelNamespace;
    }

    /// <summary>校验通过后的生成计划（包含目标路径与代码文本）。</summary>
    public sealed class MvxViewGenerationPlan
    {
        public string BaseName = "";
        public string ViewName = "";
        public string ViewModelName = "";
        public string PrefabName = "";

        public string ViewOutputFolder = "";
        public string ViewModelOutputFolder = "";
        public string PrefabOutputFolder = "";

        public string ViewPath = "";
        public string ViewModelPath = "";
        public string PrefabPath = "";

        public string ViewCode = "";
        public string ViewModelCode = "";
    }

    /// <summary>
    /// 生成 View.cs / ViewModel.cs 及对应预制体。
    /// <para>文件幂等：目标已存在时校验阶段即报错，不覆盖已有内容。</para>
    /// </summary>
    public static class MvxViewGenerator
    {
        private const string ViewSuffix = "View";
        private const string ViewModelSuffix = "ViewModel";

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private static readonly HashSet<string> CSharpKeywords = new HashSet<string>(StringComparer.Ordinal)
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class",
            "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event",
            "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if",
            "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace", "new",
            "null", "object", "operator", "out", "override", "params", "private", "protected", "public",
            "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static",
            "string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong",
            "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while",
        };

        // ───────────────────────── 校验 / 计划 ─────────────────────────

        /// <summary>校验请求并生成代码文本与目标路径；不落盘。失败时 errors 给出全部原因。</summary>
        public static bool TryBuildPlan(
            MvxViewGenerationRequest request,
            out MvxViewGenerationPlan? plan,
            out List<string> errors)
        {
            plan = null;
            errors = new List<string>();

            var hasBaseName = TryNormalizeBaseName(request.ViewName, out var baseName, out var nameError);
            if (!hasBaseName)
                errors.Add(nameError);

            var viewBase = request.ViewBase;
            var viewModelBase = request.ViewModelBase;
            if (viewBase == null || string.IsNullOrWhiteSpace(viewBase.TypeName))
                errors.Add("View 基类不能为空。");
            if (viewModelBase == null || string.IsNullOrWhiteSpace(viewModelBase.TypeName))
                errors.Add("ViewModel 基类不能为空。");

            if (viewBase != null && viewModelBase != null)
                ValidateBaseCompatibility(request, viewBase, viewModelBase, errors);

            var viewFolder = NormalizeFolder(request.ViewOutputFolder);
            var viewModelFolder = NormalizeFolder(request.ViewModelOutputFolder);
            var prefabFolder = NormalizeFolder(request.PrefabOutputFolder);

            ValidateAssetFolder(viewFolder, "View 输出目录", errors);
            ValidateAssetFolder(viewModelFolder, "ViewModel 输出目录", errors);
            ValidateAssetFolder(prefabFolder, "Prefab 输出目录", errors);

            var viewNamespace = (request.ViewNamespace ?? string.Empty).Trim();
            var viewModelNamespace = (request.ViewModelNamespace ?? string.Empty).Trim();
            if (!IsValidNamespace(viewNamespace))
                errors.Add($"View 命名空间无效：'{request.ViewNamespace}'。");
            if (!IsValidNamespace(viewModelNamespace))
                errors.Add($"ViewModel 命名空间无效：'{request.ViewModelNamespace}'。");

            if (string.IsNullOrWhiteSpace(request.LayerName))
                errors.Add("展示层名称不能为空。");
            if (request.Modal && (float.IsNaN(request.MaskAlpha) || request.MaskAlpha < 0f || request.MaskAlpha > 1f))
                errors.Add("模态遮罩不透明度必须落在 [0, 1] 区间。");

            if (!hasBaseName || errors.Count > 0 || viewBase == null || viewModelBase == null)
                return false;

            var candidate = new MvxViewGenerationPlan
            {
                BaseName = baseName,
                ViewName = baseName + ViewSuffix,
                ViewModelName = baseName + ViewModelSuffix,
                PrefabName = baseName + ViewSuffix,
                ViewOutputFolder = viewFolder,
                ViewModelOutputFolder = viewModelFolder,
                PrefabOutputFolder = prefabFolder,
                ViewPath = $"{viewFolder}/{baseName}{ViewSuffix}.cs",
                ViewModelPath = $"{viewModelFolder}/{baseName}{ViewModelSuffix}.cs",
                PrefabPath = $"{prefabFolder}/{baseName}{ViewSuffix}.prefab",
            };
            candidate.ViewCode = BuildViewCode(request, candidate, viewNamespace, viewModelNamespace);
            candidate.ViewModelCode = BuildViewModelCode(candidate, viewModelBase, viewModelNamespace);

            AddIfFileExists(candidate.ViewPath, "View 脚本", errors);
            AddIfFileExists(candidate.ViewModelPath, "ViewModel 脚本", errors);
            AddIfFileExists(candidate.PrefabPath, "Prefab", errors);

            if (errors.Count > 0)
                return false;

            plan = candidate;
            return true;
        }

        private static void ValidateBaseCompatibility(
            MvxViewGenerationRequest request,
            MvxViewBaseOption viewBase,
            MvxViewModelBaseOption viewModelBase,
            List<string> errors)
        {
            if (!string.IsNullOrEmpty(viewBase.RequiredViewModelBase)
                && !string.Equals(viewModelBase.TypeName, viewBase.RequiredViewModelBase, StringComparison.Ordinal))
            {
                errors.Add(
                    $"View 基类 {viewBase.TypeName}<T> 要求 ViewModel 基类为 {viewBase.RequiredViewModelBase} 或其派生类，" +
                    $"当前选择的是 {viewModelBase.TypeName}。");
            }

            if (viewBase.RequiresModal && !request.Modal)
                errors.Add($"View 基类 {viewBase.TypeName}<T> 要求勾选模态弹窗（Modal = true）。");

            if (viewBase.DisallowsCloseable && request.Closeable)
                errors.Add($"View 基类 {viewBase.TypeName}<T> 不允许 Closeable = true。");

            if (viewBase.DisallowsReplacePrevious && request.ReplacePrevious)
                errors.Add($"View 基类 {viewBase.TypeName}<T> 不允许 ReplacePrevious = true。");
        }

        // ───────────────────────── 落盘 ─────────────────────────

        /// <summary>生成并写入文字脚本 + 保存预制体。失败时回滚本次新写出的文件。</summary>
        public static bool TryGenerate(
            MvxViewGenerationRequest request,
            out MvxViewGenerationPlan? plan,
            out string error)
        {
            if (!TryBuildPlan(request, out plan, out var errors))
            {
                error = string.Join("\n", errors);
                return false;
            }

            var writtenFiles = new List<string>();
            GameObject? tempRoot = null;
            try
            {
                var builtPlan = plan!;

                EnsureAssetFolder(builtPlan.ViewOutputFolder);
                EnsureAssetFolder(builtPlan.ViewModelOutputFolder);
                EnsureAssetFolder(builtPlan.PrefabOutputFolder);

                WriteText(builtPlan.ViewPath, builtPlan.ViewCode, writtenFiles);
                WriteText(builtPlan.ViewModelPath, builtPlan.ViewModelCode, writtenFiles);

                tempRoot = BuildPrefabRoot(builtPlan.PrefabName);
                var prefab = PrefabUtility.SaveAsPrefabAsset(tempRoot, builtPlan.PrefabPath, out var success);
                if (!success || prefab == null)
                    throw new InvalidOperationException($"保存预制体失败：{builtPlan.PrefabPath}");

                AssetDatabase.Refresh();
                error = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                Rollback(plan, writtenFiles);
                error = $"生成失败：{ex.Message}";
                return false;
            }
            finally
            {
                if (tempRoot != null)
                    Object.DestroyImmediate(tempRoot);
            }
        }

        private static void WriteText(string assetPath, string content, List<string> writtenFiles)
        {
            var fullPath = ToAbsolutePath(assetPath);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(fullPath, content, Utf8NoBom);
            writtenFiles.Add(fullPath);
        }

        private static void Rollback(MvxViewGenerationPlan? plan, List<string> writtenFiles)
        {
            for (var i = writtenFiles.Count - 1; i >= 0; i--)
            {
                try
                {
                    if (File.Exists(writtenFiles[i]))
                        File.Delete(writtenFiles[i]);
                }
                catch
                {
                    // 回滚尽力而为，不掩盖原始错误
                }
            }

            if (plan != null && File.Exists(ToAbsolutePath(plan.PrefabPath)))
            {
                try
                {
                    AssetDatabase.DeleteAsset(plan.PrefabPath);
                }
                catch
                {
                    // 同上
                }
            }

            AssetDatabase.Refresh();
        }

        // ───────────────────────── 预制体 ─────────────────────────

        private static GameObject BuildPrefabRoot(string prefabName)
        {
            var root = new GameObject(prefabName, typeof(RectTransform));

            var uiLayer = LayerMask.NameToLayer(MvxViewGenerationConfig.UILayerName);
            root.layer = uiLayer >= 0 ? uiLayer : 5; // 5 = Unity 内置 UI 层

            var rect = (RectTransform)root.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            // 预制体固定带背景 MvxImage
            var background = root.AddComponent<MvxImage>();
            background.color = Color.white;
            background.raycastTarget = false;

            var node = root.AddComponent<MvxUnityVisualNode>();
            InitializeVariables(node);
            return root;
        }

        private static void InitializeVariables(MvxUnityVisualNode node)
        {
            // 显式初始化 VariableArray 及其内部 List，保证根节点上已有空的 variables 列表，
            // 后续在 Inspector 里直接添加绑定变量即可，不会因 null 导致绘制异常。
            var arrayField = typeof(MvxUnityVisualNode).GetField(
                "variables", BindingFlags.Instance | BindingFlags.NonPublic);
            if (arrayField == null)
                return;

            var array = arrayField.GetValue(node) as VariableArray;
            if (array == null)
            {
                array = new VariableArray();
                arrayField.SetValue(node, array);
            }

            var listField = typeof(VariableArray).GetField(
                "variables", BindingFlags.Instance | BindingFlags.NonPublic);
            if (listField != null && listField.GetValue(array) == null)
                listField.SetValue(array, new List<Variable>());
        }

        // ───────────────────────── 代码生成 ─────────────────────────

        private static string BuildViewCode(
            MvxViewGenerationRequest request,
            MvxViewGenerationPlan plan,
            string viewNamespace,
            string viewModelNamespace)
        {
            var viewBase = request.ViewBase;

            var assetKey = (request.AssetKey ?? string.Empty).Trim();
            var hasAssetKey = assetKey.Length > 0
                              && !string.Equals(assetKey, plan.ViewName, StringComparison.Ordinal);

            var usings = new List<string>();
            if (hasAssetKey)
                AddUsing(usings, "MvxCross.EngineAssets");
            AddUsing(usings, "MvxCross.Presenters.Attributes");
            AddUsing(usings, viewBase.Namespace);
            if (!string.Equals(viewNamespace, viewModelNamespace, StringComparison.Ordinal))
                AddUsing(usings, viewModelNamespace);

            var sb = new StringBuilder();
            sb.AppendLine("#nullable enable");
            foreach (var ns in usings)
                sb.AppendLine($"using {ns};");
            sb.AppendLine();
            sb.AppendLine($"namespace {viewNamespace}");
            sb.AppendLine("{");
            sb.AppendLine($"    [{BuildPresentationAttribute(request)}]");
            if (hasAssetKey)
                sb.AppendLine($"    [MvxEngineResource(\"{EscapeString(assetKey)}\")]");
            sb.AppendLine($"    public class {plan.ViewName} : {viewBase.TypeName}<{plan.ViewModelName}>");
            sb.AppendLine("    {");
            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string BuildViewModelCode(
            MvxViewGenerationPlan plan,
            MvxViewModelBaseOption viewModelBase,
            string viewModelNamespace)
        {
            var usings = new List<string>();
            AddUsing(usings, viewModelBase.Namespace);
            AddUsing(usings, "MvvmCross.ViewModels");

            var sb = new StringBuilder();
            sb.AppendLine("#nullable enable");
            foreach (var ns in usings)
                sb.AppendLine($"using {ns};");
            sb.AppendLine();
            sb.AppendLine($"namespace {viewModelNamespace}");
            sb.AppendLine("{");
            sb.AppendLine($"    public class {plan.ViewModelName} : {viewModelBase.TypeName}");
            sb.AppendLine("    {");

            var extraMembers = viewModelBase.ExtraMembers;
            if (extraMembers != null && extraMembers.Length > 0)
            {
                for (var i = 0; i < extraMembers.Length; i++)
                {
                    var member = extraMembers[i];
                    if (string.IsNullOrWhiteSpace(member))
                        continue;
                    sb.AppendLine($"        {member.Trim()}");
                }
            }

            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static void AddUsing(List<string> usings, string? ns)
        {
            if (string.IsNullOrWhiteSpace(ns))
                return;

            var trimmed = ns.Trim();
            if (!usings.Contains(trimmed))
                usings.Add(trimmed);
        }

        private static string BuildPresentationAttribute(MvxViewGenerationRequest request)
        {
            var args = new List<string> { $"\"{EscapeString(request.LayerName.Trim())}\"" };

            if (request.Overlay)
                args.Add("Overlay = true");
            if (request.ReplacePrevious)
                args.Add("ReplacePrevious = true");
            if (request.IsCacheable)
                args.Add("IsCacheable = true");

            if (request.Modal)
            {
                args.Add("Modal = true");
                if (request.Closeable)
                    args.Add("Closeable = true");
                var alpha = request.MaskAlpha.ToString("0.###", CultureInfo.InvariantCulture) + "f";
                args.Add($"MaskAlpha = {alpha}");
            }

            var tag = (request.Tag ?? string.Empty).Trim();
            if (tag.Length > 0)
                args.Add($"Tag = \"{EscapeString(tag)}\"");

            return $"MvxEngineRootPresentation({string.Join(", ", args)})";
        }

        private static string EscapeString(string value)
            => value.Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n")
                    .Replace("\t", "\\t");

        // ───────────────────────── 名称 / 路径校验 ─────────────────────────

        private static bool TryNormalizeBaseName(string? raw, out string baseName, out string error)
        {
            baseName = string.Empty;
            error = string.Empty;

            var name = (raw ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                error = "View 名称不能为空。";
                return false;
            }

            if (name.EndsWith(ViewModelSuffix, StringComparison.Ordinal))
                name = name.Substring(0, name.Length - ViewModelSuffix.Length);
            else if (name.EndsWith(ViewSuffix, StringComparison.Ordinal))
                name = name.Substring(0, name.Length - ViewSuffix.Length);

            if (name.Length == 0)
            {
                error = $"View 名称 '{raw}' 去掉后缀后为空。";
                return false;
            }

            if (char.IsLower(name[0]))
                name = char.ToUpperInvariant(name[0]) + name.Substring(1);

            if (!IsIdentifier(name))
            {
                error = $"View 名称 '{raw}' 不是合法的 C# 标识符（仅允许字母、数字、下划线，且不能以数字开头）。";
                return false;
            }

            if (CSharpKeywords.Contains(name))
            {
                error = $"View 名称 '{raw}' 是 C# 关键字，请换一个名称。";
                return false;
            }

            baseName = name;
            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;
            if (!IsIdentifierStart(value[0]))
                return false;

            for (var i = 1; i < value.Length; i++)
                if (!IsIdentifierPart(value[i]))
                    return false;

            return true;
        }

        private static bool IsIdentifierStart(char c)
            => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';

        private static bool IsIdentifierPart(char c)
            => IsIdentifierStart(c) || (c >= '0' && c <= '9');

        private static bool IsValidNamespace(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            foreach (var segment in value.Split('.'))
            {
                if (!IsIdentifier(segment) || CSharpKeywords.Contains(segment))
                    return false;
            }

            return true;
        }

        private static string NormalizeFolder(string? folder)
        {
            var value = (folder ?? string.Empty).Trim().Replace('\\', '/');
            while (value.Contains("//"))
                value = value.Replace("//", "/");
            while (value.EndsWith("/", StringComparison.Ordinal))
                value = value.Substring(0, value.Length - 1);
            return value;
        }

        private static void ValidateAssetFolder(string folder, string label, List<string> errors)
        {
            if (IsValidAssetFolder(folder))
                return;

            errors.Add($"{label}无效：'{folder}'（必须是 Assets/ 或 Packages/ 下的路径）。");
        }

        private static bool IsValidAssetFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder))
                return false;

            var isAsset = folder == "Assets" || folder.StartsWith("Assets/", StringComparison.Ordinal);
            var isPackage = folder == "Packages" || folder.StartsWith("Packages/", StringComparison.Ordinal);
            if (!isAsset && !isPackage)
                return false;

            foreach (var segment in folder.Split('/'))
            {
                if (string.IsNullOrWhiteSpace(segment) || segment == "." || segment == "..")
                    return false;
            }

            return folder.IndexOfAny(Path.GetInvalidPathChars()) < 0;
        }

        private static void AddIfFileExists(string assetPath, string label, List<string> errors)
        {
            if (File.Exists(ToAbsolutePath(assetPath)))
                errors.Add($"{label} 已存在，未覆盖：{assetPath}");
        }

        private static string ToAbsolutePath(string assetPath)
        {
            var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? string.Empty;
            return Path.Combine(projectRoot, assetPath).Replace('\\', '/');
        }

        private static void EnsureAssetFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
                return;

            var segments = folder.Split('/');
            var current = segments[0];
            for (var i = 1; i < segments.Length; i++)
            {
                var next = current + "/" + segments[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, segments[i]);
                current = next;
            }
        }
    }
}
