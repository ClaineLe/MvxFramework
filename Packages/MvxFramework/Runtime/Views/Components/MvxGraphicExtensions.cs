using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Components
{
#nullable enable
    public static class GraphicExtensions
    {
        private sealed class ScaleState
        {
            public Vector3 BaseScale;
            public bool BaseCaptured;
            public Coroutine? Routine;
        }

        // 用弱引用表：Graphic 被销毁/回收后，状态可被 GC 收走，避免泄漏
        private static readonly ConditionalWeakTable<Graphic, ScaleState> States = new();

        /// <summary>与 Graphic.CrossFadeAlpha 对称：缩放到“基准 × multiplier”。</summary>
        public static void CrossFadeScale(this Graphic graphic, float multiplier, float duration, bool ignoreTimeScale)
        {
            if (graphic == null || !graphic.isActiveAndEnabled) return; // 伪 null + 未激活

            var state = States.GetOrCreateValue(graphic);
            if (!state.BaseCaptured)
            {
                state.BaseScale = graphic.transform.localScale; // 首次记录基准
                state.BaseCaptured = true;
            }

            var target = state.BaseScale * multiplier;

            if (duration <= 0f)
            {
                if (state.Routine != null)
                {
                    graphic.StopCoroutine(state.Routine);
                    state.Routine = null;
                }

                graphic.transform.localScale = target;
                return;
            }

            if (state.Routine != null) graphic.StopCoroutine(state.Routine); // 打断上一次
            state.Routine = graphic.StartCoroutine(Run(graphic, target, duration, ignoreTimeScale, state));
        }

        private static IEnumerator Run(Graphic graphic, Vector3 target, float duration,
            bool ignoreTimeScale, ScaleState state)
        {
            var tr = graphic.transform;
            var from = tr.localScale; // 从当前值出发，连点不跳变

            for (var t = 0f; t < duration; t += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime)
            {
                if (graphic == null) yield break; // 销毁即停
                tr.localScale = Vector3.Lerp(from, target, t / duration);
                yield return null;
            }

            if (graphic != null) tr.localScale = target;
            state.Routine = null;
        }
    }
}
