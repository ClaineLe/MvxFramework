namespace MvxGame.Editor.Builder
{
    public static class MvxEditorConstants
    {
        public const string CloudUploadWindow = "Mvx/Tools/Tencent CDN Upload";
        public const string SpriteAtlasRefresherWindow = "Mvx/Tools/SpriteAtlasRefresherWindow";

        /// <summary>补丁包构建窗口（本地出补丁包）。</summary>
        public const string PatchBuildWindow = "Mvx/Build/Patch Builder";
        
        /// <summary>Hierarchy 右键 / GameObject 菜单里的 Mvx UI 创建根节点。</summary>
        public const string CreateMvxUI = "GameObject/Mvx UI";
        
        /// <summary>渠道 / 登录配置窗口。</summary>
        public const string ChannelConfigWindow = "Mvx/Build/Channel Config";
        
        /// <summary>AOT 独立字体子集生成器（从 Localization.csv 收集字符，Static 子集，去首包 OTF 依赖）。</summary>
        public const string AotFontSubsetBuilder = "Mvx/Tools/AOT Font Subset Builder";
        
        /// <summary>启动配置编辑窗口（读写 Assets/Resources/BootConfig.json）。</summary>
        public const string BootConfigWindow = "Mvx/Build/Boot Config";

        /// <summary>View / ViewModel / Prefab 三件套生成向导。</summary>
        public const string CreateViewWizard = "Mvx/Tools/Create View Wizard";
    }
}