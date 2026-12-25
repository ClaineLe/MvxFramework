#nullable enable
using System;

namespace MvxCross.Views
{
    public sealed class MvxEngineLayerDefinition
    {
        public string Name { get; }
        public int SortingOrder { get; }
        public bool IsDefault { get; }

        public int ResolutionWidth { get; }
        public int ResolutionHeight { get; }

        public MvxEngineLayerDefinition(string name, int sortingOrder, int resolutionWidth, int resolutionHeight, bool isDefault = false)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("层名不能为空", nameof(name));
            Name = name;
            SortingOrder = sortingOrder;
            ResolutionWidth = resolutionWidth;
            ResolutionHeight = resolutionHeight;
            IsDefault = isDefault;
        }
    }
}