using ShroomDefense.Input;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class PlayerDragNDropController : MonoBehaviour
    {
        private InputService _inputService;

        private IDraggable _currentDraggable;
        private Vector2 _pointerPositionAtPress;
        private bool _pointerPressPending;
        private bool _pointerReleasePending;
        private Vector2 _worldPointerPosition => Camera.main.ScreenToWorldPoint(_inputService.PlayerActionsInput.PointerPosition);

        [Inject]
        public void Construct(InputService inputService)
        {
            _inputService = inputService;
        }

        private void OnEnable()
        {
            _inputService.PlayerActionsInput.OnPointerPressedEvent += OnPointerPressed;
            _inputService.PlayerActionsInput.OnPointerReleaseEvent += OnPointerReleased;
        }

        private void OnDisable()
        {
            _inputService.PlayerActionsInput.OnPointerPressedEvent -= OnPointerPressed;
            _inputService.PlayerActionsInput.OnPointerReleaseEvent -= OnPointerReleased;
        }

        private void Update()
        {
            if (_currentDraggable != null)
            {
                _currentDraggable.UpdateDrag(_worldPointerPosition);
            }
        }

        private void LateUpdate()
        {
            if (_pointerPressPending)
            {
                _pointerPressPending = false;
                if (!IsPointerOverUI(_pointerPositionAtPress))
                {
                    BeginDrag(_pointerPositionAtPress);
                }
            }

            if (_pointerReleasePending)
            {
                _pointerReleasePending = false;
                FinishDrag();
            }
        }

        private void OnPointerPressed()
        {
            _pointerPositionAtPress = _inputService.PlayerActionsInput.PointerPosition;
            _pointerPressPending = true;
        }

        private void BeginDrag(Vector2 screenPosition)
        {
            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
            var colliders = Physics2D.OverlapPointAll(worldPosition);

            foreach (var collider in colliders)
            {
                var draggable = collider.GetComponent<IDraggable>();
                if (draggable != null)
                {
                    _currentDraggable = draggable;
                    draggable.BeginDrag();
                    break;
                }
            }
        }

        private void OnPointerReleased()
        {
            _pointerReleasePending = true;
        }

        private bool IsPointerOverUI(Vector2 screenPosition)
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem != null)
            {
                var pointerEventData = new PointerEventData(currentEventSystem)
                {
                    position = screenPosition
                };
                var raycastResults = new List<RaycastResult>();
                currentEventSystem.RaycastAll(pointerEventData, raycastResults);
                foreach (RaycastResult result in raycastResults)
                {
                    if (result.module is GraphicRaycaster)
                    {
                        return true;
                    }
                }
            }

            foreach (UIDocument document in FindObjectsByType<UIDocument>())
            {
                if (IsPointerOverPanel(document.rootVisualElement, screenPosition))
                {
                    return true;
                }
            }

            foreach (PanelRenderer renderer in FindObjectsByType<PanelRenderer>())
            {
                VisualElement root = null;
                PanelRenderer.VersionedUIReloadCallback callback = (panelRenderer, rootElement, version) => root = rootElement;
                renderer.RegisterUIReloadCallback(callback);
                renderer.UnregisterUIReloadCallback(callback);
                if (IsPointerOverPanel(root, screenPosition))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPointerOverPanel(VisualElement root, Vector2 screenPosition)
        {
            IPanel panel = root != null ? root.panel : null;
            if (panel == null)
            {
                return false;
            }

            Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(panel, screenPosition);
            VisualElement pickedElement = panel.Pick(panelPosition);
            return pickedElement != null && pickedElement.pickingMode != PickingMode.Ignore;
        }

        private void FinishDrag()
        {
            if (_currentDraggable == null)
            {
                return;
            }

            _currentDraggable.UpdateDrag(_worldPointerPosition);
            _currentDraggable.FinishDrag();
            _currentDraggable = null;
        }
    }
}
