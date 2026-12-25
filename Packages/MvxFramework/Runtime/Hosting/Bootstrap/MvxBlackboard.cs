using System;
using System.Collections.Generic;
using System.Linq;

namespace MvxFramework.Runtime.Hosting.Bootstrap
{
#nullable enable
    public sealed class MvxBlackboard
    {
        private readonly Dictionary<Type, object> _artifacts = new();

        public MvxBlackboard()
        {
        }

        public void Set<T>(T value)
        {
            _artifacts[typeof(T)] = value ?? throw new ArgumentNullException(nameof(value), $"引导期产物 '{typeof(T).Name}' 不允许为 null。");
        }

        public T Get<T>()
        {
            if (_artifacts.TryGetValue(typeof(T), out var value))
                return (T)value;

            throw new InvalidOperationException($"[Bootstrap] 引导期产物 '{typeof(T).Name}' 尚未就绪。" + DescribeArtifacts());
        }

        public bool TryGet<T>(out T? value)
        {
            if (_artifacts.TryGetValue(typeof(T), out var raw))
            {
                value = (T)raw;
                return true;
            }

            value = default;
            return false;
        }

        private string DescribeArtifacts()
        {
            return _artifacts.Count == 0 ? "（当前没有任何产物）" : $"（已就绪：{string.Join(", ", _artifacts.Keys.Select(k => k.Name))}）";
        }
    }
}
