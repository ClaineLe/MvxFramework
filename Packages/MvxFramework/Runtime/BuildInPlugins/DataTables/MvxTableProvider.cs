#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MvvmCross.Logging;
using MvvmCross.Plugin.Localization;
using MvxFramework.Runtime;
using MvxFramework.Runtime.EngineAssets.YooAssets;
using MvxFramework.Runtime.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BuildInPlugins.DataTables
{
    public delegate T MvxTablesFactory<out T>(Func<string, JArray> loader) where T : class;
    
    public class MvxTableProvider<T> : IMvxTableProvider where T : class
    {
        /// <summary>根据表 loader 构造具体 Tables 实例（由业务提供）。</summary>
        
        private readonly IYooAssetLoader _resourceLoader;
        private readonly IMvxLanguageService _languageService;
        private readonly IMvxUnityTextProvider _textProvider;
        private readonly IMvxUnitySettings _settings;
        private readonly MvxTablesFactory<T> _tablesFactory;
        /// <summary>
        /// 本地化清单地址：Assets/RootPackages/Localizations/l10n_manifest.json
        /// （收集器 AddressByFileName → 地址 = 文件名去扩展名）。
        /// 若清单改用「分组名_文件名」规则收集，这里要改成 "{GroupName}_l10n_manifest"。
        /// </summary>
        private const string L10NManifestAddress = "l10n_manifest";

        /// <summary>单表/单文件加载超过该毫秒数才告警，避免刷屏。</summary>
        private const long SlowLoadThresholdMs = 30;


        private readonly ILogger? _log;

        /// <summary>当前语言文案：key -> text。</summary>
        private readonly Dictionary<string, string> _localization = new(StringComparer.Ordinal);

        /// <summary>manifest 声明的语言文件名（语言无关，读一次即可；热重启会重建本实例，自然重读）。</summary>
        private string[]? l10NFileNames;

        private bool _reloading;    // 防并发重入
        
        public MvxTableProvider(IYooAssetLoader resourceLoader, 
            IMvxLanguageService languageService, 
            IMvxUnityTextProvider textProvider, 
            IMvxUnitySettings settings,
            MvxTablesFactory<T> tablesFactory)
        {
            _log = MvxLogHost.GetLog(this.GetType().Name);
            _resourceLoader  = resourceLoader;
            _languageService = languageService;
            _textProvider = textProvider;
            _settings = settings;
            _tablesFactory = tablesFactory ?? throw new ArgumentNullException(nameof(tablesFactory));
        }
        
        public async Task LoadTables()
        {
            await LoadLocalizationAsync(_languageService.Current);
            await LoadBaseTablesAsync();
        }

 


        public Action<float, string>? ReportProgress { get; set; }

        /// <summary>反射 Tb* → 逐表读 JSON → 一次性构建 Tables。</summary>
        private async Task LoadBaseTablesAsync()
        {
            var cache = new Dictionary<string, string>(StringComparer.Ordinal);
            long slowestMs = 0;
            string? slowestKey = null;
            var sw = Stopwatch.StartNew();

            var tableAssemblyName = _settings.TableAssemblyName;
            if(string.IsNullOrWhiteSpace(tableAssemblyName))
                throw new InvalidOperationException("[配置] 表程序集名称为空");
            
            var types = Assembly.Load(tableAssemblyName).GetTypes();

            // 先匹配出所有 Tb* 表类型，并预先算出资源地址
            var addressKeys = types
                .Where(type => type != null
                               && type.Name.StartsWith("Tb", StringComparison.Ordinal)
                               && !string.IsNullOrWhiteSpace(type.FullName))
                .Select(type => type.FullName!
                    .Replace("cfg.", string.Empty)
                    .Replace(".", "_")
                    .ToLowerInvariant())
                .ToList();

            var count = addressKeys.Count;

            for (int i = 0; i < count; i++)
            {
                var addressKey = addressKeys[i];
                var itemSw = Stopwatch.StartNew();
                try
                {
                    cache[addressKey] = await LoadTextAndReleaseAsync(addressKey);
                    var progress = i / (float)count;
                    //ReportProgress?.Invoke(progress, $"加载本地化文件：{addressKey}");
                    ReportProgress?.Invoke(progress, $"数值配置：[{i}/{count}]");
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"[配置] 表加载失败：{addressKey}", ex);
                }

                var itemMs = itemSw.ElapsedMilliseconds;

                if (itemMs > slowestMs)
                {
                    slowestMs = itemMs;
                    slowestKey = addressKey;
                }

                if (itemMs >= SlowLoadThresholdMs)
                    _log?.LogWarning("[配置] 单表加载偏慢：{Key} {Ms}ms", addressKey, itemMs);
            }


            Config = _tablesFactory(tableName => LoadTableJson(cache, tableName));
            cache.Clear();
            _log?.LogInformation(
                "[配置] 基础表构建完成：{Count} 张，耗时 {Ms}ms，最慢单表 {Key} {SlowMs}ms",
                count, sw.ElapsedMilliseconds, slowestKey ?? "-", slowestMs);
        }
        
        private static JArray LoadTableJson(IReadOnlyDictionary<string, string> cache, string tableName)
        {
            if (!cache.TryGetValue(tableName, out var json))
                throw new InvalidOperationException($"[配置] 缺少表数据：{tableName}");
            return JArray.Parse(json);
        }

        /// <summary>
        /// 先读 l10n_manifest.json 拿到文件名列表，再按「当前语言 + 文件名」逐个加载文案。
        /// 地址约定："{lang}_{文件名去扩展名}"（收集器 AddressByGroupAndFileName）。
        /// </summary>
        private async Task LoadLocalizationAsync(MvxLanguage language)
        {
            _localization.Clear();

            string[] fileNames;
            try
            {
                fileNames = await LoadL10NManifestAsync();
            }
            catch (Exception ex)
            {
                // 清单读不到不阻断整表加载：本地化留空，Translate 走基础表兜底
                _log?.LogError(ex, "[配置] 本地化清单加载失败：{Address}", L10NManifestAddress);
                return;
            }

            if (fileNames.Length == 0)
            {
                _log?.LogWarning("[配置] 本地化清单为空：{Address}", L10NManifestAddress);
                return;
            }

            var lang  = language.ToString();
            var files = 0;

            for (int i = 0; i < fileNames.Length; i++)
            {
                var fileName = fileNames[i];
                if (string.IsNullOrWhiteSpace(fileName))
                    continue;

                // "l10n-tbcharacter.json" → "en_US_l10n-tbcharacter"
                var stem    = Path.GetFileNameWithoutExtension(fileName.Trim());
                var address = $"{lang}_{stem}";

                string text;
                try
                {
                    text = await LoadTextAndReleaseAsync(address);
                    var progress  = i / (float)fileNames.Length;
                    //ReportProgress?.Invoke(progress, $"加载本地化文件：{address}");
                    ReportProgress?.Invoke(progress, $"本地化：[{i}/{fileNames.Length}]");
                }
                catch (Exception ex)
                {
                    // 单个语言包缺失/坏掉不拖垮整轮。
                    // 注意：Addressable 模式下地址大小写敏感，manifest 的文件名必须与磁盘一致。
                    _log?.LogError(ex, "[配置] 本地化文件加载失败：{Address}", address);
                    continue;
                }

                try
                {
                    var map = JsonConvert.DeserializeObject<Dictionary<string, string>>(text);
                    if (map is { Count: > 0 })
                    {
                        foreach (var pair in map)
                        {
                            // 空串视为"未翻译"，保留基础表兜底（与 Translate 语义一致）
                            if (string.IsNullOrEmpty(pair.Value))
                                continue;

                            _localization[pair.Key] = pair.Value;
                        }
                        
                        files++;
                        _textProvider.AddTexts(_languageService.Current, map);
                    }
                }
                catch (Exception ex)
                {
                    _log?.LogError(ex, "[配置] 本地化文件不是 key-value 对象，已跳过：{Address}", address);
                }
            }

            _log?.LogInformation(
                "[配置] {Lang} 本地化加载完成：{Count} 条 / {Files} 个文件（清单 {ManifestCount} 项）",
                lang, _localization.Count, files, fileNames.Length);
        }

        /// <summary>读取 l10n_manifest.json（字符串数组），惰性缓存。</summary>
        private async Task<string[]> LoadL10NManifestAsync()
        {
            if (l10NFileNames != null)
                return l10NFileNames;

            var text = await LoadTextAndReleaseAsync(L10NManifestAddress);

            // 兼容 BOM：TextAsset 一般没问题，这里保守处理一次
            l10NFileNames = JsonConvert.DeserializeObject<string[]>(text) ?? Array.Empty<string>();
            return l10NFileNames;
        }

        /// <summary>加载文本资源并立刻归还句柄（text 是字符串副本，释放后仍可用）。</summary>
        private async Task<string> LoadTextAndReleaseAsync(string address)
        {
            var asset = await _resourceLoader.LoadAsync<UnityEngine.TextAsset>(address);
            try
            {
                if (asset == null || string.IsNullOrEmpty(asset.text))
                    throw new InvalidOperationException($"[配置] 资源为空：{address}");

                return asset.text;
            }
            finally
            {
                if (asset != null)
                    await _resourceLoader.UnloadAsync(asset);
            }
        }

        public T Config { get; private set; }
        
        
    }
}