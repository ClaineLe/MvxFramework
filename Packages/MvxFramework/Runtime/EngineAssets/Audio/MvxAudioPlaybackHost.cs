#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 音频宿主：2 个 BGM AudioSource（交叉淡入淡出）+ 1 个 SFX AudioSource（PlayOneShot，挂在子节点并带软限幅）。
    /// SFX 在播放前做同 clip 时间窗口合并，避免一排单位同帧齐射时 N 个同相位 voice 叠加破音；
    /// 不同 clip 之间互不压制，跨 clip 的峰值由软限幅兜底。
    /// 由 MvxAudioService 创建并 DontDestroyOnLoad，不挂 AudioListener。
    /// WebGL 首次用户手势前：BGM 请求挂起、SFX 丢弃；解锁后自动开始挂起的 BGM。
    /// </summary>
    internal sealed class MvxAudioPlaybackHost : MonoBehaviour
    {
        private sealed class BgmChannel
        {
            public AudioSource Source = null!;
            public float Fade;      // 0..1 淡入淡出系数
            public float Step;      // 每秒系数变化量；0 表示瞬时
            public bool FadeIn;     // 目标：true → 1，false → 0
            public bool Active;     // 是否占用（淡出到 0 后置 false）
        }

        // ---------------- SFX 聚合 / 限流参数 ----------------

        /// <summary>同 clip 最小重播间隔：窗口内到达的请求合并为 1 次播放（保留计数用于轻微增益）。</summary>
        private const float SfxWindowSeconds = 0.04f;

        /// <summary>同一 clip 同时存活的 voice 上限，超出直接丢弃新请求。</summary>
        private const int SfxMaxVoicesPerClip = 4;

        /// <summary>全部 SFX 同时存活的 voice 上限，避免耗尽 Unity 真实 voice 数（AudioManager.RealVoiceCount = 32）。</summary>
        private const int SfxMaxVoicesGlobal = 24;

        /// <summary>单次播放音量上限。</summary>
        private const float SfxMaxSingleScale = 0.9f;

        /// <summary>聚合次数带来的增益上限（避免多人齐射时音量无限放大）。</summary>
        private const float SfxMaxCountBoost = 1.5f;

        /// <summary>等待上送的一次 SFX 请求（同一 clip 在同一窗口内的请求合并到一条）。</summary>
        private sealed class PendingSfx
        {
            public AudioClip Clip = null!;
            public int Count;
            public float MaxScale;
        }

        /// <summary>单个 clip 的播放节流状态。</summary>
        private sealed class ClipPlayState
        {
            public float LastPlayTime = -999f;
        }

        /// <summary>已发出、仍在发声中的 voice（按 clip 长度估算结束时间）。</summary>
        private struct ActiveVoice
        {
            public int ClipId;
            public float EndTime;
        }

        private readonly Dictionary<int, PendingSfx> _pendingSfx = new();
        private readonly Dictionary<int, ClipPlayState> _clipStates = new();
        private readonly List<ActiveVoice> _activeVoices = new();
        private readonly List<int> _flushKeys = new();

        private BgmChannel _channelA = null!;
        private BgmChannel _channelB = null!;
        private BgmChannel? _activeBgm;
        private AudioSource _sfx = null!;

        private float _bgmVolume = 1f;
        private float _sfxVolume = 1f;

        private AudioClip? _pendingBgmClip;
        private bool _pendingBgmLoop;
        private float _pendingBgmFade;

        /// <summary>非 WebGL 平台构造后即解锁；WebGL 等首次用户手势。</summary>
        public bool IsUnlocked { get; private set; }

        private void Awake()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            IsUnlocked = false;
#else
            IsUnlocked = true;
#endif
            _channelA = new BgmChannel { Source = CreateSource(gameObject, 0) };
            _channelB = new BgmChannel { Source = CreateSource(gameObject, 0) };

            // SFX 单独放到子节点：软限幅只作用于 SFX，不影响 BGM。
            var sfxObject = new GameObject("Sfx");
            sfxObject.transform.SetParent(transform, false);
            sfxObject.AddComponent<MvxSfxLimiter>();
            _sfx = CreateSource(sfxObject, 128);
            _sfx.volume = _sfxVolume;
        }

        private static AudioSource CreateSource(GameObject target, int priority)
        {
            AudioSource source = target.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.priority = priority;
            source.volume = 0f;
            return source;
        }

        // ---------------- 音量 ----------------

        public void SetBgmVolume(float volume)
        {
            _bgmVolume = Mathf.Clamp01(volume);
            if (_channelA != null) ApplyBgmVolume(_channelA);
            if (_channelB != null) ApplyBgmVolume(_channelB);
        }

        public void SetSfxVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            if (_sfx != null) _sfx.volume = _sfxVolume;
        }

        private void ApplyBgmVolume(BgmChannel channel)
        {
            if (channel.Active)
                channel.Source.volume = _bgmVolume * channel.Fade;
        }

        // ---------------- BGM ----------------

        public void PlayBgm(AudioClip clip, bool loop, float fadeSeconds)
        {
            if (clip == null)
                return;

            if (!IsUnlocked)
            {
                _pendingBgmClip = clip;
                _pendingBgmLoop = loop;
                _pendingBgmFade = fadeSeconds;
                return;
            }

            BgmChannel next = _activeBgm == _channelA ? _channelB : _channelA;
            if (_activeBgm != null)
                FadeOut(_activeBgm, fadeSeconds);

            // 复用 next：丢弃它可能残留的淡出
            next.Source.Stop();
            next.Source.clip = clip;
            next.Source.loop = loop;
            next.Source.volume = 0f;
            next.Fade = 0f;
            next.Step = StepFor(fadeSeconds);
            next.FadeIn = true;
            next.Active = true;
            next.Source.Play();
            if (next.Step <= 0f)
                next.Fade = 1f;
            next.Source.volume = _bgmVolume * next.Fade;
            _activeBgm = next;
        }

        public void StopBgm(float fadeSeconds)
        {
            _pendingBgmClip = null;
            if (_activeBgm == null)
                return;

            BgmChannel stopping = _activeBgm;
            _activeBgm = null;
            FadeOut(stopping, fadeSeconds);
        }

        private static float StepFor(float fadeSeconds)
            => fadeSeconds <= 0.0001f ? 0f : 1f / fadeSeconds;

        private void FadeOut(BgmChannel channel, float fadeSeconds)
        {
            channel.FadeIn = false;
            channel.Step = StepFor(fadeSeconds);
            if (channel.Step <= 0f)
                StopChannel(channel);
        }

        private void StopChannel(BgmChannel channel)
        {
            channel.Source.Stop();
            channel.Source.clip = null;
            channel.Source.volume = 0f;
            channel.Active = false;
            channel.Fade = 0f;
        }

        // ---------------- SFX ----------------

        public void PlaySfx(AudioClip clip, float volumeScale)
        {
            if (clip == null || !IsUnlocked)
                return;

            float scale = Mathf.Clamp01(volumeScale);
            int id = clip.GetInstanceID();
            if (_pendingSfx.TryGetValue(id, out PendingSfx? pending))
            {
                pending.Count++;
                if (scale > pending.MaxScale)
                    pending.MaxScale = scale;
                return;
            }

            _pendingSfx[id] = new PendingSfx { Clip = clip, Count = 1, MaxScale = scale };
        }

        public void StopAllSfx()
        {
            _pendingSfx.Clear();
            _clipStates.Clear();
            _activeVoices.Clear();
            if (_sfx != null)
                _sfx.Stop();
        }

        /// <summary>
        /// 帧末统一结算本帧及冷却窗口内累计的 SFX 请求：
        /// 同 clip 在一个窗口内只播 1 次（按合并次数做 log 增益），并限制同 clip / 全局的存活 voice 数。
        /// 不同 clip 之间互不压制（否则会出现有的音效完全不播），跨 clip 峰值由软限幅处理。
        /// 放在 LateUpdate 保证同一帧里所有 PlaySfx 调用都已汇总。
        /// </summary>
        private void LateUpdate()
        {
            if (_pendingSfx.Count == 0)
                return;

            if (!IsUnlocked)
            {
                _pendingSfx.Clear();
                return;
            }

            float now = Time.unscaledTime;
            PruneActiveVoices(now);

            _flushKeys.Clear();
            foreach (KeyValuePair<int, PendingSfx> pair in _pendingSfx)
                _flushKeys.Add(pair.Key);

            for (int i = 0; i < _flushKeys.Count; i++)
            {
                int id = _flushKeys[i];
                if (!_pendingSfx.TryGetValue(id, out PendingSfx? pending))
                    continue;

                if (!_clipStates.TryGetValue(id, out ClipPlayState? state))
                {
                    state = new ClipPlayState();
                    _clipStates[id] = state;
                }

                // 窗口冷却中：保留 pending，与后续请求合并到下一次播放
                if (now - state.LastPlayTime < SfxWindowSeconds)
                    continue;

                // 本窗口请求已消费（即使因并发上限被丢弃，也避免过期请求积压后突然爆发）
                _pendingSfx.Remove(id);

                if (CountActiveForClip(id) >= SfxMaxVoicesPerClip)
                    continue;
                if (_activeVoices.Count >= SfxMaxVoicesGlobal)
                    continue;

                float scale = pending.MaxScale * CountBoost(pending.Count);
                if (scale > SfxMaxSingleScale)
                    scale = SfxMaxSingleScale;
                if (scale <= 0.0001f)
                    continue;

                _sfx.PlayOneShot(pending.Clip, scale);
                state.LastPlayTime = now;
                _activeVoices.Add(new ActiveVoice
                {
                    ClipId = id,
                    EndTime = now + Mathf.Max(0.05f, pending.Clip.length),
                });
            }
        }

        private void PruneActiveVoices(float now)
        {
            for (int i = _activeVoices.Count - 1; i >= 0; i--)
            {
                if (_activeVoices[i].EndTime > now)
                    continue;

                _activeVoices[i] = _activeVoices[_activeVoices.Count - 1];
                _activeVoices.RemoveAt(_activeVoices.Count - 1);
            }
        }

        private int CountActiveForClip(int clipId)
        {
            int count = 0;
            for (int i = 0; i < _activeVoices.Count; i++)
            {
                if (_activeVoices[i].ClipId == clipId)
                    count++;
            }

            return count;
        }

        private static float CountBoost(int count)
            => Mathf.Min(1f + 0.25f * Mathf.Log(Mathf.Max(1f, count), 2f), SfxMaxCountBoost);

        // ---------------- 帧更新 ----------------

        private void Update()
        {
            if (!IsUnlocked && DetectUserGesture())
            {
                IsUnlocked = true;
                if (_pendingBgmClip != null)
                {
                    AudioClip clip = _pendingBgmClip;
                    bool loop = _pendingBgmLoop;
                    float fade = _pendingBgmFade;
                    _pendingBgmClip = null;
                    PlayBgm(clip, loop, fade);
                }
            }

            float dt = Time.unscaledDeltaTime;
            UpdateChannel(_channelA, dt);
            UpdateChannel(_channelB, dt);
        }

        private static bool DetectUserGesture()
        {
            return Input.GetMouseButtonDown(0)
                || Input.touchCount > 0
                || Input.anyKeyDown;
        }

        private void UpdateChannel(BgmChannel channel, float dt)
        {
            if (!channel.Active)
                return;

            float target = channel.FadeIn ? 1f : 0f;
            channel.Fade = channel.Step <= 0f
                ? target
                : Mathf.MoveTowards(channel.Fade, target, channel.Step * dt);
            channel.Source.volume = _bgmVolume * channel.Fade;

            if (!channel.FadeIn && channel.Fade <= 0f)
                StopChannel(channel);
        }
    }
}
