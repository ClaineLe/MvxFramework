#nullable enable
using System.Threading;
using System.Threading.Tasks;
using MvxCross.EngineAssets;

namespace MvxFramework.Runtime.EngineAssets
{
    public interface IMvxUnityResourceLoader : IMvxEngineResourceLoader
    {
        /// <summary>
        /// 按 Key 异步加载资源。加载失败抛异常(不返回 null)。
        /// </summary>
        Task<T> LoadAsync<T>(string assetKey, CancellationToken ct = default) where T : UnityEngine.Object;

        /// <summary>
        /// 卸载单个资源(释放引用,移除内部跟踪)。
        /// 对无法精确逐项回收的平台(如 Unity Resources),真正的内存回收由 <see cref="UnloadAllAsync"/> 统一完成。
        /// </summary>
        Task UnloadAsync(UnityEngine.Object asset);

        /// <summary>
        /// 卸载当前加载的全部资源。
        /// 用于宿主整体销毁、切换场景、热重启等批量清理场景。
        /// </summary>
        Task UnloadAllAsync();
    }
}