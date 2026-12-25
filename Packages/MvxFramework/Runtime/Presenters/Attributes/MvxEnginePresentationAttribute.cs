#nullable enable
using System;
using MvvmCross.Presenters.Attributes;

namespace MvxCross.Presenters.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public abstract class MvxEnginePresentationAttribute : MvxBasePresentationAttribute
    {
        /// <summary>
        /// 处理上一个视图：与Mvx中的AddToBackStack取反，便于理解
        /// </summary>
        public bool ReplacePrevious { get; set; }

        /// <summary>叠加：保留下层可见（≈ MVX AddFragment）。</summary>
        public bool Overlay { get; set; }

        /// <summary>复用已有同类型实例（≈ MVX IsCacheableFragment）。</summary>
        public bool IsCacheable { get; set; }

        public string? Tag { get; set; }
        
        /// <summary>声明自洽校验（presenter 调用）。</summary>
        public virtual void Validate() { }
        
        public string ResolveReuseKey(Type viewType)
        {
            if (viewType == null)
                throw new ArgumentNullException(nameof(viewType));

            return string.IsNullOrEmpty(Tag) ? viewType.FullName ?? viewType.Name : Tag;
        }
    }
}
