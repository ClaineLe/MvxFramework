#nullable enable
using System;

namespace MvxCross.Views
{
    public sealed class MvxEngineLayer : MvxEngineViewStack, IMvxEngineLayer
    {
        public MvxEngineLayerDefinition Definition { get; }

        public MvxEngineLayer(MvxEngineLayerDefinition definition, IMvxVisualNode root) : base(root)
            => Definition = definition ?? throw new ArgumentNullException(nameof(definition));
    }
}