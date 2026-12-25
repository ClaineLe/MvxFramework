#nullable enable
using System;

namespace MvxCross.EngineAssets
{
    /// <summary>
    /// 声明一个逻辑 View 所需的资源 Key(引擎无关)。
    /// Unity 绑定把 Key 解析为 Prefab/Addressable,YooAsset 实现加载;
    /// Godot 绑定把同一 Key 解析为 PackedScene/GD.Load。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class MvxEngineResourceAttribute : Attribute
    {
        public string AssetKey { get; }

        public MvxEngineResourceAttribute(string assetKey) => AssetKey = assetKey;
    }
}