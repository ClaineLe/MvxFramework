#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Plugin.Localization;
using UnityEngine;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MvxFramework.Runtime.EngineAssets
{
    public sealed class MvxAtlasSpriteLoader : IMvxSpriteLoader, IDisposable
    {
        private readonly IMvxAtlasProvider       _atlases;
        private readonly IMvxUnityResourceLoader _loader;      // ← 新增：无 '#' 时直载 Sprite
        private readonly ILogger? _log = MvxLogHost.GetLog(nameof(MvxAtlasSpriteLoader));

        private sealed class SpriteEntry
        {
            public Sprite Sprite = null!;
            public string AtlasAddress = string.Empty;
            public string Language = string.Empty;
            public bool   IsDirect;          // true：按普通地址直载（与图集无关）
            public int Refs;
        }

        private readonly string _languageName;
        private readonly object _gate = new();
        private readonly Dictionary<string, SpriteEntry> _sprites = new(StringComparer.Ordinal);
        private bool _disposed;

        public MvxAtlasSpriteLoader(IMvxAtlasProvider atlases,
                                    IMvxUnityResourceLoader loader,
                                    IMvxLanguageService language)
        {
            _atlases = atlases ?? throw new ArgumentNullException(nameof(atlases));
            _loader  = loader  ?? throw new ArgumentNullException(nameof(loader));
            _languageName = language.Current.ToString() ?? throw new ArgumentNullException(nameof(language));
        }

        public static string GetAtlasAddress(string value, char separator = '#')
        {
            if (string.IsNullOrEmpty(value))
                return value ?? string.Empty;

            int index = value.IndexOf(separator);

            if (index < 0)
                return value; // 没有 #，直接复用原字符串，零分配

            if (index == 0)
                return string.Empty; // 复用静态空字符串，零分配

            return value.AsSpan(0, index).ToString(); // 只分配最终字符串一次
        }

        public async Task<Sprite?> LoadAsync(string spriteKey, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(spriteKey))
                return null;

            ct.ThrowIfCancellationRequested();

            SpriteEntry? stale = null;
            lock (_gate)
            {
                if (_sprites.TryGetValue(spriteKey, out var cached))
                {
                    // 直载项与语言无关：不做语言过期判断
                    if (cached.IsDirect ||
                        string.Equals(cached.Language, _languageName, StringComparison.Ordinal))
                    {
                        cached.Refs++;
                        return cached.Sprite;
                    }

                    // 语言已切换：摘掉旧缓存，稍后归还其图集引用
                    _sprites.Remove(spriteKey);
                    stale = cached;
                }
            }

            if (stale != null)
                ReleaseEntry(stale);

            // 不含 '#'：按普通资源地址直载 Sprite（不经过图集）
            if (spriteKey.IndexOf('#') < 0)
                return await LoadDirectAsync(spriteKey, ct);

            var resolved = Resolve(spriteKey);
            if (resolved == null)
                return null;

            var (atlasAddress, spriteName) = resolved.Value;

            var atlas = await _atlases.AcquireAsync(atlasAddress, ct);
            if (atlas == null)
                return null;

            if (ct.IsCancellationRequested)
            {
                _atlases.Release(atlasAddress);          // 取消也要把引用还回去
                return null;
            }

            var sprite = atlas.GetSprite(spriteName);
            if (sprite == null)
            {
                _log?.LogWarning("图集 {Atlas} 里找不到 sprite：{Sprite}", atlasAddress, spriteName);
                _atlases.Release(atlasAddress);
                return null;
            }

            lock (_gate)
            {
                if (_disposed)                       // ★ 宿主已释放：立即归还图集引用，别回填
                {
                    _atlases.Release(atlasAddress);
                    return null;
                }

                _sprites[spriteKey] = new SpriteEntry
                {
                    Sprite       = sprite,
                    AtlasAddress = atlasAddress,
                    Language     = _languageName,
                    Refs         = 1,
                };
            }
            return sprite;
        }

        /// <summary>不含 '#' 的 key：按定位地址直载 Sprite（含取消 / 销毁丢弃 / 引用计数）。</summary>
        private async Task<Sprite?> LoadDirectAsync(string address, CancellationToken ct)
        {
            Sprite? sprite;
            try
            {
                sprite = await _loader.LoadAsync<Sprite>(address, ct);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                // 地址无效 / 类型不符 / 加载异常：YooAsset 会抛，这里统一记一条
                _log?.LogError(ex, "Sprite 直载失败（不是 Sprite 或资源不存在）：{Address}", address);
                return null;
            }

            if (sprite == null)
            {
                // 加载器未抛异常但也没拿到资源
                _log?.LogError("Sprite 不存在（直载）：{Address}", address);
                return null;
            }

            lock (_gate)
            {
                if (_disposed)
                {
                    _ = _loader.UnloadAsync(sprite);
                    return null;
                }

                if (_sprites.TryGetValue(address, out var existing))
                {
                    existing.Refs++;
                    _ = _loader.UnloadAsync(sprite);
                    return existing.Sprite;
                }

                _sprites[address] = new SpriteEntry
                {
                    Sprite   = sprite,
                    IsDirect = true,
                    Refs     = 1,
                };
            }
            return sprite;
        }


        public void Release(string spriteName)
        {
            if (string.IsNullOrWhiteSpace(spriteName))
                return;

            SpriteEntry entry;
            lock (_gate)
            {
                if (!_sprites.TryGetValue(spriteName, out entry!))
                    return;

                if (--entry.Refs > 0)
                    return;

                _sprites.Remove(spriteName);
            }

            ReleaseEntry(entry);
        }

        /// <summary>宿主释放：归还本实例登记的全部引用（图集引用 / 直载 Sprite）。</summary>
        public void Dispose()
        {
            SpriteEntry[] entries;
            lock (_gate)
            {
                if (_disposed)
                    return;
                _disposed = true;

                entries = _sprites.Values.ToArray();
                _sprites.Clear();
            }

            foreach (var entry in entries)
            {
                try { ReleaseEntry(entry); }
                catch (Exception ex) { _log?.LogError(ex, "释放 sprite 引用失败：{Address}", entry.AtlasAddress); }
            }
        }

        /// <summary>按条目类型归还：图集项 → 归还图集引用；直载项 → 卸载 Sprite。</summary>
        private void ReleaseEntry(SpriteEntry entry)
        {
            if (entry.IsDirect)
                _ = _loader.UnloadAsync(entry.Sprite);
            else
                _atlases.Release(entry.AtlasAddress);
        }

        private (string atlasAddress, string spriteName)? Resolve(string spriteKey)
        {
            if (string.IsNullOrEmpty(spriteKey))
                return null;

            int hashIndex = spriteKey.IndexOf('#');
            if (hashIndex < 0)
            {
                // 没有 #：调用方已在 LoadAsync 里分流到直载，这里按原语义返回 null
                return null;
            }

            // atlasAddress = # 前面部分（分配 1 次）
            string atlasAddress = spriteKey.AsSpan(0, hashIndex).ToString();

            // spriteName = # 后面部分（分配 1 次）
            var spriteName = spriteKey.AsSpan(hashIndex + 1).ToString();

            return (atlasAddress, spriteName);
        }
    }
}
