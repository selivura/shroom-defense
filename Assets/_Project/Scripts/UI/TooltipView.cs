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
        private VisualElement _rootElement;
        private VisualElement _tooltipElement;
        private Label _titleLabel;
        private Label _descriptionLabel;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private bool _isVisible;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            if (_panelRenderer == null)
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

        public void ConfigurePanelSettings(PanelSettings panelSettings)
        {
            if (panelSettings == null)
            {
                throw new System.ArgumentNullException(nameof(panelSettings));
            }
            if (_panelRenderer == null)
            {
                throw new System.InvalidOperationException("Tooltip requires a PanelRenderer.");
            }

            _panelRenderer.panelSettings = panelSettings;
            _panelRenderer.sortingOrder = Mathf.CeilToInt(panelSettings.sortingOrder);
        }

        public void Show(string title, string description, Transform reference)
        {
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
            _tooltipElement = rootElement.Q<VisualElement>("Background");
            _titleLabel = rootElement.Q<Label>("Title");
            _descriptionLabel = rootElement.Q<Label>("Description");
            if (_tooltipElement == null || _titleLabel == null || _descriptionLabel == null)
            {
                Debug.LogError("Tooltip UXML must contain Background, Title, and Description elements.", this);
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
            if (_tooltipElement != null)
            {
                _tooltipElement.style.display = _isVisible ? DisplayStyle.Flex : DisplayStyle.None;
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
            if (Mouse.current == null || _tooltipElement == null || _rootElement?.panel == null)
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

            IPanel panel = _rootElement.panel;
            Rect parentBounds = _rootElement.contentRect;
            Vector2 safeTopLeft = ScreenToPanel(panel, new Vector2(screenBounds.xMin, screenBounds.yMax));
            Vector2 safeBottomRight = ScreenToPanel(panel, new Vector2(screenBounds.xMax, screenBounds.yMin));
            float minX = Mathf.Max(parentBounds.xMin, Mathf.Min(safeTopLeft.x, safeBottomRight.x));
            float maxX = Mathf.Min(parentBounds.xMax, Mathf.Max(safeTopLeft.x, safeBottomRight.x));
            float minY = Mathf.Max(parentBounds.yMin, Mathf.Min(safeTopLeft.y, safeBottomRight.y));
            float maxY = Mathf.Min(parentBounds.yMax, Mathf.Max(safeTopLeft.y, safeBottomRight.y));

            Vector2 pointerScreen = Mouse.current.position.ReadValue();
            Vector2 pointerPanel = ScreenToPanel(panel, pointerScreen);
            float cursorGap = _cursorOffset * (Screen.height / 1080f);
            Vector2 gapX = ScreenToPanel(panel, pointerScreen + Vector2.right * cursorGap) - pointerPanel;
            Vector2 gapY = ScreenToPanel(panel, pointerScreen + Vector2.up * cursorGap) - pointerPanel;
            float gapPanelX = Mathf.Abs(gapX.x);
            float gapPanelY = Mathf.Abs(gapY.y);
            Vector2 marginPositionX = ScreenToPanel(panel, pointerScreen + Vector2.right * _screenMargin);
            Vector2 marginPositionY = ScreenToPanel(panel, pointerScreen + Vector2.up * _screenMargin);
            float marginX = Mathf.Abs(marginPositionX.x - pointerPanel.x);
            float marginY = Mathf.Abs(marginPositionY.y - pointerPanel.y);
            float width = _tooltipElement.layout.width;
            float height = _tooltipElement.layout.height;
            if (width <= 0f || height <= 0f)
            {
                return;
            }

            float left = pointerPanel.x + gapPanelX;
            float top = pointerPanel.y - gapPanelY - height;
            if (left + width + marginX > maxX)
            {
                left = pointerPanel.x - gapPanelX - width;
            }
            if (top < minY + marginY)
            {
                top = pointerPanel.y + gapPanelY;
            }

            float minLeft = minX + marginX;
            float maxLeft = maxX - marginX - width;
            float minTop = minY + marginY;
            float maxTop = maxY - marginY - height;
            left = minLeft > maxLeft ? (minX + maxX - width) * 0.5f : Mathf.Clamp(left, minLeft, maxLeft);
            top = minTop > maxTop ? (minY + maxY - height) * 0.5f : Mathf.Clamp(top, minTop, maxTop);
            _tooltipElement.style.left = left;
            _tooltipElement.style.top = top;
        }

        private static Vector2 ScreenToPanel(IPanel panel, Vector2 screenPosition)
        {
            screenPosition.y = Screen.height - screenPosition.y;
            return RuntimePanelUtils.ScreenToPanel(panel, screenPosition);
        }
    }
}