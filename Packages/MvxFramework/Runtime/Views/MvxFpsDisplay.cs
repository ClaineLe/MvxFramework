using UnityEngine;

namespace MvxGame.Scripts
{
    /// <summary>
    /// 帧率显示器：挂到场景中任意物体上即可，不需要额外 UI，F1 切换显示。
    /// 仅在编辑器和 Development Build 中生效，正式包需手动勾选 showInReleaseBuild。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MvxFpsDisplay : MonoBehaviour
    {
        public enum Corner
        {
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight,
        }

        private const float RefreshInterval = 0.5f;
        private const float PanelPadding = 8f;

        [Header("显示")]
        [SerializeField] private bool visible = true;
        [SerializeField] private bool showDetails = true;
        [SerializeField] private KeyCode toggleKey = KeyCode.F1;
        [Tooltip("正式包（非 Development Build）中是否也显示")]
        [SerializeField] private bool showInReleaseBuild;

        [Header("布局")]
        [SerializeField] private Corner corner = Corner.TopLeft;
        [SerializeField] private Vector2 offset = new Vector2(12f, 12f);
        [SerializeField] private int fontSize = 20;
        [SerializeField] private Color textColor = new Color(0.4f, 1f, 0.4f, 1f);

        [Header("其他")]
        [Tooltip("切换场景时保留显示")]
        [SerializeField] private bool dontDestroyOnLoad;

        private bool _supported;
        private float _elapsed;
        private int _frames;
        private float _currentFps;
        private float _minFps = float.MaxValue;
        private float _maxFps;
        private float _totalTime;
        private int _totalFrames;
        private string _text = string.Empty;
        private GUIStyle _style;

        private void Awake()
        {
            // 编辑器和 Development Build 默认开启，正式包需要手动打开开关
            _supported = showInReleaseBuild || Application.isEditor || Debug.isDebugBuild;

            if (dontDestroyOnLoad && transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void Update()
        {
            if (toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey))
            {
                visible = !visible;
            }

            if (!_supported)
            {
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;

            _elapsed += deltaTime;
            _frames++;
            _totalTime += deltaTime;
            _totalFrames++;

            if (_elapsed < RefreshInterval)
            {
                return;
            }

            _currentFps = _frames / _elapsed;
            _minFps = Mathf.Min(_minFps, _currentFps);
            _maxFps = Mathf.Max(_maxFps, _currentFps);
            _elapsed = 0f;
            _frames = 0;

            _text = BuildText();
        }

        private void OnGUI()
        {
            if (!_supported || !visible || string.IsNullOrEmpty(_text))
            {
                return;
            }

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.UpperLeft,
                    wordWrap = false,
                    richText = false,
                };
            }

            _style.fontSize = fontSize;
            _style.normal.textColor = textColor;

            float width = showDetails ? fontSize * 17f : fontSize * 7.5f;
            float height = showDetails ? fontSize * 2.8f : fontSize * 1.9f;
            var rect = new Rect(GetPosition(width, height), new Vector2(width, height));

            GUI.depth = -1000; // 尽量盖在其他 GUI 之上
            GUI.Box(rect, GUIContent.none);
            GUI.Label(
                new Rect(rect.x + PanelPadding, rect.y + PanelPadding * 0.5f,
                    rect.width - PanelPadding * 2f, rect.height - PanelPadding),
                _text, _style);
        }

        private string BuildText()
        {
            if (!showDetails)
            {
                return $"FPS {_currentFps:F1}";
            }

            float averageFps = _totalTime > 0f ? _totalFrames / _totalTime : 0f;
            float frameTimeMs = _currentFps > 0f ? 1000f / _currentFps : 0f;

            return $"FPS {_currentFps:F1}  ({frameTimeMs:F2} ms)\n" +
                   $"min {_minFps:F1}  max {_maxFps:F1}  avg {averageFps:F1}";
        }

        private Vector2 GetPosition(float width, float height)
        {
            bool isLeft = corner == Corner.TopLeft || corner == Corner.BottomLeft;
            bool isTop = corner == Corner.TopLeft || corner == Corner.TopRight;

            float x = isLeft ? offset.x : Screen.width - width - offset.x;
            float y = isTop ? offset.y : Screen.height - height - offset.y;

            return new Vector2(x, y);
        }
    }
}
