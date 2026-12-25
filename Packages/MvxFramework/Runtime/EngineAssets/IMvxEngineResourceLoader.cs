#nullable enable
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Base;

namespace MvxCross.EngineAssets
{
    /// <summary>
    /// 引擎无关的异步资源加载器。
    /// Unity 绑定层基于 Resources 或 YooAsset 实现;Godot 绑定层基于 GD.Load 实现。
    /// assetKey 为跨引擎统一的资源标识,由各绑定层解析成对应引擎的资源路径。
    /// </summary>
    public interface IMvxEngineResourceLoader : IMvxResourceLoader
    {
        
    }
}