using MvxFramework.Runtime.Platform;
using UnityEngine;

namespace MvxFramework.Runtime.Views.Components
{
    public sealed class MvxSafeAreaFitter : MonoBehaviour
    {
        // private Rect _lastSafeArea;
        // private int _lastWidth;
        // private int _lastHeight;
        //
        // private void OnEnable() => Apply(force: true);
        //
        // private void Update() => Apply();
        //
        // private void Apply(bool force = false)
        // {
        //     var safe = MvxPlatform.Current.GetSafeArea();
        //     var width = Screen.width;
        //     var height = Screen.height;
        //
        //     if (!force && width == _lastWidth && height == _lastHeight && safe == _lastSafeArea)
        //         return;
        //
        //     var s = Screen.safeArea;
        //     Debug.Log(
        //         $"screen={Screen.width}x{Screen.height} " +
        //         $"L={s.xMin:F0} R={Screen.width - s.xMax:F0} " +
        //         $"T={Screen.height - s.yMax:F0} B={s.yMin:F0}"
        //     );
        //
        //     
        //     _lastWidth = width;
        //     _lastHeight = height;
        //     _lastSafeArea = safe;
        //
        //     var rt = (RectTransform)transform;
        //
        //     bool fullScreen = width <= 0 || height <= 0 ||
        //                       safe.width <= 0 || safe.height <= 0 ||
        //                       Mathf.Approximately(safe.xMin, 0f) &&
        //                       Mathf.Approximately(safe.yMin, 0f) &&
        //                       Mathf.Approximately(safe.xMax, width) &&
        //                       Mathf.Approximately(safe.yMax, height);
        //
        //     if (fullScreen)
        //     {
        //         rt.anchorMin = Vector2.zero;
        //         rt.anchorMax = Vector2.one;
        //     }
        //     else
        //     {
        //         rt.anchorMin = new Vector2(safe.xMin / width, safe.yMin / height);
        //         rt.anchorMax = new Vector2(safe.xMax / width, safe.yMax / height);
        //     }
        //
        //     rt.offsetMin = Vector2.zero;
        //     rt.offsetMax = Vector2.zero;
        // }
    }

}