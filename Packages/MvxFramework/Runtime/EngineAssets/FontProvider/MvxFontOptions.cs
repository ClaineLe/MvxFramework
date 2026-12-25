#nullable enable
namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 字体相关配置。业务层负责提供全局 fallback 字体 key。
    /// </summary>
    public sealed class MvxFontOptions
    {
        /// <summary>
        /// 全局 fallback 字体 key，例如 "SimHei SDF"。
        /// 留空会在取字体时抛错。
        /// </summary>
        public readonly string FontKey;

        public MvxFontOptions(string fontKey)
        {
            FontKey = fontKey;
        }
    }
}