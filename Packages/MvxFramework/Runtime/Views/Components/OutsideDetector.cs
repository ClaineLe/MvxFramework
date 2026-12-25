using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MvxFramework.Runtime.Views.Components
{
    #nullable enable
    public sealed class OutsideDetector : MonoBehaviour
    {
        private readonly List<RaycastResult> _hits = new();

        public Action<List<RaycastResult>>? IsCardSlotHit;

        private EventSystem? _eventSystem;
        private void Awake()
        {
            _eventSystem = EventSystem.current;
        }

        private void Update()
        {
            if (!TryGetPointerDown(out var pointerPosition))
                return;

            if (_eventSystem == null)
                return;

            var pointer = new PointerEventData(_eventSystem)
            {
                position = pointerPosition
            };

            _hits.Clear();
            _eventSystem.RaycastAll(pointer, _hits);
            IsCardSlotHit?.Invoke(_hits);
        }

        private static bool TryGetPointerDown(out Vector2 position)
        {
            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }

            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase != TouchPhase.Began)
                        continue;

                    position = touch.position;
                    return true;
                }
            }

            position = default;
            return false;
        }
    }
}