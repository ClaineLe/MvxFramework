#nullable enable
using MvvmCross.Core;

namespace MvxFramework.Runtime
{
    /// <summary>Unity 运行期设置：在 MvvmCross 核心开关之上补充引擎相关开关。</summary>
    public interface IMvxUnitySettings : IMvxSettings
    {
        bool EnableBindingValidation { get; set; }
        string TableAssemblyName { get; set; }
    }
}