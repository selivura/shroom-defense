using ShroomDefense.Gameplay;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer;

namespace ShroomDefense.UI
{
    public class CardView : MonoBehaviour
    {
        private PanelRenderer _panelRenderer;
        private Renderer _renderer;
        private HandCardDraggable _draggable;
        private TooltipManager _tooltipManager;
        [SerializeField] private CardViewModel _vm;

        [Inject]
        public void Construct(TooltipManager tooltipManager)
        {
            _tooltipManager = tooltipManager;
        }

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            _renderer = GetComponent<Renderer>();
            _draggable = GetComponentInParent<HandCardDraggable>();
        }

        private void OnEnable()
        {
            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            _tooltipManager?.Hide(this);
        }

        private void Update()
        {
            if (_vm == null || _tooltipManager == null || _renderer == null || Mouse.current == null ||
                (_draggable != null && _draggable.IsDragging))
            {
                _tooltipManager?.Hide(this);
                return;
            }

            if (IsPointerOverCard(Mouse.current.position.ReadValue()))
            {
                _tooltipManager.Show(this, _vm.TooltipTitle, _vm.TooltipDescription, transform);
            }
            else
            {
                _tooltipManager.Hide(this);
            }
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            if (rootElement == null || _vm == null) return;

            rootElement.pickingMode = PickingMode.Ignore;
            rootElement.Query<VisualElement>().ForEach(element => element.pickingMode = PickingMode.Ignore);

            var resourceCostLabel = rootElement.Q<Label>("ResourceCost");
            var attackLabel = rootElement.Q<Label>("Attack");
            var healthLabel = rootElement.Q<Label>("Health");
            var spriteImage = rootElement.Q<Image>("Sprite");

            resourceCostLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(CardViewModel.ResourceCost))
            });

            attackLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(CardViewModel.Attack))
            });

            healthLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(CardViewModel.Health))
            });

            spriteImage.SetBinding("source", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(CardViewModel.Sprite))
            });

            resourceCostLabel.dataSource = _vm;
            attackLabel.dataSource = _vm;
            healthLabel.dataSource = _vm;
            spriteImage.dataSource = _vm;
        }

        private bool IsPointerOverCard(Vector2 pointerPosition)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return false;
            }

            Bounds bounds = _renderer.bounds;
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;
            float minDepth = float.PositiveInfinity;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 worldCorner = new Vector3(
                    (corner & 1) == 0 ? min.x : max.x,
                    (corner & 2) == 0 ? min.y : max.y,
                    (corner & 4) == 0 ? min.z : max.z);
                Vector3 screenCorner = camera.WorldToScreenPoint(worldCorner);
                minX = Mathf.Min(minX, screenCorner.x);
                maxX = Mathf.Max(maxX, screenCorner.x);
                minY = Mathf.Min(minY, screenCorner.y);
                maxY = Mathf.Max(maxY, screenCorner.y);
                minDepth = Mathf.Min(minDepth, screenCorner.z);
            }

            return minDepth > 0f && pointerPosition.x >= minX && pointerPosition.x <= maxX &&
                   pointerPosition.y >= minY && pointerPosition.y <= maxY;
        }
    }
}
