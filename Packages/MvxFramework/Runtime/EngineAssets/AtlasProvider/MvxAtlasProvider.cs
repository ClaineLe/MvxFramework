#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Plugin.Localization;
using MvxFramework.Runtime.EngineAssets.YooAssets;
using UnityEngine.U2D;

namespace MvxFramework.Runtime.EngineAssets
{
    public sealed class MvxAtlasProvider : IMvxAtlasProvider, IDisposable
    {
        private readonly IYooAssetLoader _yooAssetLoader;
        private readonly IMvxLanguageService _languageService;
        private readonly ILogger? _log = MvxLogHost.GetLog(nameof(MvxAtlasProvider));

        private sealed class Entry
        {
            public SpriteAtlas Atlas = null!;
            public int Refs;
        }

        private readonly object _gate = new();
        private readonly Dictionary<string, Entry> _atlases = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Task<SpriteAtlas>> _tasks = new(StringComparer.Ordinal);
        private bool _disposed;

        private readonly HashSet<string> _languageAtlasNames = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string[]> _candidateCache = new(StringComparer.Ordinal);
        private string _languageName = string.Empty;
        
        public MvxAtlasProvider(IYooAssetLoader loader, IMvxLanguageService language)
        {
            _yooAssetLoader  = loader   ?? throw new ArgumentNullException(nameof(loader));
            _languageService = language ?? throw new ArgumentNullException(nameof(language));
            RebuildLanguageAtlases(_languageService.Current);
        }
        
        private void RebuildLanguageAtlases(MvxLanguage language)
        {
            var lang   = language.ToString();
            var prefix = lang + "_";

            _languageName = lang;
            _languageAtlasNames.Clear();
            _candidateCache.Clear();          // 语言变了，候选地址全部失效

            foreach (var address in _yooAssetLoader.GetAddressKeys(lang, ".spriteatlas"))
            {
                if (address.StartsWith(prefix, StringComparison.Ordinal))
                {
                    _languageAtlasNames.Add(address.Substring(prefix.Length));
                    _log?.LogInformation("[多语言图集] {Name}（样例地址 {Address}）",
                        address.Substring(prefix.Length), address);
                }
                else
                {
                    _log?.LogWarning("[多语言图集] 地址不符合 {Lang}_ 约定：{Address}", lang, address);
                }
            }

            if (_languageAtlasNames.Count == 0)
                _log?.LogWarning("[多语言图集] 未解析到任何多语言图集，请检查收集器 tag 与 bundle 是否已重新构建。");
        }

        public async Task<SpriteAtlas?> AcquireAsync(string atlasAddress, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(atlasAddress))
                return null;

            Task<SpriteAtlas> task;
            lock (_gate)
            {
                if (_atlases.TryGetValue(atlasAddress, out var loaded))
                {
                    loaded.Refs++;
                    return loaded.Atlas;
                }

                if (!_tasks.TryGetValue(atlasAddress, out task!))
                {
                    task = _yooAssetLoader.LoadAsync<SpriteAtlas>(atlasAddress, ct);
                    _tasks[atlasAddress] = task;      // 并发合并：多个请求只发一次
                }
            }

            SpriteAtlas atlas;
            try
            {
                atlas = await task;
            }
            catch (OperationCanceledException)
            {
                lock (_gate) _tasks.Remove(atlasAddress);
                return null;
            }
            catch (Exception ex)
            {
                _log?.LogError(ex, "图集加载失败：{Address}", atlasAddress);
                lock (_gate) _tasks.Remove(atlasAddress);
                return null;
            }

            lock (_gate)
            {
                _tasks.Remove(atlasAddress);         // ★ 成功即清，避免完成态任务长期滞留

                if (_disposed)                       // ★ 宿主已释放：立即归还，别回填
                {
                    _ = _yooAssetLoader.UnloadAsync(atlas);
                    return null;
                }

                if (_atlases.TryGetValue(atlasAddress, out var loaded))   // 并发下可能已被别人登记
                {
                    loaded.Refs++;
                    return loaded.Atlas;
                }

                _atlases[atlasAddress] = new Entry { Atlas = atlas, Refs = 1 };
                return atlas;
            }
        }

        public void Release(string atlasAddress)
        {
            if (string.IsNullOrWhiteSpace(atlasAddress))
                return;

            Entry entry;
            lock (_gate)
            {
                if (!_atlases.TryGetValue(atlasAddress, out entry!))
                    return;

                if (--entry.Refs > 0)
                    return;

                _atlases.Remove(atlasAddress);
                _tasks.Remove(atlasAddress);
            }

            _ = _yooAssetLoader.UnloadAsync(entry.Atlas);
        }

        /// <summary>宿主释放：强制归还本实例登记的全部图集（兜底，不再依赖 UnloadAllAsync）。</summary>
        public void Dispose()
        {
            Entry[] entries;
            lock (_gate)
            {
                if (_disposed)
                    return;
                _disposed = true;

                entries = _atlases.Values.ToArray();
                _atlases.Clear();
                _tasks.Clear();
            }

            foreach (var entry in entries)
            {
                try { _ = _yooAssetLoader.UnloadAsync(entry.Atlas); }
                catch (Exception ex) { _log?.LogError(ex, "释放图集失败"); }
            }
        }

        public string[] ResolveCandidates(string atlasName)
        {
            if (string.IsNullOrEmpty(atlasName))
                return Array.Empty<string>();

            lock (_gate)
            {
                if (_candidateCache.TryGetValue(atlasName, out var cached))
                    return cached;

                var result = _languageAtlasNames.Contains(atlasName)
                    ? new[] { string.Concat(_languageName, "_", atlasName) }
                    : new[] { atlasName };

                _candidateCache[atlasName] = result;
                return result;
            }
        }
    }
}
