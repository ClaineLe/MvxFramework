#nullable enable

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>音频相关持久化 key（写入 IMvxSettingsStore → 平台存储 → WebGL localStorage）。</summary>
    internal static class MvxAudioSettingsKeys
    {
        public const string BgmVolume = "mvx.audio.bgm";
        public const string SfxVolume = "mvx.audio.sfx";
    }
}