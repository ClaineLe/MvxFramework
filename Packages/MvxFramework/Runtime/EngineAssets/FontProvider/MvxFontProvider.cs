#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvxFramework.Runtime.EngineAssets.YooAssets;
using TMPro;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 字体提供者：直接按 Addressable 名加载字体资产，不做多语言字体。
    /// </summary>
    public sealed class MvxFontProvider : IMvxFontProvider, IDisposable
    {
        private readonly IYooAssetLoader _loader;
        private readonly MvxFontOptions _options;
        private readonly ILogger? _log = MvxLogHost.GetLog(nameof(MvxFontProvider));

        private readonly object _gate = new();

        // 地址 → 已加载字体
        private readonly Dictionary<string, TMP_FontAsset> _fonts = new(StringComparer.Ordinal);

        // 地址 → 进行中的加载任务（并发合并）
        private readonly Dictionary<string, Task<TMP_FontAsset?>> _tasks = new(StringComparer.Ordinal);

        // 请求过的地址，RefreshAsync 时统一重载
        private readonly HashSet<string> _requested = new(StringComparer.Ordinal);

        private TMP_FontAsset? _default;
        private bool _disposed;

        public event Action<string?>? FontChanged;

        public TMP_FontAsset? Default => _default;

        public MvxFontProvider(IYooAssetLoader loader, MvxFontOptions options)
        {
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public async Task WarmupAsync(CancellationToken ct = default) => await GetAsync(ct: ct);
        

        public TMP_FontAsset? GetCached(string? address = null)
        {
            var key = Normalize(address);
            if (key == null)
                return null;

            lock (_gate)
                return _fonts.GetValueOrDefault(key);
        }

        public async Task<TMP_FontAsset> GetAsync(string? fontAddress = null, CancellationToken ct = default)
        {
            var defaultAddress = Normalize(null);
            if (defaultAddress == null)
                throw new InvalidOperationException(
                    "[MvxFont] 未配置字体地址：请注册 MvxFontOptions 并在 FontKey 里填写字体的 Addressable 名。");

            var target = Normalize(fontAddress) ?? defaultAddress;

            lock (_gate)
                _requested.Add(target);

            var font = await LoadCachedAsync(target, ct);

            // 控件指定了别的字体地址但加载失败 → 回退默认字体
            if (font == null && !string.Equals(target, defaultAddress, StringComparison.Ordinal))
            {
                _log?.LogWarning("[MvxFont] 指定字体地址加载失败，回退默认字体：Address={Address}", target);

                lock (_gate)
                    _requested.Add(defaultAddress);

                font = await LoadCachedAsync(defaultAddress, ct);
            }

            if (font == null)
                throw new InvalidOperationException(
                    $"[MvxFont] 字体加载失败：Address={target}（默认 Address={defaultAddress}）");

            if (string.Equals(target, defaultAddress, StringComparison.Ordinal))
            {
                lock (_gate)
                    _default = font;
            }

            return font;
        }

        public async Task RefreshAsync(CancellationToken ct = default)
        {
            string[] addresses;
            string? defaultAddress;

            lock (_gate)
            {
                defaultAddress = NormalizeUnsafe(_options.FontKey);

                addresses = new string[_requested.Count];
                _requested.CopyTo(addresses);

                _fonts.Clear();
                _default = null;
            }

            try
            {
                await GetAsync(null, ct);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { _log?.LogError(ex, "[MvxFont] 刷新默认字体失败"); }

            FontChanged?.Invoke(null);

            foreach (var t in addresses)
            {
                if (_disposed)
                    return;

                if (string.Equals(t, defaultAddress, StringComparison.Ordinal))
                    continue;

                try
                {
                    await GetAsync(t, ct);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    _log?.LogError(ex, "[MvxFont] 刷新字体失败：Address={Address}", t);
                }

                FontChanged?.Invoke(t);
            }
        }

        private string? Normalize(string? fontAddress)
            => string.IsNullOrWhiteSpace(fontAddress) ? NormalizeUnsafe(_options.FontKey) : fontAddress;

        private static string? NormalizeUnsafe(string? fontAddress)
            => string.IsNullOrWhiteSpace(fontAddress) ? null : fontAddress;

        private async Task<TMP_FontAsset?> LoadCachedAsync(string fontAddress, CancellationToken ct)
        {
            Task<TMP_FontAsset?> task;

            lock (_gate)
            {
                if (_fonts.TryGetValue(fontAddress, out var cached))
                    return cached;

                if (!_tasks.TryGetValue(fontAddress, out task))
                {
                    task = LoadCoreAsync(fontAddress, ct);
                    _tasks[fontAddress] = task;
                }
            }

            try
            {
                return await task;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                _log?.LogDebug(ex, "[MvxFont] 字体加载失败：Address={Address}", fontAddress);
                return null;
            }
            finally
            {
                lock (_gate)
                    _tasks.Remove(fontAddress);
            }
        }

        private async Task<TMP_FontAsset?> LoadCoreAsync(string fontAddress, CancellationToken ct)
        {
            var font = await _loader.LoadAsync<TMP_FontAsset>(fontAddress, ct);
            if (font == null)
                return null;

            lock (_gate)
            {
                if (_disposed)
                {
                    _ = _loader.UnloadAsync(font);
                    return null;
                }

                _fonts[fontAddress] = font;
            }

            return font;
        }

        public void Dispose()
        {
            TMP_FontAsset[] fonts;

            lock (_gate)
            {
                if (_disposed)
                    return;

                _disposed = true;

                fonts = new TMP_FontAsset[_fonts.Count];
                _fonts.Values.CopyTo(fonts, 0);

                _fonts.Clear();
                _tasks.Clear();
                _requested.Clear();
                _default = null;
            }

            foreach (var font in fonts)
            {
                try { _ = _loader.UnloadAsync(font); }
                catch (Exception ex) { _log?.LogError(ex, "[MvxFont] 释放字体失败"); }
            }
        }
    }
}
