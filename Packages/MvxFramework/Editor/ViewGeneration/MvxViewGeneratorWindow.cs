#nullable enable
using System;
using MvxGame.Editor.Builder;
using UnityEditor;
using UnityEngine;

namespace MvxFramework.Editor.ViewGeneration
{
    /// <summary>
    /// 创建 View.cs / ViewModel.cs 及对应预制体的向导窗口。
    /// 默认路径、命名空间、可选基类等取自 <see cref="MvxViewGenerationConfig"/>，窗口内可临时修改。
    /// </summary>
    public sealed class MvxViewGeneratorWindow : EditorWindow
    {
        [SerializeField] private string _viewName = string.Empty;
        [SerializeField] private int _viewBaseIndex;
        [SerializeField] private int _viewModelBaseIndex;
        [SerializeField] private int _layerIndex;

        [SerializeField] private bool _overlay;
        [SerializeField] private bool _isCacheable;
        [SerializeField] private bool _replacePrevious;
        [SerializeField] private bool _modal;
        [SerializeField] private bool _closeable = true;
        [SerializeField] private float _maskAlpha = MvxViewGenerationConfig.DefaultMaskAlpha;
        [SerializeField] private bool _tagEnabled;
        [SerializeField] private string _tag = string.Empty;

        [SerializeField] private string _assetKey = string.Empty;

        [SerializeField] private string _viewOutputFolder = MvxViewGenerationConfig.ViewOutputFolder;
        [SerializeField] private string _viewModelOutputFolder = MvxViewGenerationConfig.ViewModelOutputFolder;
        [SerializeField] private string _prefabOutputFolder = MvxViewGenerationConfig.PrefabOutputFolder;
        [SerializeField] private string _viewNamespace = MvxViewGenerationConfig.ViewNamespace;
        [SerializeField] private string _viewModelNamespace = MvxViewGenerationConfig.ViewModelNamespace;

        [SerializeField] private bool _showAdvanced;
        [SerializeField] private bool _showPreview = true;
        [SerializeField] private string _status = string.Empty;
        [SerializeField] private MessageType _statusType = MessageType.None;

        private Vector2 _scroll;

        [MenuItem(MvxEditorConstants.CreateViewWizard, false, 120)]
        private static void Open()
        {
            var window = GetWindow<MvxViewGeneratorWindow>(true, "创建 View", true);
            window.minSize = new Vector2(620f, 720f);
        }

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(_viewOutputFolder)) _viewOutputFolder = MvxViewGenerationConfig.ViewOutputFolder;
            if (string.IsNullOrEmpty(_viewModelOutputFolder)) _viewModelOutputFolder = MvxViewGenerationConfig.ViewModelOutputFolder;
            if (string.IsNullOrEmpty(_prefabOutputFolder)) _prefabOutputFolder = MvxViewGenerationConfig.PrefabOutputFolder;
            if (string.IsNullOrEmpty(_viewNamespace)) _viewNamespace = MvxViewGenerationConfig.ViewNamespace;
            if (string.IsNullOrEmpty(_viewModelNamespace)) _viewModelNamespace = MvxViewGenerationConfig.ViewModelNamespace;

            if (MvxViewGenerationConfig.ViewBaseOptions.Length > 0)
                _viewBaseIndex = Mathf.Clamp(_viewBaseIndex, 0, MvxViewGenerationConfig.ViewBaseOptions.Length - 1);
            else
                _viewBaseIndex = 0;

            if (MvxViewGenerationConfig.ViewModelBaseOptions.Length > 0)
                _viewModelBaseIndex = Mathf.Clamp(_viewModelBaseIndex, 0, MvxViewGenerationConfig.ViewModelBaseOptions.Length - 1);
            else
                _viewModelBaseIndex = 0;

            if (MvxViewGenerationConfig.LayerNames.Length == 0)
            {
                _layerIndex = 0;
                return;
            }

