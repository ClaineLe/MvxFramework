#nullable enable
using System;
using System.Collections.Generic;
using MvxCross.Views;
using UnityEngine;
using UnityEngine.UI;

namespace MvxFramework.Runtime.Views
{
    /// <summary>
    /// Unity 侧的顶层层宿主：把"声明"变成"带 Canvas 的层根"。
    /// 视图内的槽不在这里创建 —— 那是宿主 View 的容器职责。
    /// </summary>
    public sealed class MvxUnityLayerHost : MvxEngineLayerHost
    {
        private readonly Transform _uiRoot;
        public MvxUnityLayerHost(Transform uiRoot, IReadOnlyList<MvxEngineLayerDefinition> definitions) : base(
            definitions)
        {
            _uiRoot = uiRoot != null ? uiRoot : throw new ArgumentNullException(nameof(uiRoot));
        }

        protected override IMvxEngineLayer CreateLayer(MvxEngineLayerDefinition definition)
        {
            var root = EnsureLayerRoot(definition);
            return new MvxEngineLayer(definition, MvxUnityVisualNode.EnsureGet(root.gameObject));
        }

        /// 这个节点不允许美术预置
        private RectTransform EnsureLayerRoot(MvxEngineLayerDefinition definition)
        {
            var nodeName = $"[{definition.Name}]";

            if (_uiRoot.Find(nodeName) is not RectTransform existing)
                return BuildLayerRoot(definition, nodeName);

            for (var i = existing.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(existing.GetChild(i).gameObject);

            if (!existing.TryGetComponent<Canvas>(out var canvas))
                canvas = existing.gameObject.AddComponent<Canvas>();

            ApplyCanvasSettings(canvas, definition);
            return existing;
        }

        /// <summary>纯创建：GameObject + Canvas + CanvasScaler + GraphicRaycaster。</summary>
        private RectTransform BuildLayerRoot(MvxEngineLayerDefinition definition, string nodeName)
        {
            var go = new GameObject(nodeName, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            var rt = (RectTransform)go.transform;

            rt.SetParent(_uiRoot, worldPositionStays: false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var canvas = go.AddComponent<Canvas>();
            ApplyCanvasSettings(canvas, definition);
            
            var scaler = go.AddComponent<CanvasScaler>();
            var template = _uiRoot.GetComponentInParent<CanvasScaler>();
            if (template != null)
            {
                scaler.uiScaleMode            = template.uiScaleMode;
                scaler.referenceResolution    = template.referenceResolution;
                scaler.matchWidthOrHeight     = template.matchWidthOrHeight;
                scaler.screenMatchMode        = template.screenMatchMode;
                scaler.referencePixelsPerUnit = template.referencePixelsPerUnit;
            }
            else
            {
                scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.screenMatchMode    = CanvasScaler.ScreenMatchMode.Expand;
                scaler.referenceResolution = new Vector2(definition.ResolutionWidth, definition.ResolutionHeight);
                scaler.matchWidthOrHeight  = 0.5f;
            }

            go.AddComponent<GraphicRaycaster>();
            return rt;
        }
        
        private static void ApplyCanvasSettings(Canvas canvas, MvxEngineLayerDefinition definition)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = definition.SortingOrder;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1;
            canvas.vertexColorAlwaysGammaSpace = true;
        }

    }
}
