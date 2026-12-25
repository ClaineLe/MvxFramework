#nullable enable
using System;

namespace MvxCross.Views
{
    public interface IMvxEngineLayer : IMvxEngineViewStack, IDisposable
    {
        MvxEngineLayerDefinition Definition { get; }
    }
}