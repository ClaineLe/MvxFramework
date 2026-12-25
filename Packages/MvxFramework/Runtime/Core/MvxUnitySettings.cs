#nullable enable
using MvvmCross.Core;

namespace MvxFramework.Runtime
{
    public class MvxUnitySettings : MvxSettings, IMvxUnitySettings
    {
        public bool EnableBindingValidation { get; set; } = true;
        public string TableAssemblyName { get; set; }

        // 非编辑器跳过绑定校验，由 MvxUnityHostBuilder.UseSetting 读取 EnableBindingValidation 生效
        public static MvxUnitySettings CreateDefault()
        {
            return new MvxUnitySettings
            {
                // 非编辑器跳过绑定校验
                EnableBindingValidation =
#if UNITY_EDITOR
                    true,
#else
                    false,
#endif
                //WebGL 单线程下 ConfigureAwait(false) 避免上下文调度，仅启动时读取一次
                ContinueOnCapturedContext =
#if UNITY_WEBGL && !UNITY_EDITOR
                    false,
#else
                    true,
#endif
            };
        }
    }
}