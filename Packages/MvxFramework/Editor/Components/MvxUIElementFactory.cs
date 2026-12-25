using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MvxFramework.Editor.Views.Components
{
    /// <summary>
    /// 编辑器侧的 Mvx UI 元素工厂：造对象、挂组件、设父级、对齐、注册 Undo。
    /// <para>不关心业务默认值（Sprite / 文本 / 颜色），那些属于菜单层，便于被其它创建入口复用。</para>
    /// <para>调用方用 <see cref="MvxUndoScope"/> 包住整段操作，保证一次 Ctrl+Z 撤销整个动作。</para>
    /// </summary>
    internal static class MvxUIElementFactory
    {
        private const string UILayerName = "UI";

        private static readonly Vector2 DefaultReferenceResolution = new Vector2(1920f, 1080f);

        // ───────────────────────── 元素创建 ─────────────────────────

        /// <summary>创建固定尺寸元素，返回主组件。附属组件按声明顺序挂在主组件之后。</summary>
        public static T Create<T>(MenuCommand command, string name, Vector2 size, params Type[] additionalComponents)
            where T : Component
            => CreateCore<T>(command, name, size, stretch: false, additionalComponents);

        /// <summary>创建铺满父节点的元素（Panel、遮罩等），返回主组件。</summary>
        public static T CreateStretched<T>(MenuCommand command, string name, params Type[] additionalComponents)
            where T : Component
            => CreateCore<T>(command, name, size: null, stretch: true, additionalComponents);

        /// <summary>在指定父节点下创建铺满的子元素，不参与菜单摆放流程。</summary>
        public static T CreateChild<T>(GameObject parent, string name, params Type[] additionalComponents)
            where T : Component
        {
            var go = NewElementObject(name, typeof(T), additionalComponents);
            Undo.SetTransformParent(go.transform, parent.transform, "");

            go.layer = parent.layer;
            StretchToParent((RectTransform)go.transform);

            return go.GetComponent<T>();
        }

        /// <summary>
        /// 在父节点下创建固定尺寸、按 anchor 对齐的子元素。
        /// <para>anchorMin = anchorMax = anchor，pivot 固定 (0.5, 0.5)，
        /// 因此 anchoredPosition 表示「相对锚点的中心偏移」。</para>
        /// </summary>
        public static T CreateChildAnchored<T>(
            GameObject parent, string name, Vector2 anchor, Vector2 anchoredPosition, Vector2 size,
            params Type[] additionalComponents)
            where T : Component
        {
            var go = NewElementObject(name, typeof(T), additionalComponents);
            Undo.SetTransformParent(go.transform, parent.transform, "");

            go.layer = parent.layer;

            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            return go.GetComponent<T>();
        }

        /// <summary>
        /// 在父节点下创建铺满的纯容器（RectTransform，可附加 RectMask2D 等），并按 padding 内缩。
        /// <para>padding 语义为 (left, bottom, right, top)，直接对应 offsetMin / offsetMax。</para>
        /// </summary>
        public static RectTransform CreateChildArea(
            GameObject parent, string name, Vector4 padding, params Type[] additionalComponents)
        {
            var components = new List<Type> { typeof(RectTransform) };
            if (additionalComponents != null && additionalComponents.Length > 0)
                components.AddRange(additionalComponents);

            var go = ObjectFactory.CreateGameObject(name, components.ToArray());
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Undo.SetTransformParent(go.transform, parent.transform, "");

            go.layer = parent.layer;

            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding.x, padding.y);
            rect.offsetMax = new Vector2(-padding.z, -padding.w);

            return rect;
        }

        private static T CreateCore<T>(
            MenuCommand command, string name, Vector2? size, bool stretch, Type[] additionalComponents)
            where T : Component
        {
            var go = NewElementObject(name, typeof(T), additionalComponents);

            if (size.HasValue)
                ((RectTransform)go.transform).sizeDelta = size.Value;

            Place(go, command, stretch);
            return go.GetComponent<T>();
        }

        /// <summary>统一的「UI 对象骨架」：RectTransform + CanvasRenderer + 主组件 + 附属组件，并注册 Undo。</summary>
        private static GameObject NewElementObject(string name, Type primary, Type[] additionalComponents)
        {
            var components = new List<Type> { typeof(RectTransform), typeof(CanvasRenderer), primary };
            if (additionalComponents != null && additionalComponents.Length > 0)
                components.AddRange(additionalComponents);

            var go = ObjectFactory.CreateGameObject(name, components.ToArray());
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        // ───────────────────────── Canvas / EventSystem ─────────────────────────

        /// <summary>创建 Canvas（Canvas + CanvasScaler + GraphicRaycaster），并按右键上下文摆好。</summary>
        public static GameObject CreateCanvas(MenuCommand command)
        {
            var canvas = NewCanvas();

            if (command.context is GameObject context)
            {
                SetParentAndAlign(canvas, context);
                if (context.transform is RectTransform)
                    StretchToParent((RectTransform)canvas.transform);
            }
            else
            {
                StageUtility.PlaceGameObjectInCurrentStage(canvas);

                var prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
                if (prefabStage != null)
                    Undo.SetTransformParent(canvas.transform, prefabStage.prefabContentsRoot.transform, "");
            }

            Selection.activeGameObject = canvas;
            return canvas;
        }

        /// <summary>创建 EventSystem（EventSystem + StandaloneInputModule），已存在则复用。</summary>
        public static void CreateEventSystem(MenuCommand command)
            => EnsureEventSystem(command.context as GameObject, select: true);

        private static GameObject NewCanvas()
        {
            var go = ObjectFactory.CreateGameObject(
                "Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(go, "Create Canvas");

            go.layer = LayerMask.NameToLayer(UILayerName);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = DefaultReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            // Prefab 编辑模式下不往场景里塞 EventSystem
            if (PrefabStageUtility.GetCurrentPrefabStage() == null)
                EnsureEventSystem(null, select: false);

            return go;
        }

        private static void EnsureEventSystem(GameObject parent, bool select)
        {
            var stage = parent == null
                ? StageUtility.GetCurrentStageHandle()
                : StageUtility.GetStageHandle(parent);

            var existing = stage.FindComponentOfType<EventSystem>();
            if (existing != null)
            {
                if (select) Selection.activeGameObject = existing.gameObject;
                return;
            }

            var go = ObjectFactory.CreateGameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");

            if (parent == null)
                StageUtility.PlaceGameObjectInCurrentStage(go);
            else
                SetParentAndAlign(go, parent);

            ObjectFactory.AddComponent<EventSystem>(go);
            ObjectFactory.AddComponent<StandaloneInputModule>(go);

            if (select) Selection.activeGameObject = go;
        }

        // ───────────────────────── 摆放 ─────────────────────────

        private static void Place(GameObject element, MenuCommand command, bool stretch)
        {
            var parent = ResolveParent(command);

            GameObjectUtility.EnsureUniqueNameForSibling(element);
            SetParentAndAlign(element, parent);

            var rect = (RectTransform)element.transform;
            if (stretch)
                StretchToParent(rect);
            else if (command.context == null)
                CenterInSceneView(parent, rect);

            Undo.RegisterFullObjectHierarchyUndo(parent, "");
        }

        /// <summary>
        /// 解析父级：
        /// 右键了对象 → 用它（无 Canvas 祖先则在它下面补一个 Canvas）；
        /// 没右键对象 → 找场景里可用的 Canvas，找不到就新建。
        /// </summary>
        private static GameObject ResolveParent(MenuCommand command)
        {
            if (command.context is GameObject context)
            {
                if (context.GetComponentsInParent<Canvas>(true).Length > 0)
                    return context;

                var canvas = NewCanvas();
                Undo.SetTransformParent(canvas.transform, context.transform, "");
                if (context.transform is RectTransform)
                    StretchToParent((RectTransform)canvas.transform);
                return canvas;
            }

            var rootCanvas = GetOrCreateCanvas();

            // Prefab 模式：Canvas 必须在 Prefab 内容里，否则挂到 Prefab 根
            var prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage != null && !prefabStage.IsPartOfPrefabContents(rootCanvas))
                return prefabStage.prefabContentsRoot;

            return rootCanvas;
        }

        private static GameObject GetOrCreateCanvas()
        {
            var selected = Selection.activeGameObject;
            if (selected != null)
            {
                var canvas = selected.GetComponentInParent<Canvas>();
                if (IsValidCanvas(canvas)) return canvas.gameObject;
            }

            foreach (var canvas in StageUtility.GetCurrentStageHandle().FindComponentsOfType<Canvas>())
                if (IsValidCanvas(canvas)) return canvas.gameObject;

            var created = NewCanvas();
            StageUtility.PlaceGameObjectInCurrentStage(created);
            return created;
        }

        private static bool IsValidCanvas(Canvas canvas)
        {
            if (canvas == null || !canvas.gameObject.activeInHierarchy) return false;
            if (EditorUtility.IsPersistent(canvas)) return false;
            if ((canvas.hideFlags & HideFlags.HideInHierarchy) != 0) return false;
            return StageUtility.GetStageHandle(canvas.gameObject) == StageUtility.GetCurrentStageHandle();
        }

        // ───────────────────────── 几何 / 层 ─────────────────────────

        private static void SetParentAndAlign(GameObject child, GameObject parent)
        {
            Undo.SetTransformParent(child.transform, parent.transform, "");

            if (child.transform is RectTransform rect)
            {
                rect.anchoredPosition = Vector2.zero;
                var position = rect.localPosition;
                position.z = 0f;
                rect.localPosition = position;
            }
            else
            {
                child.transform.localPosition = Vector3.zero;
            }

            child.transform.localRotation = Quaternion.identity;
            child.transform.localScale = Vector3.one;
            SetLayerRecursively(child, parent.layer);
        }

        private static void StretchToParent(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            var t = go.transform;
            for (var i = 0; i < t.childCount; i++)
                SetLayerRecursively(t.GetChild(i).gameObject, layer);
        }

        /// <summary>从菜单创建（未右键指定父级）时，把元素放到 SceneView 中心。</summary>
        private static void CenterInSceneView(GameObject parent, RectTransform item)
        {
            var canvasRect = parent.transform as RectTransform;
            var sceneView = SceneView.lastActiveSceneView;
            if (canvasRect == null || sceneView == null || sceneView.camera == null) return;

            var camera = sceneView.camera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    new Vector2(camera.pixelWidth * 0.5f, camera.pixelHeight * 0.5f),
                    camera, out var local))
                return;

            var canvasSize = canvasRect.sizeDelta;
            var canvasPivot = canvasRect.pivot;
            var itemSize = item.sizeDelta;

            local.x = Mathf.Clamp(local.x + canvasSize.x * canvasPivot.x, 0f, canvasSize.x);
            local.y = Mathf.Clamp(local.y + canvasSize.y * canvasPivot.y, 0f, canvasSize.y);

            var min = new Vector3(
                canvasSize.x * (0f - canvasPivot.x) + itemSize.x * item.pivot.x,
                canvasSize.y * (0f - canvasPivot.y) + itemSize.y * item.pivot.y, 0f);
            var max = new Vector3(
                canvasSize.x * (1f - canvasPivot.x) - itemSize.x * item.pivot.x,
                canvasSize.y * (1f - canvasPivot.y) - itemSize.y * item.pivot.y, 0f);

            item.anchoredPosition = new Vector2(
                Mathf.Clamp(local.x - canvasSize.x * item.anchorMin.x, min.x, max.x),
                Mathf.Clamp(local.y - canvasSize.y * item.anchorMin.y, min.y, max.y));
            item.localRotation = Quaternion.identity;
            item.localScale = Vector3.one;
        }
    }

    /// <summary>
    /// 把一段编辑器操作收进独立 Undo 组：using 结束后统一命名，一次 Ctrl+Z 撤销整组。
    /// </summary>
    internal readonly struct MvxUndoScope : IDisposable
    {
        private readonly string _name;

        public MvxUndoScope(string name)
        {
            _name = name;
            Undo.IncrementCurrentGroup();
        }

        public void Dispose() => Undo.SetCurrentGroupName(_name);
    }
}
