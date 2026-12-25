using MvxFramework.Runtime.Views;
using MvxFramework.Runtime.Views.Components;
using MvxGame.Editor.Builder;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Editor.Views.Components
{
    /// <summary>
    /// Hierarchy 右键 / GameObject 菜单里的 Mvx UI 创建入口。
    /// <para>只负责出厂默认值；创建、摆放、Undo 全部交给 <see cref="MvxUIElementFactory"/>。</para>
    /// </summary>
    internal static class MvxUICreateMenu
    {
        private const string MenuRoot = MvxEditorConstants.CreateMvxUI;

        private static class Priority
        {
            public const int Panel        = -2100;
            public const int Image        = -2101;
            public const int Text         = -2102;
            public const int Button       = -2103;
            public const int Slider       = -2104;
            public const int InputField   = -2105;
            public const int TitleContent = -2106;
            public const int Canvas       = -2120;
            public const int EventSystem  = -2121;
        }

        // ───────────────────────── 默认值 ─────────────────────────

        /// <summary>前景文本默认颜色：#323232。</summary>
        private static readonly Color PrimaryTextColor = new Color32(0x32, 0x32, 0x32, 0xFF);

        /// <summary>占位符默认颜色：#323232，半透明。</summary>
        private static readonly Color PlaceholderTextColor = new Color32(0x32, 0x32, 0x32, 0x80);

        /// <summary>
        /// TitleContent 的默认几何与排版。
        /// <para>数值取自 Common/Base/Widgets/TitleContent.prefab，便于和现有美术图对齐。</para>
        /// </summary>
        private static class TitleContentDefaults
        {
            public static readonly Vector2 RootSize    = new Vector2(480f, 800f);  // 原 482.71 x 818.4，取整
            public static readonly Vector2 TitleAnchor = new Vector2(0.5f, 1f);    // 顶部居中
            public static readonly Vector2 TitleOffset = new Vector2(0f, -12f);
            public static readonly Vector2 TitleSize   = new Vector2(0f, 94f);     // 宽 0：交给 ContentSizeFitter

            public const float TitleFontSize = 36f;

            public static readonly Vector4 TitleTextMargin = new Vector4(55f, 0f, 62f, 0f);   // left/top/right/bottom
            public static readonly Vector4 ViewportPadding = new Vector4(35f, 25f, 35f, 60f); // left/bottom/right/top
        }
        
        /// <summary>
        /// Slider 的默认几何，取自 LobbyStoreBoxView.sliderProgress：
        /// Fill 相对 root 左右各内缩 6px，value=0 才能裁干净、value=1 时 padding.right = 6。
        /// </summary>
        private static class SliderDefaults
        {
            public static readonly Vector2 RootSize  = new Vector2(250f, 32f);
            public static readonly Vector2 FillSize  = new Vector2(238f, 24f);   // = RootSize - 6 * 2
            public static readonly Vector2 LabelSize = new Vector2(0f, 32f);     // 宽 0：TMP 自发撑开

            public const float LabelFontSize = 24f;
        }

        // ───────────────────────── 元素 ─────────────────────────

        [MenuItem(MenuRoot + "/Mvx Panel", false, Priority.Panel)]
        private static void CreatePanel(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxPanel"))
            {
                var image = MvxUIElementFactory.CreateStretched<MvxImage>(command, "MvxPanel");
                image.sprite = BuiltinSprite("UI/Skin/Background.psd");
                image.type = Image.Type.Sliced;
            }
        }

        [MenuItem(MenuRoot + "/Mvx Image", false, Priority.Image)]
        private static void CreateImage(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxImage"))
            {
                var image = MvxUIElementFactory.Create<MvxImage>(
                    command, "MvxImage", new Vector2(100f, 100f));

                image.sprite = BuiltinSprite("UI/Skin/UISprite.psd");
            }
        }

        [MenuItem(MenuRoot + "/Mvx Text", false, Priority.Text)]
        private static void CreateText(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxText"))
            {
                var text = MvxUIElementFactory.Create<MvxText>(
                    command, "MvxText", new Vector2(200f, 50f));
                ApplyCenteredLabel(text, "New Text", Color.white, 24f);
            }
        }

        [MenuItem(MenuRoot + "/Mvx Button", false, Priority.Button)]
        private static void CreateButton(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxButton"))
            {
                var background = MvxUIElementFactory.Create<MvxImage>(
                    command, "MvxButton", new Vector2(160f, 40f), typeof(MvxButton));

                var button = background.GetComponent<MvxButton>();

                background.sprite = BuiltinSprite("UI/Skin/UISprite.psd");
                background.type = Image.Type.Sliced;
                button.targetGraphic = background;

                var label = MvxUIElementFactory.CreateChild<MvxText>(button.gameObject, "Text");
                ApplyCenteredLabel(label, "Button", PrimaryTextColor, 24f);
            }
        }

        [MenuItem(MenuRoot + "/Mvx Slider", false, Priority.Slider)]
        private static void CreateSlider(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxSlider"))
            {
                // 根：轨道底图 + 裁剪 + 进度驱动
                // MvxSlider 自带 [RequireComponent(RectMask2D)]，这里显式列出保证组件顺序可预期
                var track = MvxUIElementFactory.Create<MvxImage>(
                    command, "MvxSlider", SliderDefaults.RootSize,
                    typeof(RectMask2D), typeof(MvxSlider));

                track.sprite = BuiltinSprite("UI/Skin/Background.psd");
                track.type = Image.Type.Sliced;
                track.raycastTarget = false;                 // 纯展示，不拦射线

                // 填充条：左右各内缩 6px，被 RectMask2D 从右往左裁
                var fill = MvxUIElementFactory.CreateChildAnchored<MvxImage>(
                    track.gameObject, "Fill",
                    new Vector2(0.5f, 0.5f), Vector2.zero, SliderDefaults.FillSize);

                fill.sprite = BuiltinSprite("UI/Skin/UISprite.psd");
                fill.type = Image.Type.Sliced;
                fill.raycastTarget = false;

                // 进度文字：和参考结构一致，挂在裁剪区内、居中
                var label = MvxUIElementFactory.CreateChildAnchored<MvxText>(
                    track.gameObject, "txtProgress",
                    new Vector2(0.5f, 0.5f), Vector2.zero, SliderDefaults.LabelSize);

                ApplyCenteredLabel(label, "0/100", Color.white, SliderDefaults.LabelFontSize);

                // 回填引用并置满进度（和 prefab 一致）
                var slider = track.GetComponent<MvxSlider>();
                slider.Fill = fill.rectTransform;
                slider.value = 1f;
            }
        }
        
        [MenuItem(MenuRoot + "/Mvx Input Field", false, Priority.InputField)]
        private static void CreateInputField(MenuCommand command)
        {
            using (new MvxUndoScope("Create MvxInputField"))
            {
                var input = MvxUIElementFactory.Create<TMP_InputField>(
                    command, "MvxInputField", new Vector2(300f, 50f), typeof(MvxImage));

                var background = input.GetComponent<MvxImage>();
                background.sprite = BuiltinSprite("UI/Skin/InputFieldBackground.psd");
                background.type = Image.Type.Sliced;
                input.targetGraphic = background;

                // 视口：负责裁剪溢出文本，四周留 10 / 6 的内边距
                var viewport = MvxUIElementFactory.CreateChildArea(
                    input.gameObject, "Text Area", new Vector4(10f, 6f, 10f, 6f), typeof(RectMask2D));

                var placeholder = MvxUIElementFactory.CreateChild<MvxText>(viewport.gameObject, "Placeholder");
                ApplyFieldLabel(placeholder, "Enter text...", PlaceholderTextColor, 24f);

                var text = MvxUIElementFactory.CreateChild<MvxText>(viewport.gameObject, "Text");
                ApplyFieldLabel(text, string.Empty, PrimaryTextColor, 24f);

                // TMP_InputField 的四个必要引用，缺一个输入就不可用
                input.textViewport  = viewport;
                input.textComponent = text;
                input.placeholder   = placeholder;
                input.lineType      = TMP_InputField.LineType.SingleLine;
                input.pointSize     = 24f;
                input.caretColor    = PrimaryTextColor;
            }
        }

        [MenuItem(MenuRoot + "/Mvx Title Content", false, Priority.TitleContent)]
        private static void CreateTitleContent(MenuCommand command)
        {
            using (new MvxUndoScope("Create TitleContent"))
            {
                // ── 根：背景 + 视觉节点（可作为嵌套视图根）
                var root = MvxUIElementFactory.Create<MvxImage>(
                    command, "TitleContent", TitleContentDefaults.RootSize, typeof(MvxUnityVisualNode));

                root.sprite = BuiltinSprite("UI/Skin/Background.psd");
                root.type = Image.Type.Sliced;

                // ── 标题栏：钉在顶部居中，宽度由 ContentSizeFitter 按文本撑开
                var title = MvxUIElementFactory.CreateChildAnchored<MvxImage>(
                    root.gameObject, "Title",
                    TitleContentDefaults.TitleAnchor,
                    TitleContentDefaults.TitleOffset,
                    TitleContentDefaults.TitleSize,
                    typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));

                title.sprite = BuiltinSprite("UI/Skin/UISprite.psd");
                title.type = Image.Type.Sliced;

                var layout = title.GetComponent<HorizontalLayoutGroup>();
                layout.childAlignment         = TextAnchor.MiddleCenter;
                layout.childControlWidth      = true;
                layout.childControlHeight     = true;
                layout.childForceExpandWidth  = false;
                layout.childForceExpandHeight = false;

                var fitter = title.GetComponent<ContentSizeFitter>();
                fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                fitter.verticalFit   = ContentSizeFitter.FitMode.Unconstrained;

                // ── 标题文本：尺寸由 LayoutGroup 接管，左右 margin 提供内边距
                var titleText = MvxUIElementFactory.CreateChild<MvxText>(title.gameObject, "txtTitle");
                ApplyCenteredLabel(titleText, "标题", Color.white, TitleContentDefaults.TitleFontSize);
                titleText.margin = TitleContentDefaults.TitleTextMargin;
                titleText.raycastTarget = false;

                // ── 内容视口：纯容器，由使用方绑定嵌套视图
                MvxUIElementFactory.CreateChildArea(
                    root.gameObject, "ViewPort", TitleContentDefaults.ViewportPadding);
            }
        }

        // ───────────────────────── 容器 ─────────────────────────

        [MenuItem(MenuRoot + "/Mvx Canvas", false, Priority.Canvas)]
        private static void CreateCanvasMenu(MenuCommand command)
        {
            using (new MvxUndoScope("Create Canvas"))
                MvxUIElementFactory.CreateCanvas(command);
        }

        [MenuItem(MenuRoot + "/Event System", false, Priority.EventSystem)]
        private static void CreateEventSystemMenu(MenuCommand command)
        {
            using (new MvxUndoScope("Create EventSystem"))
                MvxUIElementFactory.CreateEventSystem(command);
        }

        // ───────────────────────── 文本默认值 ─────────────────────────

        /// <summary>按钮 / 普通文本：水平垂直居中。</summary>
        private static void ApplyCenteredLabel(MvxText text, string content, Color color, float fontSize)
        {
            ApplyBaseLabel(text, content, color, fontSize);
            text.alignment = TextAlignmentOptions.Center;
        }

        /// <summary>输入框文本：左对齐垂直居中（输入类文本的通用形态）。</summary>
        private static void ApplyFieldLabel(MvxText text, string content, Color color, float fontSize)
        {
            ApplyBaseLabel(text, content, color, fontSize);
            text.alignment = TextAlignmentOptions.Left;
        }

        private static void ApplyBaseLabel(MvxText text, string content, Color color, float fontSize)
        {
            text.text          = content;
            text.fontSize      = fontSize;
            text.color         = color;
            text.raycastTarget = false;

            var font = ResolveDefaultFont();
            if (font != null) text.font = font;
        }

        // ───────────────────────── 资源 ─────────────────────────

        private static Sprite BuiltinSprite(string path)
            => AssetDatabase.GetBuiltinExtraResource<Sprite>(path);

        private static TMP_FontAsset ResolveDefaultFont()
        {
            var font = TMP_Settings.defaultFontAsset;
            if (font != null) return font;

            // 兜底：工程里第一个 TMP 字体，避免文本白屏
            var guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            return guids.Length == 0
                ? null
                : AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}
