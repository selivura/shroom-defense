using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShroomDefense.Gameplay
{
    public class GameplayHUDView : MonoBehaviour
    {
        private const int ManaIconLimit = 8;

        private PlayerController _playerController;
        private TurnManager _turnManager;
        private WaveController _waveController;
        private UIDocument _document;

        private Button _toolButton;
        private Button _endTurnButton;
        private Label _turnLabel;
        private Label _toolName;
        private Label _toolDescription;
        private Label _toolCost;
        private Image _toolImage;
        private Label _manaCount;
        private Label _wavesLeft;
        private Label _deckCount;
        private ProgressBar _healthBar;
        private VisualElement _manaIcons;
        private VisualElement _waveIcons;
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
        private string _lastToolName;
        private string _lastToolDescription;
        private Sprite _lastToolIcon;

        public void Initialize(PlayerController playerController, TurnManager turnManager, WaveController waveController, UIDocument document)
        {
            _playerController = playerController != null ? playerController : throw new ArgumentNullException(nameof(playerController));
            _turnManager = turnManager != null ? turnManager : throw new ArgumentNullException(nameof(turnManager));
            _waveController = waveController != null ? waveController : throw new ArgumentNullException(nameof(waveController));
            _document = document != null ? document : throw new ArgumentNullException(nameof(document));
        }

        private void OnEnable()
        {
            if (_document == null)
            {
                throw new InvalidOperationException("Gameplay HUD was enabled before it was initialized.");
            }

            VisualElement root = _document.rootVisualElement;
            if (root == null)
            {
                throw new InvalidOperationException("Gameplay HUD document has no root visual element.");
            }

            _toolButton = RequireElement<Button>(root, "toolButton");
            _endTurnButton = RequireElement<Button>(root, "endTurnButton");
            _turnLabel = RequireElement<Label>(root, "turnLabel");
            _toolName = RequireElement<Label>(root, "toolName");
            _toolDescription = RequireElement<Label>(root, "toolDescription");
            _toolCost = RequireElement<Label>(root, "toolCost");
            _toolImage = RequireElement<Image>(root, "toolImage");
            _toolImage.scaleMode = ScaleMode.ScaleToFit;
            _manaCount = RequireElement<Label>(root, "manaCount");
            _wavesLeft = RequireElement<Label>(root, "wavesLeft");
            _deckCount = RequireElement<Label>(root, "deckCount");
            _healthBar = RequireElement<ProgressBar>(root, "healthBar");
            _manaIcons = RequireElement<VisualElement>(root, "manaIcons");
            _waveIcons = RequireElement<VisualElement>(root, "waveIcons");

            _toolButton.clicked += OnToolButtonClicked;
            _endTurnButton.clicked += OnEndTurnButtonClicked;
            _turnManager.OnTurnChanged.AddListener(OnTurnChanged);
            BuildManaIcons();
            BuildWaveIcons();
            Refresh();
        }

        private void OnDisable()
        {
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
        }

        private void OnTurnChanged(TurnType turn)
        {
            RefreshTurn(turn);
        }

        private void Update()
        {
            Refresh();
        }

        private void OnToolButtonClicked()
        {
            _playerController.UseTool();
        }

        private void OnEndTurnButtonClicked()
        {
            _playerController.EndTurn();
        }

        private void BuildManaIcons()
        {
            _manaIcons.Clear();
            _manaIconElements = Array.Empty<VisualElement>();
            _lastMana = int.MinValue;
        }

        private void BuildWaveIcons()
        {
            int waveCount = _waveController.LevelData.Waves.Count;
            _waveIconElements = new VisualElement[waveCount];
            for (int i = 0; i < waveCount; i++)
            {
                var icon = new VisualElement();
                icon.AddToClassList("wave-icon");
                var cap = new VisualElement();
                cap.AddToClassList("wave-cap");
                var stem = new VisualElement();
                stem.AddToClassList("wave-stem");
                icon.Add(cap);
                icon.Add(stem);
                _waveIcons.Add(icon);
                _waveIconElements[i] = icon;
            }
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
            string toolName = tool != null && !string.IsNullOrWhiteSpace(tool.ToolName)
                ? tool.ToolName.ToUpperInvariant()
                : tool != null ? tool.GetType().Name.ToUpperInvariant() : "NO TOOL";
            string description = tool != null ? tool.Description : string.Empty;
            Sprite icon = tool != null ? tool.Icon : null;
            int cost = tool != null ? tool.ManaCost : 0;
            if (toolName != _lastToolName || cost != _lastToolCost || description != _lastToolDescription || icon != _lastToolIcon)
            {
                _toolName.text = toolName;
                _toolDescription.text = description;
                _toolCost.text = tool != null ? cost.ToString() : string.Empty;
                _toolImage.sprite = icon;
                _toolImage.EnableInClassList("visible", icon != null);
                _lastToolName = toolName;
                _lastToolCost = cost;
                _lastToolDescription = description;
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
