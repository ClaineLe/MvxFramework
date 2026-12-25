#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HybridCLR;
using MvvmCross.Localization;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 补充 HybridCLR 的 AOT 元数据（LoadMetadataForAOTAssembly）。
    /// <para>
    /// 必须在热更程序集加载之后、任何热更代码执行之前运行。
    /// 元数据清单与 dll 由构建工具 <c>Mvx/HotUpdate/生成 CLR 程序集</c> 产出，
    /// 位于 Assets/RootPackages/Common/Base/Assemblies。
    /// </para>
    /// </summary>
    public sealed class AOTMetadataBootstrapStep : IMvxBootstrapStep
    {
        public string Name => "boot.step.aot_metadata";

        /// <summary>
        /// 补充元数据是进程级、不可卸载的。MvxBootstrapHost 热重启会重复执行引导步骤，
        /// 这里做一次性去重，避免重复加载。
        /// </summary>
        private static readonly HashSet<string> Supplemented = new(StringComparer.Ordinal);

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
#if UNITY_EDITOR
            Debug.Log("[Mvx] 当前运行时不需要补充 AOT 元数据（编辑器），跳过。");
            return;
#endif

            var package = blackboard.Get<ResourcePackage>();
            var localization = blackboard.Get<IMvxTextProvider>();
            blackboard.TryGet<IMvxBootstrapView>(out var view);
            var manifestAddress = MvxRuntimeConstants.AOTMetadataManifestAddress;
            
            var manifest = await LoadManifestAsync(package, manifestAddress, ct);
            if (manifest?.assemblies == null || manifest.assemblies.Length == 0)
            {
                // 兼容旧包：还没有产出元数据清单时不让启动直接失败，只告警。
                Debug.LogWarning(
                    $"[Mvx] 未找到 AOT 元数据清单 '{manifestAddress}'，跳过补充元数据。" +
                    "请重新执行 Mvx/HotUpdate/生成 CLR 程序集。");
                return;
            }

            for (var i = 0; i < manifest.assemblies.Length; i++)
            {
                ct.ThrowIfCancellationRequested();

                var assemblyName = manifest.assemblies[i];
                if (string.IsNullOrWhiteSpace(assemblyName))
                    continue;
                var progressText = $"[{i}/{manifest.assemblies.Length}]{assemblyName}";

                if (!Supplemented.Add(assemblyName))
                {
                    Debug.Log($"[Mvx] AOT 元数据已补充过，跳过：{assemblyName}");
                    view?.SetProgress((i + 1f) / manifest.assemblies.Length, progressText);
                    continue;
                }

                view?.SetContent(localization.Translate("boot.content.loading_metadata", assemblyName));
                view?.SetProgress(i / (float)manifest.assemblies.Length, progressText);

                var bytes = await LoadTextAssetBytesAsync(package, assemblyName, ct);
                var result = RuntimeApi.LoadMetadataForAOTAssembly(bytes, HomologousImageMode.SuperSet);

                // HOMOLOGOUS_ASSEMBLY_HAS_LOADED：重复清单或热重启，视为成功
                if (result != LoadImageErrorCode.OK &&
                    result != LoadImageErrorCode.HOMOLOGOUS_ASSEMBLY_HAS_LOADED)
                {
                    throw new InvalidOperationException($"补充 AOT 元数据失败：{assemblyName} → {result}");
                }

                view?.SetProgress((i + 1f) / manifest.assemblies.Length, progressText);
            }

            view?.SetContent(string.Empty);
            view?.SetProgress(1f, string.Empty);
            Debug.Log($"[Mvx] AOT 元数据补充完成，共 {manifest.assemblies.Length} 个。");
        }

        // ───────────── 加载 ─────────────

        private static async Task<MvxHybridClrAOTMetadataManifest?> LoadManifestAsync(
            ResourcePackage package, string address, CancellationToken ct)
        {
            using var handle = package.LoadAssetAsync<TextAsset>(address);
            await handle;
            ct.ThrowIfCancellationRequested();

            if (handle.Status != EOperationStatus.Succeeded)
                return null;

            var textAsset = handle.GetAssetObject<TextAsset>();
            if (textAsset == null || string.IsNullOrWhiteSpace(textAsset.text))
                return null;

            return JsonUtility.FromJson<MvxHybridClrAOTMetadataManifest>(textAsset.text);
        }

        private static async Task<byte[]> LoadTextAssetBytesAsync(
            ResourcePackage package, string address, CancellationToken ct)
        {
            using var handle = package.LoadAssetAsync<TextAsset>(address);
            await handle;
            ct.ThrowIfCancellationRequested();

            if (handle.Status != EOperationStatus.Succeeded)
                throw new InvalidOperationException($"加载 AOT 元数据失败：{address} — {handle.Error}");

            var textAsset = handle.GetAssetObject<TextAsset>();
            if (textAsset == null)
                throw new InvalidOperationException($"AOT 元数据资源类型不是 TextAsset：{address}");

            var bytes = textAsset.bytes;
            if (bytes == null || bytes.Length == 0)
                throw new InvalidOperationException($"AOT 元数据内容为空：{address}");

            return bytes;
        }
    }

    /// <summary>与 aot-metadata.json 对应的清单结构。</summary>
    [Serializable]
    public sealed class MvxHybridClrAOTMetadataManifest
    {
        public string[] assemblies = Array.Empty<string>();
    }
}
