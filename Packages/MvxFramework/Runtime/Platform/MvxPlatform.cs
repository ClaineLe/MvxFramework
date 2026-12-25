#nullable enable
using System;

namespace MvxFramework.Runtime.Platform
{
    public enum MvxPlatformKind
    {
        Unknown = 0,   // 放在 0，让"没匹配上"变成显式的错误，而不是默认 Android
        Android,
        Ios,
        WebGL,
        Weixin,
        Douyin,
        Windows,
        MacOS,
    }

    public static partial class MvxPlatform
    {
        public static readonly MvxPlatformKind Kind =
#if WEIXIN
            MvxPlatformKind.Weixin
#elif DOUYIN
            MvxPlatformKind.Douyin
#elif UNITY_WEBGL
            MvxPlatformKind.WebGL
#elif UNITY_ANDROID
            MvxPlatformKind.Android
#elif UNITY_IOS
            MvxPlatformKind.Ios
#elif UNITY_STANDALONE_OSX
            MvxPlatformKind.MacOS
#elif UNITY_STANDALONE_WIN
            MvxPlatformKind.Windows
#else
            MvxPlatformKind.Unknown
#endif
            ;

        /// <summary>当前运行平台的 CDN 目录名。</summary>
        public static string GetPlatformFolderName() => ToFolder(Kind);

        /// <summary>
        /// 平台 → CDN 目录名。**必须是纯函数，禁止读取 Kind**：
        /// 编辑器批量打包时（例如在 macOS 上打 Android 包）本方法要能按传入值求解。
        /// </summary>
        public static string ToFolder(MvxPlatformKind kind) => kind switch
        {
            MvxPlatformKind.Android => "android",
            MvxPlatformKind.Ios     => "ios",
            MvxPlatformKind.WebGL   => "webgl",
            MvxPlatformKind.Weixin  => "webgl",   // 共用目录时与 WebGL 同值；要分渠道再改
            MvxPlatformKind.Douyin  => "webgl",   // 同上
            MvxPlatformKind.Windows => "windows",
            MvxPlatformKind.MacOS   => "macos",
            _ => throw new NotSupportedException($"未支持的运行平台：{kind}，无法确定 CDN 目录名。"),
        };

        private static IMvxPlatformAdapter? _current;
        public static IMvxPlatformAdapter Current => _current ??= CreateDefault();

#if WEIXIN
        private static IMvxPlatformAdapter CreateDefault() => new MvxWeixinPlatformAdapter();
#elif DOUYIN
        private static IMvxPlatformAdapter CreateDefault() => new MvxDouyinPlatformAdapter();
#else
        private static IMvxPlatformAdapter CreateDefault() => new MvxUniversalPlatformAdapter();
#endif
    }
}
