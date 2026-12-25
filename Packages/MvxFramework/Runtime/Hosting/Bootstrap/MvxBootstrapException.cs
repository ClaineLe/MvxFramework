using System;

namespace MvxFramework.Runtime.Hosting.Bootstrap
{
    public sealed class MvxBootstrapException : Exception
    {
        public MvxBootstrapException(string stepName, Exception inner)
            : base($"[Bootstrap] 步骤「{stepName}」失败: {inner.Message}", inner)
            => StepName = stepName;
        public string StepName { get; }
    }
}