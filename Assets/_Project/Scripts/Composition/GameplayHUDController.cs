using System;
using ShroomDefense.Gameplay;
using ShroomDefense.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShroomDefense.Composition
{
    public class GameplayHUDController : MonoBehaviour
    {
        private PlayerController _playerController;
        private TooltipManager _tooltipManager;
        private Transform _hudTransform;
        private PanelRenderer _hudRenderer;
        private Button _toolButton;

        public static GameplayHUDController Create(
            Transform parent,
            VisualTreeAsset hudAsset,
            PanelSettings panelSettings,
            PlayerController playerController,
            TurnManager turnManager,
            WaveController waveController,
            TooltipManager tooltipManager)
        {
            if (parent == null) throw new ArgumentNullException(nameof(parent));
            if (hudAsset == null) throw new ArgumentNullException(nameof(hudAsset));
            if (panelSettings == null) throw new ArgumentNullException(nameof(panelSettings));
            if (playerController == null) throw new ArgumentNullException(nameof(playerController));
            if (turnManager == null) throw new ArgumentNullException(nameof(turnManager));
            if (waveController == null) throw new ArgumentNullException(nameof(waveController));
            if (tooltipManager == null) throw new ArgumentNullException(nameof(tooltipManager));

            var hudObject = new GameObject("Gameplay HUD");
            hudObject.SetActive(false);
            hudObject.transform.SetParent(parent, false);

            GameplayHUDController controller = hudObject.AddComponent<GameplayHUDController>();
            controller.Initialize(hudAsset, panelSettings, playerController, turnManager, waveController, tooltipManager);
            hudObject.SetActive(true);
            return controller;
        }

        private void Initialize(
            VisualTreeAsset hudAsset,
            PanelSettings panelSettings,
            PlayerController playerController,
            TurnManager turnManager,
            WaveController waveController,
            TooltipManager tooltipManager)
        {
            _playerController = playerController;
            _tooltipManager = tooltipManager;
            _hudTransform = transform;
            _tooltipManager.ConfigurePanelSettings(panelSettings);

            _hudRenderer = gameObject.AddComponent<PanelRenderer>();
            _hudRenderer.panelSettings = panelSettings;
            _hudRenderer.visualTreeAsset = hudAsset;

            var hudView = gameObject.AddComponent<GameplayHUDView>();
            hudView.Initialize(playerController, turnManager, waveController, _hudRenderer);
            _hudRenderer.RegisterUIReloadCallback(OnHUDUIReload);
        }

        private void OnHUDUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
        {
            if (rootElement == null || rootElement.childCount == 0)
            {
                return;
            }

            Button toolButton = rootElement.Q<Button>("toolButton");
            if (toolButton == null)
            {
                throw new InvalidOperationException("Gameplay HUD is missing the required 'toolButton' element.");
            }

            if (_toolButton == toolButton)
            {
                return;
            }

            if (_toolButton != null)
            {
                _toolButton.UnregisterCallback<PointerEnterEvent>(OnToolPointerEnter, TrickleDown.TrickleDown);
                _toolButton.UnregisterCallback<PointerLeaveEvent>(OnToolPointerLeave, TrickleDown.TrickleDown);
            }

            _toolButton = toolButton;
            _toolButton.RegisterCallback<PointerEnterEvent>(OnToolPointerEnter, TrickleDown.TrickleDown);
            _toolButton.RegisterCallback<PointerLeaveEvent>(OnToolPointerLeave, TrickleDown.TrickleDown);
        }

        private void OnToolPointerEnter(PointerEnterEvent evt)
        {
            HeroTool tool = _playerController.CurrentTool;
            if (tool == null)
            {
                _tooltipManager.Hide(this);
                return;
            }

            string toolName = string.IsNullOrWhiteSpace(tool.ToolName) ? tool.name : tool.ToolName;
            _tooltipManager.Show(this, toolName, tool.Description, _hudTransform);
        }

        private void OnToolPointerLeave(PointerLeaveEvent evt)
        {
            _tooltipManager.Hide(this);
        }

        private void OnDestroy()
        {
            if (_hudRenderer != null)
            {
                _hudRenderer.UnregisterUIReloadCallback(OnHUDUIReload);
            }

            if (_toolButton != null)
            {
                _toolButton.UnregisterCallback<PointerEnterEvent>(OnToolPointerEnter, TrickleDown.TrickleDown);
                _toolButton.UnregisterCallback<PointerLeaveEvent>(OnToolPointerLeave, TrickleDown.TrickleDown);
            }

            _tooltipManager?.Hide(this);
        }
    }
}
