#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using UnityEngine.U2D;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 响应 Unity 的图集延迟绑定请求（SpriteAtlasManager.atlasRequested）。
    /// 字典访问统一用 _gate 保护；await / callback 一律在锁外执行。
    /// </summary>
    public sealed class MvxSpriteAtlasRequestHandler : IDisposable
    {
        private readonly IMvxAtlasProvider _atlases;
        private readonly ILogger? _log = MvxLogHost.GetLog(nameof(MvxSpriteAtlasRequestHandler));

        private readonly object _gate = new();
        // tag(图集资源名) → 已加载的图集 / 实际命中的地址
        private readonly Dictionary<string, SpriteAtlas> _resolved        = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string>      _resolvedAddress = new(StringComparer.Ordinal);
        // tag → 正在进行的解析任务（同一个 tag 并发请求时合并）
        private readonly Dictionary<string, Task>        _inflight        = new(StringComparer.Ordinal);

        private bool _subscribed;
        private bool _disposed;

        public MvxSpriteAtlasRequestHandler(IMvxAtlasProvider atlases)
        {
            _atlases = atlases ?? throw new ArgumentNullException(nameof(atlases));
        }

        public void Subscribe()
        {
            if (_disposed || _subscribed)
                return;

            SpriteAtlasManager.atlasRequested += OnAtlasRequested;
            _subscribed = true;
            _log?.LogInformation("已注册 SpriteAtlasManager.atlasRequested。");
        }

        public void Dispose()
        {
            string[] addresses;
            lock (_gate)
            {
                if (_disposed)
                    return;
                _disposed = true;

                if (_subscribed)
                {
                    SpriteAtlasManager.atlasRequested -= OnAtlasRequested;
                    _subscribed = false;
                }

                addresses = new string[_resolvedAddress.Count];
                _resolvedAddress.Values.CopyTo(addresses, 0);

                _resolved.Clear();
                _resolvedAddress.Clear();
                _inflight.Clear();
            }

            // 归还引用在锁外做，避免与 provider 的锁交叉
            foreach (var address in addresses)
            {
                try { _atlases.Release(address); }
                catch (Exception ex) { _log?.LogError(ex, "释放图集引用失败：{Address}", address); }
            }
        }

        private void OnAtlasRequested(string atlasName, Action<SpriteAtlas> callback)
        {
            if (string.IsNullOrEmpty(atlasName))
            {
                callback(null!);
                return;
            }

            SpriteAtlas? cached = null;
            bool found;
            lock (_gate)
            {
                found = !_disposed && _resolved.TryGetValue(atlasName, out cached);
            }

            if (found)
            {
                callback(cached!);               // 锁外回调
                return;
            }

            _ = ResolveAndBindAsync(atlasName, callback);
        }

        private async Task ResolveAndBindAsync(string atlasName, Action<SpriteAtlas> callback)
        {
            bool owner = false;
            Task? task = null;

            lock (_gate)
            {
                if (!_disposed && !_inflight.TryGetValue(atlasName, out task!))
                {
                    task = DoResolveAsync(atlasName);   // 仅登记，不在此回调
                    _inflight[atlasName] = task;
                    owner = true;
                }
            }

            if (task == null)
            {
                callback(null!);                     // 已释放
                return;
            }

            try { await task; }                      // 锁外等待
            finally
            {
                if (owner)
                {
                    lock (_gate) _inflight.Remove(atlasName);
                }
            }

            SpriteAtlas? resolved = null;
            bool ok;
            lock (_gate)
            {
                ok = !_disposed && _resolved.TryGetValue(atlasName, out resolved);
            }

            callback(ok ? resolved! : null!);         // 锁外回调（成功 / 放弃）
        }

        private async Task DoResolveAsync(string atlasName)
        {
            try
            {
                foreach (var address in _atlases.ResolveCandidates(atlasName))
                {
                    var atlas = await _atlases.AcquireAsync(address);
                    if (atlas == null)
                        continue;

                    bool stored;
                    lock (_gate)
                    {
                        stored = !_disposed;
                        if (stored)
                        {
                            _resolved[atlasName]        = atlas;
                            _resolvedAddress[atlasName] = address;   // 一直持有，避免被卸载后反复请求
                        }
                    }

                    if (!stored)
                    {
                        _atlases.Release(address);   // 已释放：立即归还刚拿到的引用
                        return;
                    }

                    _log?.LogInformation("图集延迟绑定成功：{Tag} -> {Address}", atlasName, address);
                    return;
                }

                _log?.LogError("图集延迟绑定失败：{Tag}（候选地址：{Candidates}）",
                    atlasName, string.Join(", ", _atlases.ResolveCandidates(atlasName)));
                // 不再直接回调：由 ResolveAndBindAsync 统一回 null
            }
            catch (Exception ex)
            {
                _log?.LogError(ex, "图集延迟绑定异常：{Tag}", atlasName);
            }
        }
    }
}
