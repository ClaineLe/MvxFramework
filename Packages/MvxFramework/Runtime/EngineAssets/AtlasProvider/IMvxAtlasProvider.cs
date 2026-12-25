#nullable enable
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.U2D;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 图集的加载与引用计数中心。供两条路径共用：
    ///   ① 代码取图：IMvxSpriteLoader → SpriteAtlas.GetSprite(name)
    ///   ② 延迟绑定：SpriteAtlasManager.atlasRequested
    /// 共用同一份缓存/引用计数，避免两侧互相误卸载。
    /// </summary>
    public interface IMvxAtlasProvider
    {
        /// <summary>取到图集并使引用 +1；失败返回 null（不抛）。</summary>
        Task<SpriteAtlas?> AcquireAsync(string atlasAddress, CancellationToken ct = default);

        /// <summary>与一次成功的 <see cref="AcquireAsync"/> 配对；引用归零后真正卸载。</summary>
        void Release(string atlasAddress);

        /// <summary>
        /// 把 Unity 回调给的「图集资源名」解析成实际地址候选（顺序即尝试优先级）。
        /// 约定：Common 下地址=文件名；Localizations 下地址="{lang}_文件名"，
        /// 所以先试语言前缀，再退回原名。
        /// </summary>
        string[] ResolveCandidates(string atlasName);
    }
}