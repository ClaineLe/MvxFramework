#nullable enable
using UnityEngine;

namespace MvxFramework.Runtime.Asynchronous
{
    /// <summary>
    /// 隐藏的 PlayerLoop 驱动（DontDestroyOnLoad 单例）：在 Update 中推进所有帧驱动的 MvxAwaitable。
    /// 由 <see cref="MvxAwaitableScheduler"/> 在首次需要等待时按需创建。
    /// </summary>
    internal sealed class MvxAwaitableDriver : MonoBehaviour
    {
        private void Update() => MvxAwaitableScheduler.Tick();

        private void OnDestroy() => MvxAwaitableScheduler.OnDriverDestroyed(this);
    }
}
