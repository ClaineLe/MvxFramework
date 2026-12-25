using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views.Components
{
    public static class ScrollRectExtensions
    {
        /// <summary>
        /// 将 ScrollRect 滚动到让 target 居中。
        /// </summary>
        public static void ScrollTo(
            this ScrollRect scroll,
            RectTransform target,
            bool animated = true,
            float duration = 0.25f,
            ScrollTargetAlignment alignment = ScrollTargetAlignment.Center)
        {
            if (scroll == null || target == null)
                return;

            var viewport = scroll.viewport != null
                ? scroll.viewport
                : scroll.transform as RectTransform;

            var content = scroll.content;
            if (viewport == null || content == null)
                return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            Canvas.ForceUpdateCanvases();

            var targetCenter = target.TransformPoint(target.rect.center);
            var local = content.InverseTransformPoint(targetCenter);

            var normalized = new Vector2(
                scroll.horizontalNormalizedPosition,
                scroll.verticalNormalizedPosition);

            if (scroll.horizontal)
            {
                var range = Mathf.Max(0f, content.rect.width - viewport.rect.width);
                if (range <= 0f)
                {
                    normalized.x = 0f;
                }
                else
                {
                    var distanceFromLeft = local.x - content.rect.xMin;
                    var offset = distanceFromLeft - viewport.rect.width * 0.5f;
                    normalized.x = Mathf.Clamp01(offset / range);
                }
            }

            if (scroll.vertical)
            {
                var range = Mathf.Max(0f, content.rect.height - viewport.rect.height);
                if (range <= 0f)
                {
                    normalized.y = 1f;
                }
                else
                {
                    float localY;
                    float offset;

                    switch (alignment)
                    {
                        case ScrollTargetAlignment.Top:
                            localY = GetLocalY(target, content, target.rect.yMax);
                            offset = content.rect.yMax - localY;
                            break;

                        case ScrollTargetAlignment.Bottom:
                            localY = GetLocalY(target, content, target.rect.yMin);
                            offset = content.rect.yMax - localY - viewport.rect.height;
                            break;

                        default:
                            localY = local.y;
                            offset = content.rect.yMax - localY - viewport.rect.height * 0.5f;
                            break;
                    }

                    normalized.y = 1f - Mathf.Clamp01(offset / range);
                }
            }


            if (!animated)
            {
                ApplyNormalized(scroll, normalized);
                return;
            }

            // 快速连点时避免多个补间互相打架；ScrollRect 上一般没有其它协程
            scroll.StopAllCoroutines();
            scroll.StartCoroutine(AnimateTo(scroll, normalized, duration));
        }

        private static void ApplyNormalized(ScrollRect scroll, Vector2 value)
        {
            scroll.horizontalNormalizedPosition = value.x;
            scroll.verticalNormalizedPosition = value.y;
        }

        private static IEnumerator AnimateTo(ScrollRect scroll, Vector2 to, float duration)
        {
            var from = new Vector2(
                scroll.horizontalNormalizedPosition,
                scroll.verticalNormalizedPosition);

            var d = Mathf.Max(0.0001f, duration);
            var t = 0f;

            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / d;
                var k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

                ApplyNormalized(scroll, new Vector2(
                    Mathf.Lerp(from.x, to.x, k),
                    Mathf.Lerp(from.y, to.y, k)));

                yield return null;
            }

            ApplyNormalized(scroll, to);
        }
        
        private static float GetLocalY(RectTransform target, RectTransform content, float targetLocalY)
        {
            var world = target.TransformPoint(new Vector3(target.rect.center.x, targetLocalY, 0f));
            return content.InverseTransformPoint(world).y;
        }

    }
}
