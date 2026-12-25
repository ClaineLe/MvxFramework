using System;
using System.IO;
using MvvmCross.Exceptions;
using UnityEngine;

namespace MvvmCross.Plugin.ResourceLoader.Platforms.UnityEngine
{
    /// <summary>
    /// Unity 平台同步资源加载器：从 Resources/ 读取 TextAsset。
    /// 对应上游 Android/iOS/WPF 平台实现；仅能读 Resources 下可同步加载的资源
    /// （.json/.csv/.txt/.bytes 等 TextAsset），YooAsset 热更资源请走 IYooAssetLoader。
    /// </summary>
    public class MvxUnityResourceLoader : MvxResourceLoader
    {
        public override void GetResourceStream(string resourcePath, Action<Stream> streamAction)
        {
            if (streamAction == null)
                throw new ArgumentNullException(nameof(streamAction));

            if (string.IsNullOrWhiteSpace(resourcePath))
                throw new ArgumentException("resourcePath 不能为空。", nameof(resourcePath));

            var asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null)
                throw new MvxException("Cannot load resource {0} from Resources.", resourcePath);

            // TextAsset.bytes 是原始字节，包成只读流交给回调；回调返回后自动释放
            using var stream = new MemoryStream(asset.bytes, writable: false);
            streamAction(stream);
        }
    }
}