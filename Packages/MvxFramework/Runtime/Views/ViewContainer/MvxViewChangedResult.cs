#nullable enable
using System.Collections.Generic;

namespace MvxCross.Views
{
    public readonly struct MvxViewChangedResult
    {
        public static readonly MvxViewChangedResult None = default;

        public IReadOnlyList<IMvxEngineView>? Removed { get; init; }
    }
}