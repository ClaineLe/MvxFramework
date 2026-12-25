using System.Threading;
using System.Threading.Tasks;

namespace MvxFramework.Runtime.Hosting.Bootstrap
{
    public interface IMvxBootstrapStep
    {
        string Name { get; }
        Task ExecuteAsync(MvxBlackboard blackboard, CancellationToken ct);
    }
}
