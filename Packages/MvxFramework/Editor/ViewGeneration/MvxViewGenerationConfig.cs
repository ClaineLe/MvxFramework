using System;

namespace MvxFramework.Editor.ViewGeneration
{
    /// <summary>View 基类候选项。TViewModel 由生成器自动填入生成的 ViewModel 类名。</summary>
    public sealed class MvxViewBaseOption
    {
        public string DisplayName { get; }
        public string TypeName { get; }
        public string Namespace { get; }

        /// <summary>非空时：选该基类要求 ViewModel 基类名与之匹配（受泛型约束限制）。</summary>
        public string RequiredViewModelBase { get; }

        /// <summary>为 true 时：选该基类必须开启 Modal 呈现属性。</summary>
        public bool RequiresModal { get; }

        /// <summary>为 true 时：选该基类不允许打开 Closeable。</summary>
        public bool DisallowsCloseable { get; }

        /// <summary>为 true 时：选该基类不允许打开 ReplacePrevious。</summary>
        public bool DisallowsReplacePrevious { get; }

        public MvxViewBaseOption(
            string displayName,
            string typeName,
            string ns,
            string requiredViewModelBase = "",
            bool requiresModal = false,
            bool disallowsCloseable = false,
            bool disallowsReplacePrevious = false)
        {
            DisplayName = displayName;
            TypeName = typeName;
            Namespace = ns;
            RequiredViewModelBase = requiredViewModelBase;
            RequiresModal = requiresModal;
            DisallowsCloseable = disallowsCloseable;
            DisallowsReplacePrevious = disallowsReplacePrevious;
        }
    }

    /// <summary>ViewModel 基类候选项。</summary>
    public sealed class MvxViewModelBaseOption
    {
        public string DisplayName { get; }
        public string TypeName { get; }
        public string Namespace { get; }

        /// <summary>祖先基类名（不含自身），仅用于生成器校验兼容性，不参与代码生成。</summary>
        public string[] BaseTypeNames { get; set; } = Array.Empty<string>();

        /// <summary>生成类体内需要补齐的抽象成员代码（每项一行，可留空）。</summary>
        public string[] ExtraMembers { get; }

        public MvxViewModelBaseOption(string displayName, string typeName, string ns, params string[] extraMembers)
        {
            DisplayName = displayName;
            TypeName = typeName;
            Namespace = ns;
            ExtraMembers = extraMembers ?? new string[0];
        }

        public bool IsOrDerivesFrom(string baseTypeName)
        {
            if (string.IsNullOrEmpty(baseTypeName)) return true;
            if (string.Equals(TypeName, baseTypeName, StringComparison.Ordinal)) return true;

            for (var i = 0; i < BaseTypeNames.Length; i++)
            {
                if (string.Equals(BaseTypeNames[i], baseTypeName, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// View 生成向导的默认配置。
    /// <para>修改这里即可调整默认输出目录、命名空间、可选展示层、可选基类等；向导窗口里仍可临时修改。</para>
    /// </summary>
    public static class MvxViewGenerationConfig
    {
        public const string ViewOutputFolder = "Assets/HotAssemblies/Presentation/Views";
        public const string ViewModelOutputFolder = "Assets/HotAssemblies/Presentation/ViewModels";
        public const string PrefabOutputFolder = "Assets/GameRes/Prefabs";

        public const string ViewNamespace = "MvxGame.HotAssemblies.Presentation.Views";
        public const string ViewModelNamespace = "MvxGame.HotAssemblies.Presentation.ViewModels";

        /// <summary>向导默认选中的展示层。</summary>
        public const string DefaultLayerName = "Screen";

        /// <summary>向导展示层下拉项（对应各工程 MvxEngineLayerDefinition 的层名）。</summary>
        public static readonly string[] LayerNames =
        {
            "Screen",
            "Popup",
            "Cutscene",
        };

        /// <summary>模态弹窗的遮罩默认不透明度。</summary>
        public const float DefaultMaskAlpha = 0.8f;

        /// <summary>可选 View 基类（下拉第一项为默认）。</summary>
        public static readonly MvxViewBaseOption[] ViewBaseOptions =
        {
            new MvxViewBaseOption(
                "MvxEngineView<TViewModel>", "MvxEngineView", "MvxCross.Views",
                requiredViewModelBase: "MvxEngineViewModel"),
            new MvxViewBaseOption(
                "MvxListItemView<TViewModel>", "MvxListItemView", "MvxCross.Views",
                requiredViewModelBase: "MvxListItemViewModel"),
            new MvxViewBaseOption(
                "MvxDialogView<TViewModel>", "MvxDialogView", "MvvmCross.Plugin.Interactions.Views",
                requiredViewModelBase: "MvxEngineViewModel",
                requiresModal: true,
                disallowsCloseable: true,
                disallowsReplacePrevious: true),
        };

        /// <summary>可选 ViewModel 基类（下拉第一项为默认）。</summary>
        public static readonly MvxViewModelBaseOption[] ViewModelBaseOptions =
        {
            new MvxViewModelBaseOption("MvxEngineViewModel", "MvxEngineViewModel", "MvxFramework.Runtime.ViewModels"),
            new MvxViewModelBaseOption(
                "MvxListItemViewModel", "MvxListItemViewModel", "MvxCross.ViewModels",
                "public override string? Identity => string.Empty;")
            {
                BaseTypeNames = new[] { "MvxEngineViewModel" },
            },
        };

        /// <summary>生成的预制体根节点所在 Layer。</summary>
        public const string UILayerName = "UI";
    }
}
