#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 音频播放端口：背景音乐 / 音效 / 两路音量。
    /// 表现层只依赖它，不碰 AudioSource。
    /// </summary>
    public interface IMvxAudioService
    {
        // ---------------- 音量（0..1，即时生效并持久化） ----------------

        /// <summary>BGM 音量 0..1（持久化 key: mvx.audio.bgm，默认 1）。</summary>
        float BgmVolume { get; set; }

        /// <summary>音效音量 0..1（持久化 key: mvx.audio.sfx，默认 1）。</summary>
        float SfxVolume { get; set; }

        /// <summary>任一音量发生变化时触发，供设置 UI 同步。</summary>
        event Action? VolumeChanged;

        // ---------------- 背景音乐（内部双 AudioSource 交叉淡入淡出） ----------------

        /// <summary>当前请求播放的 BGM 地址；未在播/已停止为 null。</summary>
        string? CurrentBgm { get; }

        /// <summary>
        /// 播放 BGM。同地址正在播（或正在加载）则忽略；切歌时旧曲淡出、新曲淡入。
        /// WebGL 未完成首次用户手势解锁前挂起，解锁后自动开始。
        /// </summary>
        /// <param name="address">YooAsset 地址（按文件名）</param>
        /// <param name="loop">是否循环</param>
        /// <param name="fadeSeconds">淡入淡出时长，0 表示硬切</param>
        void PlayBgm(string address, bool loop = true, float fadeSeconds = 0.3f);

        /// <summary>停止 BGM（淡出后停止）。</summary>
        void StopBgm(float fadeSeconds = 0.3f);

        // ---------------- 音效（单 AudioSource + PlayOneShot，同 clip 窗口聚合 + 软限幅） ----------------

        /// <summary>
        /// 播放一次音效（支持同时重叠播放）。
        /// 同一 clip 在短时间窗口（40ms）内的多次请求会合并为一次播放，并按请求数做轻微增益，
        /// 同时限制同 clip 并发数，避免大量单位同帧齐射时叠加削波破音；不同 clip 之间互不压制。
        /// clip 未缓存时异步加载完成后补播一次（同地址加载中多次调用合并为一次）；地址无效则忽略。
        /// </summary>
        /// <param name="address">YooAsset 地址（按文件名）</param>
        /// <param name="volumeScale">单次音量系数 0..1，最终音量 = SfxVolume * volumeScale</param>
        void PlaySfx(string address, float volumeScale = 1f);

        /// <summary>批量预加载音效（进大厅 / 进战斗前调用，避免首次触发卡顿）。</summary>
        Task PreloadSfxAsync(IEnumerable<string> addresses);

        /// <summary>停止所有正在播放的音效（切场景时兜底）。</summary>
        void StopAllSfx();
    }
}