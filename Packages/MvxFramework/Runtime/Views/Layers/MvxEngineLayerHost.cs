#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using MvvmCross.Exceptions;
using MvvmCross.Logging;

namespace MvxCross.Views
{
    public abstract class MvxEngineLayerHost : IMvxEngineLayerHost, IDisposable
    {
        private readonly ILogger? _logger;
        private readonly List<MvxEngineLayerDefinition> _ordered = new();
        private readonly Dictionary<string, MvxEngineLayerDefinition> _definitions = new(StringComparer.Ordinal);
        private readonly Dictionary<string, IMvxEngineLayer> _layers = new(StringComparer.Ordinal);
        
        private MvxEngineLayerDefinition? _default;

        public IReadOnlyList<MvxEngineLayerDefinition> Layers => _ordered;

        protected MvxEngineLayerHost(IReadOnlyList<MvxEngineLayerDefinition> definitions)
        {
            _logger = MvxLogHost.GetLog(this.GetType().Name);
            foreach (var def in definitions)
                Add(def);
            _ordered.Sort(static (a, b) => a.SortingOrder.CompareTo(b.SortingOrder));
        }

        /// <summary>唯一的工厂：按声明造一条顶层带（含它的 Canvas 根节点）。</summary>
        protected abstract IMvxEngineLayer CreateLayer(MvxEngineLayerDefinition definition);

        public IMvxEngineLayer Get(string layerName)
        {
            if (_layers.TryGetValue(layerName, out var cached))
                return cached;

            if (!_definitions.TryGetValue(layerName, out var definition))
                throw new MvxException($"未注册的 UI 层：'{layerName}'。已注册：[{string.Join(", ", _ordered.Select(l => l.Name))}]");

            var layer = CreateLayer(definition);
            _layers.Add(layerName, layer);
            return layer;
        }

        public IMvxEngineLayer GetDefault()
            => Get((_default ?? throw new MvxException("未配置默认层，无法承载未标注 attribute 的 View")).Name);

        public void EnsureAll()
        {
            foreach (var definition in _ordered)
                Get(definition.Name);
        }

        private void Add(MvxEngineLayerDefinition def)
        {
            if (def is null)
                throw new ArgumentNullException(nameof(def));

            if (_definitions.ContainsKey(def.Name))
                throw new MvxException($"UI 层名重复：'{def.Name}'");

            foreach (var existing in _ordered)
                if (existing.SortingOrder == def.SortingOrder)
                    throw new MvxException($"UI 层排序值冲突：'{def.Name}' 与 '{existing.Name}' 都是 {def.SortingOrder}");

            if (def.IsDefault)
            {
                if (_default != null)
                    throw new MvxException($"默认层重复：'{def.Name}' 与 '{_default.Name}' 都标记了 IsDefault。整个 App 只能有一个默认层。");
                _default = def;
            }

            _definitions.Add(def.Name, def);
            _ordered.Add(def);
        }
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (var layer in _layers.Values)
            {
                try { layer.Dispose(); }
                catch (Exception ex) { _logger?.LogError(ex, "释放层失败：{Layer}", layer.Definition.Name); }
            }
            _layers.Clear();
        }
    }
}