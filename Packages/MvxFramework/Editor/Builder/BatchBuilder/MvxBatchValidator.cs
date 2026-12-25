using System;
using MvxGame.HotAssemblies.Application;

namespace MvxGame.Editor.Builder
{
    /// <summary>
    /// bat / CI 参数的语义校验。只做校验和归一化，不改任何工程设置。
    /// </summary>
    public static class MvxBatchValidator
    {
        public static readonly string[] Environments = { "alpha", "develop", "release", "master" };

        /// <summary>渠道名会作为 CDN 目录名，禁止路径分隔符与通配符。</summary>
        private static readonly char[] InvalidChannelChars =
            { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };

        public static void EnsureProfile(string profile)
        {
            if (string.IsNullOrWhiteSpace(profile))
                throw new ArgumentException(
                    "缺少 -profile。取值见 ProjectSettings/MvxBuildProfiles.json。");
        }

        /// <summary>校验并返回小写归一化后的环境名。</summary>
        public static string EnsureEnvironment(string environment)
        {
            if (string.IsNullOrWhiteSpace(environment))
                throw new ArgumentException(
                    "缺少 -env。允许值：" + string.Join(" / ", Environments));

            var normalized = environment.Trim().ToLowerInvariant();
            if (Array.IndexOf(Environments, normalized) < 0)
                throw new ArgumentException(
                    $"-env 非法：'{environment}'。允许值：{string.Join(" / ", Environments)}");

            return normalized;
        }

        /// <summary>校验并返回 trim 后的渠道名。</summary>
        public static string EnsureChannel(string channel)
        {
            if (string.IsNullOrWhiteSpace(channel))
                throw new ArgumentException("缺少 -channel。");

            var trimmed = channel.Trim();
            if (trimmed.IndexOfAny(InvalidChannelChars) >= 0)
                throw new ArgumentException(
                    $"-channel 含非法字符：'{channel}'。渠道名会被用作目录名。");

            return trimmed;
        }

        /// <summary>
        /// 正式包必须显式给版本号。注意这里看的是命令行原始值，
        /// 必须在 ResolveVersion 之前调用，否则回落逻辑会掩盖"没传"。
        /// </summary>
        public static void EnsureExplicitVersionForRelease(string version, bool development)
        {
            if (!development && string.IsNullOrWhiteSpace(version))
                throw new ArgumentException(
                    "正式包必须显式指定 -version，禁止自动递增。开发包请加 -development。");
        }

        /// <summary>首包构建默认执行资源构建，只有显式 -skip-res 才跳过。</summary>
        public static bool ShouldBuildResources(MvxBatchCommandArgs args) => !args.SkipRes;

        /// <summary>登录方式在发包期固定，配置不全必须在打包时失败，不能留到运行期兜底。</summary>
        /// <summary>登录方式在发包期固定，配置不全必须在打包时失败，不能留到运行期兜底。</summary>
        public static void EnsureLoginProfile(MvxBuildProfile p)
        {
            var mode = (p.loginMode ?? "").Trim();

            if (!string.Equals(mode, "Guest", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(mode, "Quick", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"profile '{p.name}' 的 loginMode 必须是 Guest 或 Quick，当前：'{p.loginMode}'");
            }

            if (string.IsNullOrWhiteSpace(p.loginHostService))
                throw new InvalidOperationException($"profile '{p.name}' 缺少 loginHostService。");

            if (string.IsNullOrWhiteSpace(p.loginPathTemplate))
                throw new InvalidOperationException($"profile '{p.name}' 缺少 loginPathTemplate。");

            if (string.IsNullOrWhiteSpace(p.gameHostService))
                throw new InvalidOperationException($"profile '{p.name}' 缺少 gameHostService。");

            if (string.Equals(mode, "Quick", StringComparison.OrdinalIgnoreCase) &&
                Array.IndexOf(p.defineSymbols ?? Array.Empty<string>(), "MVX_SDK_QUICK") < 0)
            {
                throw new InvalidOperationException(
                    $"profile '{p.name}' 选择 Quick 登录，但 defineSymbols 未包含 MVX_SDK_QUICK。");
            }
        }

        public static void EnsureLocalizationProfile(MvxBuildProfile p)
        {
            var available = p.availableLanguages ?? Array.Empty<string>();
            if (available.Length == 0)
                throw new InvalidOperationException(
                    $"profile '{p.name}' 缺少 availableLanguages。");

            var parsed = new System.Collections.Generic.List<MvxLanguage>();
            foreach (var raw in available)
            {
                if (!MvxLanguageHelper.TryParse(raw, out var lang))
                    throw new InvalidOperationException(
                        $"profile '{p.name}' 的 availableLanguages 含非法语言：'{raw}'");

                if (!parsed.Contains(lang))
                    parsed.Add(lang);
            }

            if (!MvxLanguageHelper.TryParse(p.initialLanguage, out var initial) ||
                !parsed.Contains(initial))
            {
                throw new InvalidOperationException(
                    $"profile '{p.name}' 的 initialLanguage 非法或不在 availableLanguages 内：'{p.initialLanguage}'");
            }

            if (!MvxLanguageHelper.TryParse(p.fallbackLanguage, out var fallback) ||
                !parsed.Contains(fallback))
            {
                throw new InvalidOperationException(
                    $"profile '{p.name}' 的 fallbackLanguage 非法或不在 availableLanguages 内：'{p.fallbackLanguage}'");
            }
        }

    }
}
