#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MvvmCross.Exceptions;
using MvvmCross.UI;
using MvxCross.Views;
using UnityEngine;

namespace MvxFramework.Runtime.Views
{
    [DisallowMultipleComponent]
    public class MvxUnityVisualNode : MonoBehaviour, IMvxVisualNode
    {
        [SerializeField] private VariableArray? variables;

        public MvxVisibility Visibility
        {
            get
            {
                if (!gameObject.activeSelf) 
                    return MvxVisibility.Collapsed;
                return canvasGroup.alpha <= 0f ? MvxVisibility.Hidden : MvxVisibility.Visible;
            }
            set => ApplyVisibility(value);
        }
        
        public static MvxUnityVisualNode EnsureGet(GameObject go)
            => go.TryGetComponent<MvxUnityVisualNode>(out var node) ? node : go.AddComponent<MvxUnityVisualNode>();

        public IMvxVisualNode? Parent
        {
            get
            {
                var parent = transform.parent;
                return parent == null ? null : EnsureGet(parent.gameObject);
            }
        }
        private CanvasGroup? _canvasGroup;
        private CanvasGroup canvasGroup
        {
            get
            {
                if (_canvasGroup == null)
                {
                    if (!TryGetComponent<CanvasGroup>(out var cg))
                        cg = gameObject.AddComponent<CanvasGroup>();
                    _canvasGroup = cg;
                }
                return _canvasGroup;
            }
        }

        private void ApplyVisibility(MvxVisibility visibility)
        {
            switch (visibility)
            {
                case MvxVisibility.Visible:
                {
                    gameObject.SetActive(true);
                    var cg = canvasGroup;
                    cg.alpha = 1f;
                    cg.blocksRaycasts = true;
                    cg.interactable = true;
                    break;
                }
                case MvxVisibility.Hidden:
                {
                    // 占位隐藏：保持激活，CanvasGroup 透明
                    gameObject.SetActive(true);
                    var cg = canvasGroup;
                    cg.alpha = 0f;
                    cg.blocksRaycasts = false;
                    cg.interactable = false;
                    break;
                }
                case MvxVisibility.Collapsed:
                    gameObject.SetActive(false);
                    break;
            }
        }

        private static bool TryInterpret<TComponent>(object? raw, out TComponent? value)
            where TComponent : class
        {
            value = null;

            // 1) 直取命中
            if (raw is TComponent direct)
            {
                value = direct;
                return true;
            }

            // 2) 容错：GameObject / Component → 该 GameObject 上的 MvxUnityVisualNode
            if (!typeof(IMvxVisualNode).IsAssignableFrom(typeof(TComponent)))
                return false;

            var target = raw switch
            {
                GameObject rawGo  => rawGo,
                Component rawComp => rawComp.gameObject,
                _                 => null
            };

            if (target != null && EnsureGet(target) is TComponent node)
            {
                value = node;
                return true;
            }

            return false;
        }

        public (string bindingKey, TComponent component)[]? GetVariables<TComponent>() where TComponent : class
        {
            var all = variables?.Variables;
            if (all is null || all.Count == 0)
                return null;

            List<(string Name, TComponent Value)>? result = null;

            for (var i = 0; i < all.Count; i++)
            {
                var variable = all[i];

                object? raw;
                try
                {
                    raw = variable.GetValue();
                }
                catch
                {
                    continue;                 // 单个变量数据坏了，跳过，不打断整批
                }

                if (TryInterpret(raw, out TComponent? value))
                    (result ??= new List<(string, TComponent)>()).Add((variable.Name, value!));
            }

            return result?.ToArray();
        }

        public void SetNodeName(string nodeName)
        {
            this.gameObject.name = nodeName;
        }

        public TComponent? GetVariable<TComponent>(string? bindingKey) where TComponent : class
        {
            var raw = variables?.Get(bindingKey);
            return TryInterpret(raw, out TComponent? value) ? value : null;
        }

        public void AttachTo(IMvxVisualNode? parent)
        {
            var parentTransform = (parent as MvxUnityVisualNode)?.transform;
            transform.SetParent(parentTransform, worldPositionStays: false);
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
        }

        public void Stretch()
        {
            if (transform is not RectTransform rt)
                throw new MvxException($"{name} 不是 RectTransform，无法铺满父容器");
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public void BringToFront() => transform.SetAsLastSibling();

        public Task AppearAsync() => Task.CompletedTask;

        public Task DisappearAsync() => Task.CompletedTask;

        public void Dispose()
        {
            if (this == null) 
                return;
            Destroy(gameObject);
        }
        
        public IMvxVisualNode Clone()
            => EnsureGet(UnityEngine.Object.Instantiate(gameObject));
    }
}
