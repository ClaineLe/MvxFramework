#nullable enable
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 图标名 → Sprite。内部负责：按语言拼地址、加载并缓存图集、引用计数、释放。
    /// </summary>
    public interface IMvxSpriteLoader
    {
        /// <summary>加载图标；找不到返回 null（格式错误（缺 #）抛 InvalidOperationException；图集/ sprite 找不到仍返回 null）。</summary>
        Task<Sprite?> LoadAsync(string spriteName, CancellationToken ct = default);

        /// <summary>与一次成功的 <see cref="LoadAsync"/> 配对；引用归零后真正卸载图集。</summary>
        void Release(string spriteName);
    }
}