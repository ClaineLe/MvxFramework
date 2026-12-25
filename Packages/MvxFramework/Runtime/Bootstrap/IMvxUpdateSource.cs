#nullable enable
using System;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 一帧的时间切片。<see cref="Delta"/> 受 timeScale 影响（timeScale = 0 时为 0，
    /// 逻辑天然暂停）；<see cref="UnscaledDelta"/> 供过场 / Fade / UI 动画使用。
    /// </summary>
    public readonly struct MvxFrameTime
    {
        public readonly float Delta;
        public readonly float UnscaledDelta;

        public MvxFrameTime(float delta, float unscaledDelta)
        {
            Delta = delta;
            UnscaledDelta = unscaledDelta;
        }
    }

    /// <summary>
    /// 帧更新源：让不继承 MonoBehaviour 的运行时对象（Driver、应用服务）也能收到 Update，
    /// 而不必依赖协程（协程在 timeScale = 0 时会停，且生命周期与 View 绑死）。
    /// </summary>
    public interface IMvxUpdateSource
    {
        event Action<MvxFrameTime>? Updated;
    }
}