// Packages/mvx-cross-engine/EngineAssets/MvxViewAssetAttributeExtensions.cs
#nullable enable
using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace MvxCross.EngineAssets
{
    public static class MvxViewAssetAttributeExtensions
    {
        private static readonly ConcurrentDictionary<Type, string?> Cache = new();

        /// <summary>读取 View 声明的资源 Key;未标注返回 null。</summary>
        public static string? GetViewAssetKey(this Type viewType)
            => Cache.GetOrAdd(viewType,
                t => t.GetCustomAttribute<MvxEngineResourceAttribute>()?.AssetKey);
    }
}