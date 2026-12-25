#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Localization;
using MvxFramework.Runtime.Hosting.Bootstrap;
using MvxFramework.Runtime.Localization;
using UnityEngine;
using YooAsset;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 加载热更程序集（CLR 程序集）。
    /// <para>
    /// 流程：从 RootPackage 中按“寻址地址 = 程序集名”读取对应的 .bytes 资源（TextAsset），
    /// 再通过 <see cref="Assembly.Load(byte[])"/> 装入运行时。
    /// </para>
    /// <para>
    /// 资源由编辑器工具 <c>Mvx/HotUpdate/生成 CLR 程序集</c> 产出，路径为
    /// <c>Assets/RootPackages/Common/Base/Assemblies</c>，YooAsset 按 AddressByFileName 寻址，
    /// 因此地址就是程序集名（如 MvxGame.Application）。
    /// </para>
    /// </summary>
    public sealed class AssemblyBootstrapStep : IMvxBootstrapStep
    {
        public string Name => "boot.step.assembly";

        private readonly string[] _assemblyNames;

        public AssemblyBootstrapStep(string[]? assemblyNames)
        {
            if (assemblyNames == null || assemblyNames.Length == 0)
                throw new ArgumentException("热更程序集列表不能为空，请由业务层传入。", nameof(assemblyNames));

            var names = new List<string>(assemblyNames.Length);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var raw in assemblyNames)
            {
                if (string.IsNullOrWhiteSpace(raw))
                    continue;

                var name = raw.Trim();
                if (seen.Add(name))
                    names.Add(name);
            }

            if (names.Count == 0)
                throw new ArgumentException("热更程序集列表不能全为空白。", nameof(assemblyNames));

            _assemblyNames = names.ToArray();
        }

        public async Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct)
        {
            var package = blackboard.Get<ResourcePackage>();
            var localization = blackboard.Get<IMvxTextProvider>();
            blackboard.TryGet<IMvxBootstrapView>(out var view);
            var playModel = blackboard.Get<EPlayMode>();
            if (playModel == EPlayMode.None)
                throw new ArgumentException("必须指定运行模式。", nameof(playModel));
            
            if(playModel == EPlayMode.EditorSimulateMode)
                return;

            for (int i = 0; i < _assemblyNames.Length; i++)
            {
                ct.ThrowIfCancellationRequested();

                var assemblyName = _assemblyNames[i];

                var progressText = $"[{i}/{_assemblyNames.Length}]{assemblyName}";

                // 编辑器下这些程序集已由 asmdef 编译并加载；
                // 设备上 HybridCLR 只有无类型的占位程序集，必须继续加载。
                if (HasRealAssembly(assemblyName))
                {
                    Debug.Log($"[Mvx] 程序集已加载，跳过：{assemblyName}");
                    view?.SetProgress((i + 1f) / _assemblyNames.Length, progressText);
                    continue;
                }

                view?.SetContent(localization.Translate("boot.content.loading_assembly", assemblyName));
                view?.SetProgress(i / (float)_assemblyNames.Length, progressText);

                var bytes = await LoadAssemblyBytesAsync(package, assemblyName, ct);

                try
                {
                    var assembly = Assembly.Load(bytes);
                    Debug.Log($"[Mvx] 热更程序集已加载：{assembly.GetName().Name}（{bytes.Length} bytes）");
                }
                catch (Exception ex) when (HasRealAssembly(assemblyName))
                {
                    // 已存在真实程序集（例如热重启时重复执行），视为成功。
                    Debug.LogWarning($"[Mvx] 热更程序集已存在，跳过：{assemblyName}（{ex.Message}）");
                }

                view?.SetProgress((i + 1f) / _assemblyNames.Length, progressText);
            }
        }

        // ───────────────── 加载 ─────────────────

        private static async Task<byte[]> LoadAssemblyBytesAsync(
            YooAsset.ResourcePackage package, string assemblyName, CancellationToken ct)
        {
            // 寻址地址 = 程序集名（AddressByFileName 会去掉 .bytes 后缀）
            using var handle = package.LoadAssetAsync<TextAsset>(assemblyName);
            await handle;

            ct.ThrowIfCancellationRequested();

            if (handle.Status != YooAsset.EOperationStatus.Succeeded)
                throw new InvalidOperationException($"加载热更程序集失败：{assemblyName} — {handle.Error}");

            var textAsset = handle.GetAssetObject<TextAsset>();
            if (textAsset == null)
                throw new InvalidOperationException($"热更程序集资源类型不是 TextAsset：{assemblyName}");

            var bytes = textAsset.bytes;
            if (bytes == null || bytes.Length == 0)
                throw new InvalidOperationException($"热更程序集内容为空：{assemblyName}");

            return bytes;
        }

        // ───────────────── 判定 ─────────────────

        /// <summary>
        /// 判断同名程序集是否“真实已加载”（以 Assembly.GetTypes 是否含类型为依据，用于热重启去重）。
        /// </summary>
        private static bool HasRealAssembly(string assemblyName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!string.Equals(assembly.GetName().Name, assemblyName, StringComparison.Ordinal))
                    continue;

                try
                {
                    if (assembly.GetTypes().Length > 0)
                        return true;
                }
                catch (ReflectionTypeLoadException)
                {
                    return true;
                }
                catch
                {
                    // 占位程序集反射可能失败，视为未加载。
                }
            }

            return false;
        }
    }
}
