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
            builder.Register<StatisticsServer>(Lifetime.Singleton);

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
            GameplayHUDController.Create(
                transform,
                _gameplayHudAsset,
                _panelSettings,
                _playerController,
                _turnManager,
                _waveController,
                _tooltipManager);
        }
    }
}
