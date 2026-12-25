using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MvvmCross.Localization;
using MvxFramework.Runtime.Bootstrap;
using MvxFramework.Runtime.Localization;

namespace MvxFramework.Runtime.Hosting.Bootstrap
{
    public sealed class MvxBootstrapRunner
    {
        private readonly List<IMvxBootstrapStep> _steps = new();

        private readonly IMvxBootstrapView _bootstrapView;
        private readonly MvxBlackboard _blackboard;
        public MvxBlackboard Blackboard => _blackboard;
        
        public MvxBootstrapRunner(IMvxBootstrapView bootstrapView)
        {
            _blackboard = new MvxBlackboard();
            _blackboard.Set(bootstrapView);
            _bootstrapView = bootstrapView;
        }

        public MvxBootstrapRunner Add(IMvxBootstrapStep step)
        {
            _steps.Add(step);
            return this;
        }

        public async Task RunAsync(CancellationToken ct = default)
        {
            var localization = _blackboard.Get<IMvxTextProvider>();
            for (int i = 0; i < _steps.Count; i++)
            {
                var step = _steps[i];
                var content = $"[{i}/{_steps.Count}]{localization.Translate(step.Name)}";
                _bootstrapView.SetContent(content);
                try
                {
                    await step.ExecuteAsync(_blackboard, ct);
                    await Task.Yield();
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) { throw new MvxBootstrapException(step.Name, ex); }
            }
            _bootstrapView.SetContent($"[{_steps.Count}/{_steps.Count}]");
        }
    }
}
