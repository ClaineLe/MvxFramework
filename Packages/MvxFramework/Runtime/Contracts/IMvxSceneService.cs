using System;
using System.Threading;
using System.Threading.Tasks;

namespace MvxCross.Contracts
{
#nullable enable
    public interface IMvxSceneService
    {
        string? CurrentScene { get; }

        Task LoadAsync(string sceneKey,
            bool additive = false,
            IProgress<float>? progress = null,
            CancellationToken ct = default);

        Task UnloadAsync(string sceneKey, CancellationToken ct = default);
    }
}