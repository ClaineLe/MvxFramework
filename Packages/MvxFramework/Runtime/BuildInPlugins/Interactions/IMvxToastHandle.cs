#nullable enable
using System;

namespace MvvmCross.Plugin.Interactions
{
    public interface IMvxToastHandle : IDisposable
    {
        bool IsShowing { get; }
    }
}