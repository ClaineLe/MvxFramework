#nullable enable
using System;
using System.Collections.Generic;
using cfg;
using MvxCross.ViewModels;
using MvxFramework.Runtime.ViewModels;
using MvxTableProvider = BuildInPlugins.DataTables.MvxTableProvider<cfg.Tables>;

namespace MvxGame.HotAssemblies.Application
{
    namespace Shared
    {
        public static class ConfigProviderExtensions
        {
            private static readonly InvalidOperationException NotLoadedConfig = new("配置表尚未加载");

            public static IEnumerable<BattleLevel> FindLevels(this MvxTableProvider configProvider)
            {
                var tables = configProvider.Config ?? throw NotLoadedConfig;
                return tables.TbBattleLevel.DataList;
            }          
            
            public static IEnumerable<BattleUnit> FindBattleUnit(
                this MvxTableProvider configProvider,
                params UnitType[] unitTypes)
            {
                var tables = configProvider.Config ?? throw NotLoadedConfig;

                var result = new List<BattleUnit>();
                if (unitTypes.Length == 0)
                    return result;

                foreach (var unit in tables.TbBattleUnit.DataList)
                {
                    for (int i = 0; i < unitTypes.Length; i++)
                    {
                        if (unit.UnitType == unitTypes[i])
                        {
                            result.Add(unit);
                            break;
                        }
                    }
                }

                return result;
            }

            
            public static IEnumerable<EntryCfg> FindEntries(
                this MvxTableProvider configProvider,
                string rootViewModelName,
                EntryRegion? region)
            {
                var tables = configProvider.Config ?? throw NotLoadedConfig;
                var list = new List<EntryCfg>();
                foreach (var entry in tables.TbEntryCfg.DataList)
                {
                    if (entry.RootViewModel == rootViewModelName && (region == null || entry.Region == region))
                    {
                        list.Add(entry);
                    }
                }

                list.Sort((a, b) => a.Sort.CompareTo(b.Sort));
                return list;
            }
            
            /// <summary>
            /// 解析页签的跳转目标。
            /// <para>返回 null 表示"该页签只切换选中、不换页"（未配置 ViewModelName）；
            /// 配了却解析不到类型属于配置错误，直接抛。</para>
            /// </summary>
            public static Type? ResolveJumpTo(this cfg.EntryCfg? entryCfg)
            {
                if (entryCfg is null)
                    return null; // 或 ArgumentNullException，但不要 NRE

                var viewModelName = entryCfg.ViewModelName;
                if (string.IsNullOrWhiteSpace(viewModelName))
                    return null; // ← 合法：不换页

                return MvxViewModelHelper.GetViewModelType(viewModelName)
                       ?? throw new InvalidOperationException(
                           $"没有找到页签的视图模型类型：{viewModelName}（Id={entryCfg.Id}, SysName={entryCfg.SysName}）");
            }
        }
    }
}