            if (_layerIndex < 0 || _layerIndex >= MvxViewGenerationConfig.LayerNames.Length)
            {
                _layerIndex = Math.Max(0, Array.IndexOf(
                    MvxViewGenerationConfig.LayerNames, MvxViewGenerationConfig.DefaultLayerName));
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("创建 View / ViewModel / Prefab", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "输入名称（如 Lobby）将生成 LobbyView.cs、LobbyViewModel.cs、LobbyView.prefab；" +
                "View 类名默认即资源 Key，程序集自动扫描，无需手动注册。",
                MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawBasicSection();
            EditorGUILayout.Space();
            DrawPresentationSection();
            EditorGUILayout.Space();
            DrawAdvancedSection();
            EditorGUILayout.Space();

            var request = BuildRequest();
            var hasName = !string.IsNullOrWhiteSpace(_viewName);
            var valid = MvxViewGenerator.TryBuildPlan(request, out var plan, out var errors);

            if (!hasName)
                EditorGUILayout.HelpBox("请输入 View 名称。", MessageType.Info);

            if (valid && plan != null)
            {
                DrawPlanPreview(plan);
            }
            else if (hasName)
            {
                DrawErrors(errors);
            }

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(!valid))
            {
                if (GUILayout.Button("生成", GUILayout.Height(32f)))
                    Generate(request);
            }

            if (!string.IsNullOrEmpty(_status))
            {
                EditorGUILayout.Space();
                EditorGUILayout.HelpBox(_status, _statusType);
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawBasicSection()
        {
            EditorGUI.BeginChangeCheck();
            _viewName = EditorGUILayout.TextField(
                new GUIContent("View 名称", "可输入 Lobby 或 LobbyView，自动推导 View / ViewModel / Prefab 命名"),
                _viewName);
            EditorGUI.EndChangeCheck();

            var viewBases = MvxViewGenerationConfig.ViewBaseOptions;
            if (viewBases.Length > 0)
            {
                var names = new string[viewBases.Length];
                for (var i = 0; i < viewBases.Length; i++)
                    names[i] = viewBases[i].DisplayName;

                EditorGUI.BeginChangeCheck();
                _viewBaseIndex = EditorGUILayout.Popup("View 基类", _viewBaseIndex, names);
                if (EditorGUI.EndChangeCheck())
                    ApplyViewBaseSelection(ResolveViewBase(_viewBaseIndex));
            }
            else
            {
                EditorGUILayout.HelpBox("配置中的 ViewBaseOptions 为空，将使用 MvxEngineView<TViewModel>。", MessageType.Warning);
            }

            var viewModelBases = MvxViewGenerationConfig.ViewModelBaseOptions;
            if (viewModelBases.Length > 0)
            {
                var names = new string[viewModelBases.Length];
                for (var i = 0; i < viewModelBases.Length; i++)
                    names[i] = viewModelBases[i].DisplayName;

                _viewModelBaseIndex = EditorGUILayout.Popup("ViewModel 基类", _viewModelBaseIndex, names);
            }
            else
            {
                EditorGUILayout.HelpBox("配置中的 ViewModelBaseOptions 为空，将使用 MvxEngineViewModel。", MessageType.Warning);
            }

            var currentViewBase = ResolveViewBase(_viewBaseIndex);
            if (!string.IsNullOrEmpty(currentViewBase.RequiredViewModelBase))
            {
                EditorGUILayout.LabelField(
                    $"约束：该 View 基类要求 ViewModel 基类为 {currentViewBase.RequiredViewModelBase}",
                    EditorStyles.miniLabel);
            }

            if (MvxViewGenerationConfig.LayerNames.Length > 0)
            {
                _layerIndex = EditorGUILayout.Popup("展示层", _layerIndex, MvxViewGenerationConfig.LayerNames);
            }
            else
            {
                EditorGUILayout.HelpBox("配置中的 LayerNames 为空，展示层将回退到默认层。", MessageType.Warning);
            }

            _assetKey = EditorGUILayout.TextField(
                new GUIContent("资源 Key 覆盖", "留空或与 View 类名相同时不写 MvxEngineResource"),
                _assetKey);
        }

        private void DrawPresentationSection()
        {
            EditorGUILayout.LabelField("展示属性", EditorStyles.boldLabel);

            _overlay = EditorGUILayout.Toggle(
                new GUIContent("Overlay", "叠加：保留下层视图可见"),
                _overlay);
            _replacePrevious = EditorGUILayout.Toggle(
                new GUIContent("ReplacePrevious", "替换前一个视图：新视图入栈时替换上一个视图"),
                _replacePrevious);
            _isCacheable = EditorGUILayout.Toggle(
                new GUIContent("IsCacheable", "复用实例：同类型视图复用已有实例"),
                _isCacheable);

            _modal = EditorGUILayout.Toggle(
                new GUIContent("Modal", "模态弹窗：附加模态遮罩，拦截下层点击"),
                _modal);
            using (new EditorGUI.DisabledScope(!_modal))
            {
                EditorGUI.indentLevel++;
                _closeable = EditorGUILayout.Toggle(
                    new GUIContent("Closeable", "点击遮罩是否关闭（仅 Modal 生效）"),
                    _closeable);
                _maskAlpha = EditorGUILayout.Slider(
                    new GUIContent("MaskAlpha", "遮罩不透明度：0=透明遮罩但拦截点击，1=全黑"),
                    _maskAlpha, 0f, 1f);
                EditorGUI.indentLevel--;
            }

            _tagEnabled = EditorGUILayout.Toggle(
                new GUIContent("使用 Tag", "自定义复用/缓存键；不勾选则使用类型全名"),
                _tagEnabled);
            using (new EditorGUI.DisabledScope(!_tagEnabled))
            {
                EditorGUI.indentLevel++;
                _tag = EditorGUILayout.TextField("Tag 值", _tag);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.HelpBox(
                "预制体固定带背景 MvxImage 与 MvxUnityVisualNode。",
                MessageType.None);
        }

        private void DrawAdvancedSection()
        {
            _showAdvanced = EditorGUILayout.Foldout(_showAdvanced, "输出路径与命名空间", true);
            if (!_showAdvanced)
                return;

            EditorGUI.indentLevel++;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("默认值来自 MvxViewGenerationConfig", EditorStyles.miniLabel);
            if (GUILayout.Button("恢复默认", GUILayout.Width(80f)))
                RestoreDefaultPaths();
            EditorGUILayout.EndHorizontal();

            _viewOutputFolder = EditorGUILayout.TextField("View 输出目录", _viewOutputFolder);
            _viewModelOutputFolder = EditorGUILayout.TextField("ViewModel 输出目录", _viewModelOutputFolder);
            _prefabOutputFolder = EditorGUILayout.TextField("Prefab 输出目录", _prefabOutputFolder);
            _viewNamespace = EditorGUILayout.TextField("View 命名空间", _viewNamespace);
            _viewModelNamespace = EditorGUILayout.TextField("ViewModel 命名空间", _viewModelNamespace);

            EditorGUI.indentLevel--;
        }

        private void DrawPlanPreview(MvxViewGenerationPlan plan)
        {
            EditorGUILayout.LabelField("将生成", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.LabelField("View", plan.ViewPath);
            EditorGUILayout.LabelField("ViewModel", plan.ViewModelPath);
            EditorGUILayout.LabelField("Prefab", plan.PrefabPath);
            EditorGUI.indentLevel--;

            _showPreview = EditorGUILayout.Foldout(_showPreview, "代码预览", true);
            if (!_showPreview)
                return;

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.LabelField(plan.ViewName + ".cs", EditorStyles.miniBoldLabel);
                EditorGUILayout.TextArea(plan.ViewCode, EditorStyles.textArea, GUILayout.Height(148f));

                EditorGUILayout.LabelField(plan.ViewModelName + ".cs", EditorStyles.miniBoldLabel);
                EditorGUILayout.TextArea(plan.ViewModelCode, EditorStyles.textArea, GUILayout.Height(116f));
            }
        }

        private static void DrawErrors(System.Collections.Generic.List<string> errors)
        {
            foreach (var error in errors)
                EditorGUILayout.HelpBox(error, MessageType.Error);
        }

        private void Generate(MvxViewGenerationRequest request)
        {
            if (MvxViewGenerator.TryGenerate(request, out var plan, out var error))
            {
                _status = $"生成成功：\n{plan!.ViewPath}\n{plan.ViewModelPath}\n{plan.PrefabPath}";
                _statusType = MessageType.Info;

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(plan.PrefabPath);
                if (prefab != null)
                {
                    EditorGUIUtility.PingObject(prefab);
                    Selection.activeObject = prefab;
                }

                // 清空名称，避免下一次界面立即提示“文件已存在”
                _viewName = string.Empty;
                Repaint();
                return;
            }

            _status = error;
            _statusType = MessageType.Error;
        }

        private void ApplyViewBaseSelection(MvxViewBaseOption option)
        {
            if (!string.IsNullOrEmpty(option.RequiredViewModelBase))
            {
                var options = MvxViewGenerationConfig.ViewModelBaseOptions;
                var selected = -1;

                for (var i = 0; i < options.Length; i++)
                {
                    if (string.Equals(options[i].TypeName, option.RequiredViewModelBase, StringComparison.Ordinal))
                    {
                        selected = i;
                        break;
                    }
                    if (selected < 0 && options[i].IsOrDerivesFrom(option.RequiredViewModelBase))
                        selected = i;
                }

                if (selected >= 0)
                    _viewModelBaseIndex = selected;
            }

            if (option.RequiresModal) _modal = true;
            if (option.DisallowsCloseable) _closeable = false;
            if (option.DisallowsReplacePrevious) _replacePrevious = false;
        }

        private MvxViewGenerationRequest BuildRequest()
        {
            var layerName = MvxViewGenerationConfig.DefaultLayerName;
            if (MvxViewGenerationConfig.LayerNames.Length > 0)
            {
                var index = Mathf.Clamp(_layerIndex, 0, MvxViewGenerationConfig.LayerNames.Length - 1);
                layerName = MvxViewGenerationConfig.LayerNames[index];
            }

            return new MvxViewGenerationRequest
            {
                ViewName = _viewName,
                ViewBase = ResolveViewBase(_viewBaseIndex),
                ViewModelBase = ResolveViewModelBase(_viewModelBaseIndex),
                LayerName = layerName,
                Overlay = _overlay,
                IsCacheable = _isCacheable,
                ReplacePrevious = _replacePrevious,
                Modal = _modal,
                Closeable = _closeable,
                MaskAlpha = _maskAlpha,
                Tag = _tagEnabled ? _tag : string.Empty,
                AssetKey = _assetKey,
                ViewOutputFolder = _viewOutputFolder,
                ViewModelOutputFolder = _viewModelOutputFolder,
                PrefabOutputFolder = _prefabOutputFolder,
                ViewNamespace = _viewNamespace,
                ViewModelNamespace = _viewModelNamespace,
            };
        }

        private static MvxViewBaseOption ResolveViewBase(int index)
        {
            var options = MvxViewGenerationConfig.ViewBaseOptions;
            if (options == null || options.Length == 0)
                return new MvxViewBaseOption("MvxEngineView<TViewModel>", "MvxEngineView", "MvxCross.Views");

            return options[Mathf.Clamp(index, 0, options.Length - 1)];
        }

        private static MvxViewModelBaseOption ResolveViewModelBase(int index)
        {
            var options = MvxViewGenerationConfig.ViewModelBaseOptions;
            if (options == null || options.Length == 0)
                return new MvxViewModelBaseOption(
                    "MvxEngineViewModel", "MvxEngineViewModel", "MvxFramework.Runtime.ViewModels");

            return options[Mathf.Clamp(index, 0, options.Length - 1)];
        }

        private void RestoreDefaultPaths()
        {
            _viewOutputFolder = MvxViewGenerationConfig.ViewOutputFolder;
            _viewModelOutputFolder = MvxViewGenerationConfig.ViewModelOutputFolder;
            _prefabOutputFolder = MvxViewGenerationConfig.PrefabOutputFolder;
            _viewNamespace = MvxViewGenerationConfig.ViewNamespace;
            _viewModelNamespace = MvxViewGenerationConfig.ViewModelNamespace;
        }
    }
}
