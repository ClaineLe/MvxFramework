#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// 字体提供者：按 Addressable 名（YooAsset 地址）直接加载 TMP 字体资产。
    /// 不做多语言字体切换，所有语言共用同一份字体。
    /// </summary>
    public interface IMvxFontProvider
    {
        /// <summary>业务默认字体（MvxFontOptions.FontKey 对应地址）。null = 未加载/加载失败。</summary>
        TMP_FontAsset? Default { get; }

        /// <summary>预热默认字体，只关心完成与否，不暴露底层资产类型。</summary>
        Task WarmupAsync(CancellationToken ct = default);

        /// <summary>
        /// 同步取已加载结果；address 为空 = 默认字体。
        /// null 表示“尚未加载完成”，不是错误。
        /// </summary>
        TMP_FontAsset? GetCached(string? fontAddress = null);

        /// <summary>
        /// 按地址加载字体。address 为空 = 默认字体；
        /// 指定地址加载失败时回退默认字体；默认字体也失败则抛异常。
        /// </summary>
        Task<TMP_FontAsset> GetAsync(string? fontAddress = null, CancellationToken ct = default);

        /// <summary>清空缓存，重新加载默认字体和所有请求过的地址。</summary>
        Task RefreshAsync(CancellationToken ct = default);

        /// <summary>null = 默认字体已刷新；字符串 = 对应地址已刷新。</summary>
        event Action<string?>? FontChanged;
    }
}