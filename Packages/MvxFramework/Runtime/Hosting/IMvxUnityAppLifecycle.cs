#nullable enable
using System.Threading.Tasks;

namespace MvxFramework.Runtime.Hosting
{
    public interface IMvxUnityAppLifecycle
    {
        Task StartAsync();     // 冷启动/重启后统一启动入口
        void RestartCold(); // 冷重启: 退出App进程，重新拉起App
    }
}