using System;
using NaughtyAttributes;
using ShroomDefense.Gameplay;
using ShroomDefense.UI;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace ShroomDefense.Composition
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] [Required] private BattleMap _map;
        [SerializeField][Required] private TurnManager _turnManager;
        [SerializeField][Required] private CardFactory _cardFactory;
        [SerializeField][Required] private UnitFactory _unitFactory;
        [SerializeField][Required] private PopupFactory _popupFactory;
        [SerializeField][Required] private PlayerController _playerController;
        [SerializeField][Required] private PlayerUIHandCardsController _playerUIHandCardsController;
        [SerializeField][Required] private WaveController _waveController;
        [SerializeField][Required] private TooltipManager _tooltipManager;
        [SerializeField][Required] private VisualTreeAsset _gameplayHudAsset;
        [SerializeField][Required] private PanelSettings _panelSettings;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_tooltipManager);
            builder.RegisterInstance(_cardFactory);
            builder.RegisterInstance(_unitFactory);
            builder.RegisterInstance(_popupFactory);

            builder.RegisterInstance(_playerController);
            builder.RegisterInstance(_playerUIHandCardsController);
            builder.RegisterInstance(_waveController);

            builder.RegisterInstance(_map);
            builder.RegisterInstance(_turnManager);

            builder.RegisterEntryPoint<GameComposer>(Lifetime.Singleton);
            CreateGameplayHUD();
        }

        private void CreateGameplayHUD()
        {
            if (_gameplayHudAsset == null)
            {
                throw new InvalidOperationException("Gameplay HUD visual tree asset is not assigned.");
            }
            if (_panelSettings == null)
            {
                throw new InvalidOperationException("Gameplay HUD panel settings are not assigned.");
            }

            var hudObject = new GameObject("Gameplay HUD");
            hudObject.SetActive(false);
            hudObject.transform.SetParent(transform, false);

            var document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = _panelSettings;
            document.visualTreeAsset = _gameplayHudAsset;

            var hudView = hudObject.AddComponent<GameplayHUDView>();
            hudView.Initialize(_playerController, _turnManager, _waveController, document);
            hudObject.SetActive(true);
        }
    }
}
