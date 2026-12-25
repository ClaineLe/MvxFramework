#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MvxCross.Contracts;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;

namespace MvxFramework.Runtime.EngineAssets.YooAssets
{
    /// <summary>
    /// 基于 YooAsset 的场景服务。
    /// <para>切换方式由 <c>additive</c> 参数决定，底层统一用 Additive 加载：</para>
    /// <list type="bullet">
    /// <item><c>additive = false</c>：替换式，加载完成后卸载除新场景外的所有场景（含 Bootstrap 这类外部场景）</item>
    /// <item><c>additive = true</c>：叠加式，保留所有现有场景</item>
    /// </list>
    /// <para>之所以不直接用 <c>LoadSceneMode.Single</c>：
    /// Unity 不允许卸载「最后一个已加载场景」，且 YooAsset 在发起加载的当帧用
    /// <c>SceneManager.GetSceneAt(sceneCount - 1)</c> 取结果场景，Single 下可能取到旧场景。</para>
    /// </summary>
    public sealed class YooAssetSceneService : IMvxSceneService
    {
        private readonly ResourcePackage _package;
        private readonly Dictionary<string, SceneHandle> _handles = new(StringComparer.Ordinal);

        public YooAssetSceneService(ResourcePackage package)
            => _package = package ?? throw new ArgumentNullException(nameof(package));

        public string? CurrentScene { get; private set; }

        public async Task LoadAsync(string sceneKey,
            bool additive = false,
            IProgress<float>? progress = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(sceneKey))
                throw new ArgumentException("sceneKey 不能为空。", nameof(sceneKey));

            // 幂等：
            //   叠加模式 → 已加载就什么都不做；
            //   替换模式 → 场景虽已加载，仍要清理遗留场景（比如 Bootstrap 还在）。
            if (CurrentScene == sceneKey)
            {
                if (additive)
                    return;

                await UnloadAllExceptAsync(sceneKey, ct);
                return;
            }

            var handle = _package.LoadSceneAsync(
                sceneKey,
                LoadSceneMode.Additive,
                LocalPhysicsMode.None,
                allowSceneActivation: true);

            while (!handle.IsDone)
            {
                if (ct.IsCancellationRequested)
                {
                    try { handle.Release(); } catch { }
                    ct.ThrowIfCancellationRequested();
                }

                progress?.Report(handle.Progress);
                await Task.Yield();
            }

            if (handle.Status != EOperationStatus.Succeeded)
            {
                try { handle.Release(); } catch { }
                throw new InvalidOperationException($"加载场景失败 '{sceneKey}'：{handle.Error}");
            }

            _handles[sceneKey] = handle;
            CurrentScene = sceneKey;

            var scene = handle.SceneObject;
            if (scene.IsValid() && scene.isLoaded)
                SceneManager.SetActiveScene(scene);

            // ★ 唯一开关：替换模式才清理其它场景
            if (!additive)
                await UnloadAllExceptAsync(sceneKey, ct);
        }

        public async Task UnloadAsync(string sceneKey, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(sceneKey) || !_handles.ContainsKey(sceneKey))
                return;

            // 唯一场景不可卸载（误用路径：替换请走 LoadAsync(additive: false)）
            if (SceneManager.sceneCount <= 1)
            {
                Debug.LogWarning($"[MvxSceneService] 跳过卸载唯一场景 '{sceneKey}'。");
                return;
            }

            _handles.Remove(sceneKey, out var handle);
            if (handle == null)
                return;

            var op = handle.UnloadSceneAsync();
            while (!op.IsDone)
            {
                if (ct.IsCancellationRequested)
                    break;

                await Task.Yield();
            }

            if (CurrentScene == sceneKey)
                CurrentScene = null;
        }

        /// <summary>
        /// 卸载除 <paramref name="keepSceneKey"/> 之外的所有已加载场景。
        /// ① 先卸 YooAsset 管理的业务场景（会释放句柄）；
        /// ② 再卸不由本服务管理的场景（Bootstrap 这类由 Build Settings 打开的场景）。
        /// </summary>
        private async Task UnloadAllExceptAsync(string keepSceneKey, CancellationToken ct)
        {
            // ① 业务场景
            var others = new List<string>(_handles.Count);
            foreach (var key in _handles.Keys)
            {
                if (!string.Equals(key, keepSceneKey, StringComparison.Ordinal))
                    others.Add(key);
            }

            foreach (var key in others)
                await UnloadAsync(key, ct);

            // ② 外部场景：用 Scene 对象比对，避免依赖场景名与 YooAsset 地址是否一致
            var managed = new HashSet<Scene>();
            foreach (var h in _handles.Values)
            {
                var s = h.SceneObject;
                if (s.IsValid() && s.isLoaded)
                    managed.Add(s);
            }

            for (var i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                var s = SceneManager.GetSceneAt(i);
                if (!s.IsValid() || !s.isLoaded || managed.Contains(s))
                    continue;

                var op = SceneManager.UnloadSceneAsync(s);
                if (op == null)
                    continue;

                while (!op.isDone)
                {
                    if (ct.IsCancellationRequested)
                        break;

                    await Task.Yield();
                }
            }
        }
    }
}
