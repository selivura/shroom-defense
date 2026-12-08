using NaughtyAttributes;
using ShroomDefense.Gameplay;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer;

namespace ShroomDefense.UI
{
    public class UnitHUDView : MonoBehaviour
    {
        [SerializeField][Required]private UnitViewModel _unitVM;
        private PanelRenderer _panelRenderer;
        private Unit _unit;
        private Renderer _unitRenderer;
        private TooltipManager _tooltipManager;

        [Inject]
        public void Construct(TooltipManager tooltipManager)
        {
            _tooltipManager = tooltipManager;
        }

        private void Awake()
        {
            _unit = GetComponentInParent<Unit>();
            _unitRenderer = _unit != null ? _unit.GetComponentInChildren<Renderer>() : null;
            _panelRenderer = GetComponentInChildren<PanelRenderer>();
            if(_panelRenderer == null)
            {
                throw new System.NullReferenceException("PanelRenderer not found in UnitHUDView or its children.");
            }
        }

        private void OnEnable()
        {
            _panelRenderer.RegisterUIReloadCallback(OnUIReolad);
        }
        private void OnDisable()
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReolad);
            _tooltipManager?.Hide(this);
        }

        private void Update()
        {
            if (_unit == null || _unitRenderer == null || _unit.MechanicDescription == null ||
                string.IsNullOrWhiteSpace(_unit.MechanicDescription.Description) ||
                _tooltipManager == null || Mouse.current == null || !IsPointerOverUnit(Mouse.current.position.ReadValue()))
            {
                _tooltipManager?.Hide(this);
                return;
            }

            string unitName = _unit.name.Replace("(Clone)", string.Empty).Trim();
            _tooltipManager.Show(this, unitName, _unit.MechanicDescription.Description, transform);
        }

        private bool IsPointerOverUnit(Vector2 pointerPosition)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return false;
            }

            Bounds bounds = _unitRenderer.bounds;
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

        private void OnUIReolad(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            var healthLabel = rootElement.Q<Label>("Health");
            healthLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(UnitViewModel.Health)),
                updateTrigger = BindingUpdateTrigger.EveryUpdate
            });
            healthLabel.dataSource = _unitVM;

            var damageLabel = rootElement.Q<Label>("Damage");
            damageLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(UnitViewModel.Damage)),
                updateTrigger = BindingUpdateTrigger.EveryUpdate
            });
            damageLabel.dataSource = _unitVM;
        }
    }
}
