using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ShroomDefense.UI
{
    public class TooltipView : MonoBehaviour
    {
        [SerializeField] private float _cursorOffset = 18f;
        [SerializeField] private float _screenMargin = 8f;

        private PanelRenderer _panelRenderer;
        private Renderer _renderer;
        private Vector3 _initialScale;
        private VisualElement _rootElement;
        private Label _titleLabel;
        private Label _descriptionLabel;
        private Camera _camera;
        private float _cameraDepth;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private bool _isVisible;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _renderer = GetComponent<Renderer>();
            _initialScale = transform.localScale;
            if (_panelRenderer == null || _renderer == null)
            {
                Debug.LogError("Tooltip requires a PanelRenderer.", this);
            }
        }

        private void OnEnable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }
        }

        private void LateUpdate()
        {
            if (_isVisible)
            {
                UpdatePosition();
            }
        }

        public void Show(string title, string description, Transform reference)
        {
            if (reference == null)
            {
                Debug.LogError("A reference transform is required to show a tooltip.", this);
                return;
            }

            _camera = Camera.main;
            if (_camera == null)
            {
                Debug.LogError("A MainCamera is required to position the tooltip.", this);
                return;
            }

            _cameraDepth = _camera.WorldToScreenPoint(reference.position).z;
            _title = title ?? string.Empty;
            _description = description ?? string.Empty;
            _isVisible = true;
            UpdateLabels();
            SetRootVisibility();
        }

        public void Hide()
        {
            _isVisible = false;
            SetRootVisibility();
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            _rootElement = rootElement;
            _titleLabel = rootElement.Q<Label>("Title");
            _descriptionLabel = rootElement.Q<Label>("Description");
            if (_titleLabel == null || _descriptionLabel == null)
            {
                Debug.LogError("Tooltip UXML must contain Title and Description labels.", this);
                return;
            }

            rootElement.pickingMode = PickingMode.Ignore;
            rootElement.Query<VisualElement>().ForEach(element => element.pickingMode = PickingMode.Ignore);
            DisableRaycastColliders();
            UpdateLabels();
            SetRootVisibility();
        }

        private void UpdateLabels()
        {
            if (_titleLabel != null)
            {
                _titleLabel.text = _title;
            }

            if (_descriptionLabel != null)
            {
                _descriptionLabel.text = _description;
            }
        }

        private void SetRootVisibility()
        {
            if (_rootElement != null)
            {
                _rootElement.style.display = _isVisible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void DisableRaycastColliders()
        {
            foreach (Collider collider in GetComponents<Collider>())
            {
                collider.enabled = false;
            }

            foreach (Collider2D collider in GetComponents<Collider2D>())
            {
                collider.enabled = false;
            }
        }

        private void UpdatePosition()
        {
            if (_camera == null || _renderer == null || Mouse.current == null)
            {
                return;
            }

            Rect screenBounds = Screen.safeArea;
            if (screenBounds.width <= 0f || screenBounds.height <= 0f)
            {
                screenBounds = new Rect(0f, 0f, Screen.width, Screen.height);
            }

            if (screenBounds.width <= 0f || screenBounds.height <= 0f)
            {
                return;
            }

            float availableWidth = Mathf.Max(1f, screenBounds.width - 2f * _screenMargin);
            float availableHeight = Mathf.Max(1f, screenBounds.height - 2f * _screenMargin);
            transform.localScale = _initialScale;
            Vector2 halfExtents = GetScreenHalfExtents();
            float scaleFactor = 1f;
            if (halfExtents.x > 0f)
            {
                scaleFactor = Mathf.Min(scaleFactor, availableWidth / (2f * halfExtents.x));
            }

            if (halfExtents.y > 0f)
            {
                scaleFactor = Mathf.Min(scaleFactor, availableHeight / (2f * halfExtents.y));
            }

            transform.localScale = _initialScale * Mathf.Clamp01(scaleFactor);
            halfExtents = GetScreenHalfExtents();

            Vector2 pointerPosition = Mouse.current.position.ReadValue();
            float x = pointerPosition.x + _cursorOffset;
            float y = pointerPosition.y + _cursorOffset;

            if (x + halfExtents.x + _screenMargin > screenBounds.xMax)
            {
                x = pointerPosition.x - _cursorOffset;
            }

            if (y + halfExtents.y + _screenMargin > screenBounds.yMax)
            {
                y = pointerPosition.y - _cursorOffset;
            }

            float minPositionX = screenBounds.xMin + halfExtents.x + _screenMargin;
            float maxPositionX = screenBounds.xMax - halfExtents.x - _screenMargin;
            float minPositionY = screenBounds.yMin + halfExtents.y + _screenMargin;
            float maxPositionY = screenBounds.yMax - halfExtents.y - _screenMargin;
            x = minPositionX > maxPositionX ? screenBounds.center.x : Mathf.Clamp(x, minPositionX, maxPositionX);
            y = minPositionY > maxPositionY ? screenBounds.center.y : Mathf.Clamp(y, minPositionY, maxPositionY);

            transform.position = _camera.ScreenToWorldPoint(new Vector3(x, y, _cameraDepth));
        }

        private Vector2 GetScreenHalfExtents()
        {
            Bounds worldBounds = _renderer.bounds;
            Vector3 min = worldBounds.min;
            Vector3 max = worldBounds.max;
            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 worldCorner = new Vector3(
                    (corner & 1) == 0 ? min.x : max.x,
                    (corner & 2) == 0 ? min.y : max.y,
                    (corner & 4) == 0 ? min.z : max.z);
                Vector3 screenCorner = _camera.WorldToScreenPoint(worldCorner);
                minX = Mathf.Min(minX, screenCorner.x);
                maxX = Mathf.Max(maxX, screenCorner.x);
                minY = Mathf.Min(minY, screenCorner.y);
                maxY = Mathf.Max(maxY, screenCorner.y);
            }

            return new Vector2(Mathf.Abs(maxX - minX) * 0.5f, Mathf.Abs(maxY - minY) * 0.5f);
        }
    }
}