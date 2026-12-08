using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace ShroomDefense.Gameplay
{
    public class GameplayHUDView : MonoBehaviour
    {
        private const int ManaIconLimit = 8;

        private PlayerController _playerController;
        private TurnManager _turnManager;
        private WaveController _waveController;
        private PanelRenderer _panelRenderer;
        private bool _isBound;

        private Button _toolButton;
        private Button _endTurnButton;
        private Label _turnLabel;
        private Label _toolCost;
        private Image _toolImage;
        private Label _manaCount;
        private Label _wavesLeft;
        private Label _deckCount;
        private ProgressBar _healthBar;
        private VisualElement _manaIcons;
        private VisualElement _waveIcons;
        private VisualElement _outcomeOverlay;
        private Label _outcomeLabel;
        private Button _nextLevelButton;
        private Button _quitGameButton;
        private Button _retryButton;
        private Button _mainMenuButton;
        private bool _isOutcomeShown;
        private bool _isTransitioning;
        private VisualElement[] _manaIconElements;
        private VisualElement[] _waveIconElements;

        private int _lastMana = int.MinValue;
        private int _lastHealth = int.MinValue;
        private int _lastMaxHealth = int.MinValue;
        private int _lastDeckCount = int.MinValue;
        private int _lastWaveIndex = int.MinValue;
        private int _lastWaveCount = int.MinValue;
        private int _lastTurn = int.MinValue;
        private int _lastToolCost = int.MinValue;
        private Sprite _lastToolIcon;

        public void Initialize(PlayerController playerController, TurnManager turnManager, WaveController waveController, PanelRenderer panelRenderer)
        {
            _playerController = playerController != null ? playerController : throw new ArgumentNullException(nameof(playerController));
            _turnManager = turnManager != null ? turnManager : throw new ArgumentNullException(nameof(turnManager));
            _waveController = waveController != null ? waveController : throw new ArgumentNullException(nameof(waveController));
            _panelRenderer = panelRenderer != null ? panelRenderer : throw new ArgumentNullException(nameof(panelRenderer));
        }

        private void OnEnable()
        {
            if (_panelRenderer == null)
            {
                throw new InvalidOperationException("Gameplay HUD was enabled before it was initialized.");
            }

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            _turnManager.OnTurnChanged.AddListener(OnTurnChanged);
            _waveController.LevelCompleted += OnLevelCompleted;
            _playerController.OnDefeated += OnPlayerDefeated;
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }
            if (_toolButton != null)
            {
                _toolButton.clicked -= OnToolButtonClicked;
            }
            if (_endTurnButton != null)
            {
                _endTurnButton.clicked -= OnEndTurnButtonClicked;
            }
            if (_turnManager != null && _turnManager.OnTurnChanged != null)
            {
                _turnManager.OnTurnChanged.RemoveListener(OnTurnChanged);
            }
            if (_waveController != null)
            {
                _waveController.LevelCompleted -= OnLevelCompleted;
            }
            if (_playerController != null)
            {
                _playerController.OnDefeated -= OnPlayerDefeated;
            }

            UnbindOutcomeButtons();
            _isBound = false;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (root == null || root.childCount == 0)
            {
                return;
            }

            if (_toolButton != null)
            {
                _toolButton.clicked -= OnToolButtonClicked;
            }
            if (_endTurnButton != null)
            {
                _endTurnButton.clicked -= OnEndTurnButtonClicked;
            }
            UnbindOutcomeButtons();

            _toolButton = RequireElement<Button>(root, "toolButton");
            _endTurnButton = RequireElement<Button>(root, "endTurnButton");
            _turnLabel = RequireElement<Label>(root, "turnLabel");
            _toolCost = RequireElement<Label>(root, "toolCost");
            _toolImage = RequireElement<Image>(root, "toolImage");
            _toolImage.scaleMode = ScaleMode.ScaleToFit;
            _manaCount = RequireElement<Label>(root, "manaCount");
            _wavesLeft = RequireElement<Label>(root, "wavesLeft");
            _deckCount = RequireElement<Label>(root, "deckCount");
            _healthBar = RequireElement<ProgressBar>(root, "healthBar");
            _manaIcons = RequireElement<VisualElement>(root, "manaIcons");
            _waveIcons = RequireElement<VisualElement>(root, "waveIcons");
            _outcomeOverlay = RequireElement<VisualElement>(root, "outcomeOverlay");
            _outcomeLabel = RequireElement<Label>(root, "outcomeLabel");
            _nextLevelButton = RequireElement<Button>(root, "nextLevelButton");
            _quitGameButton = RequireElement<Button>(root, "quitGameButton");
            _retryButton = RequireElement<Button>(root, "retryButton");
            _mainMenuButton = RequireElement<Button>(root, "mainMenuButton");

            _toolButton.clicked += OnToolButtonClicked;
            _endTurnButton.clicked += OnEndTurnButtonClicked;
            _nextLevelButton.clicked += OnNextLevelClicked;
            _quitGameButton.clicked += OnQuitGameClicked;
            _retryButton.clicked += OnRetryClicked;
            _mainMenuButton.clicked += OnMainMenuClicked;
            _outcomeOverlay.style.display = DisplayStyle.None;
            _isOutcomeShown = false;
            _isTransitioning = false;
            BuildManaIcons();
            BuildWaveIcons();
            ResetCachedValues();
            _isBound = true;
            Refresh();
            if (_waveController.IsCompleted)
            {
                OnLevelCompleted();
            }
            else if (_playerController.IsDefeated)
            {
                OnPlayerDefeated();
            }
        }

        private void OnTurnChanged(TurnType turn)
        {
            if (_isBound)
            {
                RefreshTurn(turn);
            }
        }

        private void Update()
        {
            if (_isBound)
            {
                Refresh();
            }
        }

        private void OnToolButtonClicked()
        {
            _playerController.UseTool();
        }

        private void OnEndTurnButtonClicked()
        {
            _playerController.EndTurn();
        }

        private void OnLevelCompleted()
        {
            bool isFinalLevel = _waveController.IsFinalLevel;
            ShowOutcome(isFinalLevel ? "GAME COMPLETE" : "VICTORY", true, isFinalLevel);
        }

        private void OnPlayerDefeated()
        {
            ShowOutcome("DEFEAT", false, false);
        }

        private void ShowOutcome(string title, bool isVictory, bool isFinalLevel)
        {
            if (_isOutcomeShown || !_isBound)
            {
                return;
            }

            _isOutcomeShown = true;
            _turnManager.StopGame();
            _outcomeLabel.text = title;
            _nextLevelButton.style.display = isVictory && !isFinalLevel ? DisplayStyle.Flex : DisplayStyle.None;
            _quitGameButton.style.display = isVictory && !isFinalLevel ? DisplayStyle.Flex : DisplayStyle.None;
            _retryButton.style.display = isVictory ? DisplayStyle.None : DisplayStyle.Flex;
            _mainMenuButton.style.display = !isVictory || isFinalLevel ? DisplayStyle.Flex : DisplayStyle.None;
            _outcomeOverlay.style.display = DisplayStyle.Flex;
        }

        private void OnNextLevelClicked()
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                LoadDeckBuildAsync().Forget();
            }
        }

        private void OnQuitGameClicked()
        {
            Application.Quit();
        }

        private void OnRetryClicked()
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                ReloadGameplayAsync().Forget();
            }
        }

        private void OnMainMenuClicked()
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                _waveController.ResetRunProgress();
                ReturnToMainMenuAsync().Forget();
            }
        }

        private async UniTask LoadDeckBuildAsync()
        {
            await SceneManager.LoadSceneAsync("DeckBuild", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync(gameObject.scene).ToUniTask();
        }

        private async UniTask ReloadGameplayAsync()
        {
            await SceneManager.LoadSceneAsync("Gameplay", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync(gameObject.scene).ToUniTask();
        }

        private async UniTask ReturnToMainMenuAsync()
        {
            await SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync(gameObject.scene).ToUniTask();
        }

        private void UnbindOutcomeButtons()
        {
            if (_nextLevelButton != null)
            {
                _nextLevelButton.clicked -= OnNextLevelClicked;
                _nextLevelButton = null;
            }
            if (_quitGameButton != null)
            {
                _quitGameButton.clicked -= OnQuitGameClicked;
                _quitGameButton = null;
            }
            if (_retryButton != null)
            {
                _retryButton.clicked -= OnRetryClicked;
                _retryButton = null;
            }
            if (_mainMenuButton != null)
            {
                _mainMenuButton.clicked -= OnMainMenuClicked;
                _mainMenuButton = null;
            }
        }

        private void BuildManaIcons()
        {
            _manaIcons.Clear();
            _manaIconElements = Array.Empty<VisualElement>();
            _lastMana = int.MinValue;
        }

        private void BuildWaveIcons()
        {
            _waveIcons.Clear();
            int waveCount = _waveController.LevelData.Waves.Count;
            _waveIconElements = new VisualElement[waveCount];
            for (int i = 0; i < waveCount; i++)
            {
                var icon = new VisualElement();
                icon.AddToClassList("wave-icon");
                _waveIcons.Add(icon);
                _waveIconElements[i] = icon;
            }
        }

        private void ResetCachedValues()
        {
            _lastMana = int.MinValue;
            _lastHealth = int.MinValue;
            _lastMaxHealth = int.MinValue;
            _lastDeckCount = int.MinValue;
            _lastWaveIndex = int.MinValue;
            _lastWaveCount = int.MinValue;
            _lastTurn = int.MinValue;
            _lastToolCost = int.MinValue;
            _lastToolIcon = null;
        }

        private void Refresh()
        {
            RefreshTurn();
            RefreshHealth();
            RefreshMana();
            RefreshTool();
            RefreshWaves();
            RefreshDeckCount();
        }

        private void RefreshTurn()
        {
            RefreshTurn(_turnManager.CurrentTurn);
        }

        private void RefreshTurn(TurnType currentTurn)
        {
            int turn = (int)currentTurn;
            if (turn == _lastTurn)
            {
                return;
            }

            switch (currentTurn)
            {
                case TurnType.PlayerAdvance:
                    _turnLabel.text = "PLAYER TURN";
                    break;
                case TurnType.PlayerExecute:
                    _turnLabel.text = "PLAYER EXECUTE";
                    break;
                case TurnType.EnemyAdvance:
                    _turnLabel.text = "ENEMY TURN";
                    break;
                case TurnType.EnemyExecute:
                    _turnLabel.text = "ENEMY EXECUTE";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currentTurn), currentTurn, "Unknown turn type.");
            }

            _endTurnButton.SetEnabled(currentTurn == TurnType.PlayerAdvance);
            _lastTurn = turn;
        }

        private void RefreshHealth()
        {
            int currentHealth = _playerController.CurrentHP;
            int maxHealth = _playerController.MaxHP;
            if (currentHealth == _lastHealth && maxHealth == _lastMaxHealth)
            {
                return;
            }

            _healthBar.highValue = Mathf.Max(1, maxHealth);
            _healthBar.value = Mathf.Clamp(currentHealth, 0, Mathf.Max(1, maxHealth));
            _healthBar.title = $"HEALTH  {currentHealth}/{maxHealth}";
            _lastHealth = currentHealth;
            _lastMaxHealth = maxHealth;
        }

        private void RefreshMana()
        {
            int mana = _playerController.CurrentMana;
            if (mana == _lastMana)
            {
                return;
            }

            int visibleMana = Mathf.Clamp(mana, 0, ManaIconLimit);
            if (_manaIconElements.Length != visibleMana)
            {
                _manaIcons.Clear();
                _manaIconElements = new VisualElement[visibleMana];
                for (int i = 0; i < visibleMana; i++)
                {
                    var icon = new VisualElement();
                    icon.AddToClassList("mana-icon");
                    _manaIcons.Add(icon);
                    _manaIconElements[i] = icon;
                }
            }

            _manaCount.text = mana > ManaIconLimit ? mana.ToString() : string.Empty;
            _manaCount.EnableInClassList("visible", mana > ManaIconLimit);
            _manaIcons.EnableInClassList("mana-overflow", mana > ManaIconLimit);
            _lastMana = mana;
        }

        private void RefreshTool()
        {
            HeroTool tool = _playerController.CurrentTool;
            Sprite icon = tool != null ? tool.Icon : null;
            int cost = tool != null ? tool.ManaCost : 0;
            if (cost != _lastToolCost || icon != _lastToolIcon)
            {
                _toolCost.text = tool != null ? cost.ToString() : string.Empty;
                _toolImage.sprite = icon;
                _toolImage.EnableInClassList("visible", icon != null);
                _lastToolCost = cost;
                _lastToolIcon = icon;
            }

            bool canUseTool = tool != null && _turnManager.CurrentTurn == TurnType.PlayerAdvance && _playerController.CurrentMana >= cost;
            _toolButton.SetEnabled(canUseTool);
        }

        private void RefreshWaves()
        {
            int currentWaveIndex = _waveController.CurrentWaveIndex;
            int waveCount = _waveIconElements.Length;
            if (currentWaveIndex == _lastWaveIndex && waveCount == _lastWaveCount)
            {
                return;
            }

            int wavesCleared = Mathf.Clamp(currentWaveIndex, 0, waveCount);
            for (int i = 0; i < waveCount; i++)
            {
                _waveIconElements[i].EnableInClassList("cleared", i < wavesCleared);
            }

            _wavesLeft.text = $"{waveCount - wavesCleared} LEFT";
            _lastWaveIndex = currentWaveIndex;
            _lastWaveCount = waveCount;
        }

        private void RefreshDeckCount()
        {
            int cardsLeft = _playerController.CardsRemainingInDeck;
            if (cardsLeft == _lastDeckCount)
            {
                return;
            }

            _deckCount.text = cardsLeft.ToString();
            _lastDeckCount = cardsLeft;
        }
        private static T RequireElement<T>(VisualElement root, string elementName) where T : VisualElement
        {
            T element = root.Q<T>(elementName);
            if (element == null)
            {
                throw new InvalidOperationException($"Gameplay HUD is missing the required '{elementName}' element.");
            }

            return element;
        }
    }
}
