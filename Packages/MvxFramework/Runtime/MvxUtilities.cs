using UnityEngine;

namespace MvxFramework.Runtime
{
    public static class MvxUtilities
    {
        public static Color ParseHtmlColor(string html)
        {
            ColorUtility.TryParseHtmlString(html, out var color);
            return color;
        }
        
        
        /// <summary>
        /// 在地面（XZ 平面）画一个圆。Gizmos 没有 DrawWireDisc，
        /// 用 DrawLine 连一圈；DrawWireSphere 是球体，压扁后会糊在地面上。
        /// </summary>
        public static void DrawGroundCircle(Vector3 center, float radius, float yOffset, int segments = 48)
        {
            if (radius <= 0.0001f)
                return;

            float y = center.y + yOffset;
            Vector3 previous = new Vector3(center.x + radius, y, center.z);

            for (int i = 1; i <= segments; i++)
            {
                float angle = Mathf.PI * 2f * i / segments;
                var next = new Vector3(
                    center.x + Mathf.Cos(angle) * radius,
                    y,
                    center.z + Mathf.Sin(angle) * radius);

                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}