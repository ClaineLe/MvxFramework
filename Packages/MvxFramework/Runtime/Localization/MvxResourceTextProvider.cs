#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using MvvmCross;
using MvvmCross.Logging;
using MvvmCross.Plugin.ResourceLoader;
using UnityEngine;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MvxFramework.Runtime.Localization
{
    /// <summary>
    /// 内置（AOT/bootstrap）文本提供者：Resources/Localization.csv。
    /// 实现上游 MvvmCross 的 IMvxTextProvider；实例级状态，不依赖 DI / MvxHost。
    /// key 约定：namespaceKey 与 typeKey 都为空时 name 即平铺 key（boot.progress.xxx）；
    /// 否则拼成 "{namespaceKey}|{typeKey}|{name}"（与 MvxResourceProvider.MakeLookupKey 一致）。
    /// </summary>
    [Preserve(AllMembers = true)] // 如项目 Preserve 来自 UnityEngine.Scripting，按需补 using
    public sealed class MvxUnityTextProvider : MvxResourceProvider, IMvxUnityTextProvider
    {
        private static readonly ILogger? Log = MvxLogHost.GetLog(nameof(MvxUnityTextProvider));
        private Dictionary<MvxLanguage, Dictionary<string, string>>? _tables;
        private MvxLanguage _current;
        private MvxLanguage _fallback;

        public MvxLanguage CurrentLanguage => _current;
        public MvxLanguage FallbackLanguage => _fallback;

        /// <summary>CSV 表头里实际存在语言列（即当前支持的语言集合）。未 Load 时为空。</summary>
        public IReadOnlyCollection<MvxLanguage> SupportedLanguages
            => _tables is null ? Array.Empty<MvxLanguage>() : (IReadOnlyCollection<MvxLanguage>)_tables.Keys;

        public bool IsSupported(MvxLanguage language)
            => _tables is not null && _tables.ContainsKey(language);

        public void Load(TextAsset? localizationCsvAsset)
        {
            if (localizationCsvAsset == null)
                localizationCsvAsset = Resources.Load<TextAsset>("Localization");

            if (localizationCsvAsset == null)
                Log?.LogWarning("[本地化] localizationCsvAsset 为空，文案将原样返回 key");

            _tables = ParseCsv(localizationCsvAsset?.text);
        }

        public void SetLanguage(MvxLanguage language, MvxLanguage fallback)
        {
            _current = language;
            _fallback = fallback;
        }

        public void Initialize(TextAsset? localizationCsvAsset, MvxLanguage language, MvxLanguage fallback)
        {
            Load(localizationCsvAsset);
            SetLanguage(language, fallback);
        }


        public string? GetText(string? namespaceKey, string? typeKey, string name)
        {
            if (string.IsNullOrEmpty(name))
                return string.Empty;

            var key = ComposeKey(namespaceKey, typeKey, name);
            if (TryLookup(key, out var text))
                return text;

            Log?.LogWarning("[本地化] 缺少文案 key：{Key}（语言 {Lang}）", key, _current);
            return name; // maskErrors=true：保持现有“缺 key 返回 key”
        }

        public string? GetText(string? namespaceKey, string? typeKey, string name, params object[]? formatArgs)
        {
            var template = GetText(namespaceKey, typeKey, name);
            if (string.IsNullOrEmpty(template) || formatArgs == null || formatArgs.Length == 0)
                return template;

            try
            {
                return string.Format(template, formatArgs);
            }
            catch (FormatException)
            {
                Log?.LogWarning("[本地化] 文案占位符与参数不匹配：{Name}", name);
                return template;
            }
        }

        public bool TryGetText(out string textValue, string namespaceKey, string typeKey, string name)
        {
            var key = ComposeKey(namespaceKey, typeKey, name);
            if (TryLookup(key, out var text))
            {
                textValue = text;
                return true;
            }

            textValue = name;
            return false;
        }

        public bool TryGetText(out string textValue, string namespaceKey, string typeKey, string name, params object[] formatArgs)
        {
            if (!TryGetText(out textValue, namespaceKey, typeKey, name))
                return false;

            if (formatArgs == null || formatArgs.Length == 0 || string.IsNullOrEmpty(textValue))
                return true;

            try
            {
                textValue = string.Format(textValue, formatArgs);
            }
            catch (FormatException)
            {
                Log?.LogWarning("[本地化] 文案占位符与参数不匹配：{Name}", name);
            }

            return true;
        }

        private bool TryLookup(string key, out string text)
        {
            if (_tables != null)
            {
                if (_tables.TryGetValue(_current, out var current)
                    && current.TryGetValue(key, out text)
                    && !string.IsNullOrEmpty(text))
                    return true;

                if (_tables.TryGetValue(_fallback, out var fallback)
                    && fallback.TryGetValue(key, out text)
                    && !string.IsNullOrEmpty(text))
                    return true;
            }

            text = string.Empty;
            return false;
        }

        private static string ComposeKey(string? namespaceKey, string? typeKey, string name)
        {
            if (string.IsNullOrEmpty(namespaceKey) && string.IsNullOrEmpty(typeKey))
                return name;
            return $"{namespaceKey}|{typeKey}|{name}";
        }

        // 以下 CSV 解析（ParseCsv / ReadCsvRows / AddRow），
        // 只把「语言列」从字符串解析成 MvxLanguage：
        // header[c].Trim() → MvxLanguageHelper.TryParse 成功才作为列；非法列打 warning 跳过。
        // 解析结果类型：Dictionary<MvxLanguage, Dictionary<string, string>>，
        // 内部字典用 StringComparer.Ordinal，空单元格/空 key/重复 key 处理保持原逻辑。
        
          
        private static Dictionary<MvxLanguage, Dictionary<string, string>>? ParseCsv(string? text)
        {
            if (text == null)
                return null;

            var tables = new Dictionary<MvxLanguage, Dictionary<string, string>>();
            if (string.IsNullOrEmpty(text))
            {
                Log?.LogWarning("[本地化] Localization 文件为空");
                return tables;
            }

            var rows = ReadCsvRows(text);
            if (rows.Count == 0)
                return tables;

            var header = rows[0];
            if (header.Count < 2)
            {
                Log?.LogWarning("[本地化] CSV 表头至少要有 key 和一列语言：{Line}", string.Join(",", header));
                return tables;
            }

            var columnLanguages = new MvxLanguage?[header.Count];
            for (var c = 1; c < header.Count; c++)
            {
                var rawLanguage = header[c].Trim();
                if (string.IsNullOrEmpty(rawLanguage))
                    continue;

                if (!MvxLanguageHelper.TryParse(rawLanguage, out var language))
                {
                    Log?.LogWarning("[本地化] CSV 表头语言列非法，已跳过：{Language}", rawLanguage);
                    continue;
                }

                columnLanguages[c] = language;
                if (!tables.ContainsKey(language))
                    tables[language] = new Dictionary<string, string>(StringComparer.Ordinal);
            }

            for (var r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                if (row.Count == 0)
                    continue;

                var key = row[0].Trim();
                if (string.IsNullOrEmpty(key))
                    continue;

                var columnCount = Math.Min(row.Count, columnLanguages.Length);
                for (var c = 1; c < columnCount; c++)
                {
                    if (columnLanguages[c] is not { } language)
                        continue;

                    var value = row[c];
                    if (string.IsNullOrEmpty(value))
                        continue;

                    var entries = tables[language];
                    if (entries.ContainsKey(key))
                        Log?.LogWarning("[本地化] 重复 key（后者覆盖）：{Language}/{Key}", language, key);
                    entries[key] = value;
                }
            }

            return tables;
        }

        /// <summary>按标准 CSV 规则切行/字段：BOM、CRLF/LF、双引号字段（含逗号/换行/"" 转义）。</summary>
        private static List<List<string>> ReadCsvRows(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            var inQuotes = false;

            var start = text[0] == '\uFEFF' ? 1 : 0;
            for (var i = start; i < text.Length; i++)
            {
                var ch = text[i];

                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(ch);
                    }
                    continue;
                }

                if (ch == '"')
                {
                    inQuotes = true;
                }
                else if (ch == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                }
                else if (ch == '\r' || ch == '\n')
                {
                    if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;

                    row.Add(field.ToString());
                    field.Clear();
                    AddRow(rows, row);
                    row = new List<string>();
                }
                else
                {
                    field.Append(ch);
                }
            }

            // 文件末尾没有换行时补最后一行
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                AddRow(rows, row);
            }

            return rows;
        }

        /// <summary>追加一行，跳过完全空行。</summary>
        private static void AddRow(List<List<string>> rows, List<string> row)
        {
            if (row.Count == 1 && string.IsNullOrWhiteSpace(row[0]))
                return;
            rows.Add(row);
        }
        
        /// <summary>合并运行时文案到指定语言字典；value 为空跳过。</summary>
        public void AddTexts(MvxLanguage language, IReadOnlyDictionary<string, string> entries)
        {
            if (entries == null || entries.Count == 0) 
                return;
            
            _tables ??= new Dictionary<MvxLanguage, Dictionary<string, string>>();
            if (!_tables.TryGetValue(language, out var table))
            {
                table = new Dictionary<string, string>(StringComparer.Ordinal);
                _tables[language] = table;
            }
            foreach (var (key, value) in entries)
            {
                if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value)) continue;
                table[key] = value;   // 或 ContainsKey 时跳过/告警，见下方待确认项
            }
        }

    }
}
