#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Plugin.Settings;
using MvxFramework.Runtime.EngineAssets.YooAssets;
using UnityEngine;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 音频服务实现：BGM（双源交叉淡入淡出）+ SFX（单源 PlayOneShot，宿主侧做同 clip 聚合/限流/软限幅）+ 双音量持久化。
    /// 资源通过 IYooAssetLoader 按地址加载并缓存；宿主由本类在构造时创建（DontDestroyOnLoad）。
    /// </summary>
    internal sealed class MvxAudioService : IMvxAudioService, IDisposable
    {
        private readonly IYooAssetLoader _loader;
        private readonly IMvxSettingsStore _settingsStore;
        private readonly ILogger? _log = MvxLogHost.GetLog(nameof(MvxAudioService));
        private readonly MvxAudioPlaybackHost _host;

        // 地址 → 已加载 clip（BGM 与 SFX 共用缓存）
        private readonly Dictionary<string, AudioClip> _clips = new(StringComparer.Ordinal);
        // 地址 → 进行中的加载任务（并发合并）
        private readonly Dictionary<string, Task<AudioClip?>> _loading = new(StringComparer.Ordinal);
        // 加载失败过的地址，避免反复重试刷日志
        private readonly HashSet<string> _failed = new(StringComparer.Ordinal);
        // 加载中再次请求 SFX：地址 → 最新 volumeScale，加载完成后补播一次
        private readonly Dictionary<string, float> _loadingSfx = new(StringComparer.Ordinal);

        private float _bgmVolume;
        private float _sfxVolume;

        private string? _currentBgm;
        private int _bgmGeneration;
        private bool _disposed;

        public MvxAudioService(IYooAssetLoader loader, IMvxSettingsStore settingsStore)
        {
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
            _settingsStore = settingsStore ?? throw new ArgumentNullException(nameof(settingsStore));

            _bgmVolume = ReadVolume(MvxAudioSettingsKeys.BgmVolume);
            _sfxVolume = ReadVolume(MvxAudioSettingsKeys.SfxVolume);

            var go = new GameObject("[MvxAudio]");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _host = go.AddComponent<MvxAudioPlaybackHost>();
            _host.SetBgmVolume(_bgmVolume);
            _host.SetSfxVolume(_sfxVolume);
        }

        // ---------------- 音量 ----------------

        public float BgmVolume
        {
            get => _bgmVolume;
            set
            {
                float v = Mathf.Clamp01(value);
                if (Mathf.Approximately(v, _bgmVolume))
                    return;

                _bgmVolume = v;
                _host.SetBgmVolume(v);
                WriteVolume(MvxAudioSettingsKeys.BgmVolume, v);
                VolumeChanged?.Invoke();
            }
        }

        public float SfxVolume
        {
            get => _sfxVolume;
            set
            {
                float v = Mathf.Clamp01(value);
                if (Mathf.Approximately(v, _sfxVolume))
                    return;

                _sfxVolume = v;
                _host.SetSfxVolume(v);
                WriteVolume(MvxAudioSettingsKeys.SfxVolume, v);
                VolumeChanged?.Invoke();
            }
        }

        public event Action? VolumeChanged;

        private float ReadVolume(string key)
        {
            string? raw = _settingsStore.GetString(key);
            if (string.IsNullOrWhiteSpace(raw))
                return 1f;

            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                ? Mathf.Clamp01(value)
                : 1f;
        }

        private void WriteVolume(string key, float value)
            => _settingsStore.SetString(key, value.ToString("R", CultureInfo.InvariantCulture));

        // ---------------- BGM ----------------

        public string? CurrentBgm => _currentBgm;

        public void PlayBgm(string address, bool loop = true, float fadeSeconds = 0.3f)
        {
            if (_disposed)
                return;

            if (string.IsNullOrWhiteSpace(address))
            {
                StopBgm(fadeSeconds);
                return;
            }

            // 同地址请求忽略（正在播 / 正在加载 / 已挂起等待手势解锁）
            if (string.Equals(_currentBgm, address, StringComparison.Ordinal))
                return;

            _currentBgm = address;
            int generation = ++_bgmGeneration;

            if (_clips.TryGetValue(address, out AudioClip? cached) && cached != null)
            {
                _host.PlayBgm(cached, loop, fadeSeconds);
                return;
            }

            _ = LoadAndPlayBgmAsync(address, loop, fadeSeconds, generation);
        }

        public void StopBgm(float fadeSeconds = 0.3f)
        {
            if (_disposed)
                return;

            _currentBgm = null;
            _bgmGeneration++;
            _host.StopBgm(fadeSeconds);
        }

        private async Task LoadAndPlayBgmAsync(string address, bool loop, float fadeSeconds, int generation)
        {
            AudioClip? clip = await GetOrLoadClipAsync(address);

            if (clip == null)
            {
                if (!_disposed && generation == _bgmGeneration)
                    _currentBgm = null;
                return;
            }

            if (_disposed || generation != _bgmGeneration)
                return;

            _host.PlayBgm(clip, loop, fadeSeconds);
        }

        // ---------------- SFX ----------------

        public void PlaySfx(string address, float volumeScale = 1f)
        {
            if (_disposed || string.IsNullOrWhiteSpace(address))
                return;

            if (_clips.TryGetValue(address, out AudioClip? clip) && clip != null)
            {
                _host.PlaySfx(clip, volumeScale);
                return;
            }

            if (_failed.Contains(address))
                return;

            // 正在加载：合并为加载完成后补播一次（覆盖为最新 volumeScale）
            _loadingSfx[address] = volumeScale;
            if (!_loading.ContainsKey(address))
                _ = LoadAndPlayPendingSfxAsync(address);
        }

        private async Task LoadAndPlayPendingSfxAsync(string address)
        {
            AudioClip? clip = await GetOrLoadClipAsync(address);

            if (!_loadingSfx.TryGetValue(address, out float scale))
                return;

            _loadingSfx.Remove(address);

            if (clip == null || _disposed)
                return;

            _host.PlaySfx(clip, scale);
        }

        public async Task PreloadSfxAsync(IEnumerable<string> addresses)
        {
            if (addresses == null)
                return;

            var tasks = new List<Task>();
            foreach (string address in addresses)
            {
                if (string.IsNullOrWhiteSpace(address))
                    continue;
                if (_clips.ContainsKey(address) || _failed.Contains(address) || _loading.ContainsKey(address))
                    continue;

                tasks.Add(GetOrLoadClipAsync(address));
            }

            if (tasks.Count > 0)
                await Task.WhenAll(tasks);
        }

        public void StopAllSfx()
        {
            if (!_disposed)
                _host.StopAllSfx();
        }

        // ---------------- 加载与缓存 ----------------

        private async Task<AudioClip?> GetOrLoadClipAsync(string address)
        {
            if (_clips.TryGetValue(address, out AudioClip? cached) && cached != null)
                return cached;

            if (_failed.Contains(address))
                return null;

            if (_loading.TryGetValue(address, out Task<AudioClip?>? running))
                return await running;

            Task<AudioClip?> task = LoadClipCoreAsync(address);
            _loading[address] = task;

            try
            {
                return await task;
            }
            finally
            {
                if (_loading.TryGetValue(address, out Task<AudioClip?>? current) && ReferenceEquals(current, task))
                    _loading.Remove(address);
            }
        }

        private async Task<AudioClip?> LoadClipCoreAsync(string address)
        {
            try
            {
                AudioClip clip = await _loader.LoadAsync<AudioClip>(address);
                _clips[address] = clip;
                return clip;
            }
            catch (Exception ex)
            {
                _failed.Add(address);
                _log?.LogWarning(ex, "[Audio] 加载音频失败 address={Address}", address);
                return null;
            }
        }

        // ---------------- 释放 ----------------

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _clips.Clear();
            _loading.Clear();
            _loadingSfx.Clear();
            _failed.Clear();

            if (_host != null)
                UnityEngine.Object.Destroy(_host.gameObject);
        }
    }
}
