using UnityEngine;
using UnityEngine.UIElements;

namespace ShroomDefense.UI
{
    public class TooltipManager : MonoBehaviour
    {
        [SerializeField] private TooltipView _tooltipPrefab;

        private TooltipView _tooltip;
        private Object _currentOwner;
        private PanelSettings _runtimeTooltipPanelSettings;

        private void Awake()
        {
            if (_tooltipPrefab == null)
            {
                Debug.LogError("A tooltip prefab is required by the tooltip manager.", this);
                return;
            }

            _tooltip = Instantiate(_tooltipPrefab);
            _tooltip.Hide();
            if (_runtimeTooltipPanelSettings != null)
            {
                _tooltip.ConfigurePanelSettings(_runtimeTooltipPanelSettings);
            }
        }

        public void ConfigurePanelSettings(PanelSettings panelSettings)
        {
            if (panelSettings == null)
            {
                throw new System.ArgumentNullException(nameof(panelSettings));
            }
            if (_runtimeTooltipPanelSettings != null)
            {
                Destroy(_runtimeTooltipPanelSettings);
            }

            _runtimeTooltipPanelSettings = Instantiate(panelSettings);
            _runtimeTooltipPanelSettings.name = $"{panelSettings.name} Tooltip";
            _runtimeTooltipPanelSettings.sortingOrder = panelSettings.sortingOrder + 1;
            if (_tooltip != null)
            {
                _tooltip.ConfigurePanelSettings(_runtimeTooltipPanelSettings);
            }
        }

        public void Show(Object owner, string title, string description, Transform reference)
        {
            if (owner == null)
            {
                Debug.LogError("A tooltip owner is required to show a tooltip.", this);
                return;
            }

            if (_tooltip == null)
            {
                return;
            }

            _currentOwner = owner;
            _tooltip.Show(title, description, reference);
        }

        public void Hide(Object owner)
        {
            if (_currentOwner != owner)
            {
                return;
            }

            _currentOwner = null;
            _tooltip?.Hide();
        }

        private void OnDestroy()
        {
            if (_tooltip != null)
            {
                Destroy(_tooltip.gameObject);
            }
            if (_runtimeTooltipPanelSettings != null)
            {
                Destroy(_runtimeTooltipPanelSettings);
            }
        }
    }
}
