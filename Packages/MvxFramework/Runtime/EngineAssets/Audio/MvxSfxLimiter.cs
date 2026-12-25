#nullable enable
using UnityEngine;

namespace MvxFramework.Runtime.EngineAssets
{
    /// <summary>
    /// SFX 软限幅器：挂在 SFX AudioSource 所在节点上，OnAudioFilterRead 对混音后的采样做软削波。
    /// 即使多个 PlayOneShot 叠加，输出峰值也只会平滑逼近 1.0 而不会硬削波破音，作为聚合/限流的最终兜底。
    /// 回调运行在音频线程，只做纯数学运算，不能访问 Unity API。
    /// </summary>
    internal sealed class MvxSfxLimiter : MonoBehaviour
    {
        /// <summary>线性区上限：|sample| ≤ Threshold 原样输出。</summary>
        private const float Threshold = 0.92f;

        /// <summary>Threshold 到 1.0 之间的剩余幅度。</summary>
        private const float Range = 1f - Threshold;

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (data == null || data.Length == 0)
                return;

            for (int i = 0; i < data.Length; i++)
            {
                float sample = data[i];
                float abs = sample >= 0f ? sample : -sample;
                if (abs <= Threshold)
                    continue;

                // 软削波：excess/(1+excess) 在 Threshold 处一阶连续，随幅度增大平滑趋向 1.0
                float excess = (abs - Threshold) / Range;
                float limited = Threshold + Range * (excess / (1f + excess));
                data[i] = sample >= 0f ? limited : -limited;
            }
        }
    }
}
