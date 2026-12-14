using System;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using ShroomDefense.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VContainer;

namespace ShroomDefense.UI
{
    public class DeckBuildView : MonoBehaviour
    {
        private const float FullCardWidth = 150f;
        private const float FullCardHeight = 210f;
        private const float MiniCardWidth = 44f;
        private const float MiniCardHeight = 62f;

        [SerializeField] [Required] private VisualTreeAsset _cardTemplate;
        [SerializeField] [Required] private PanelSettings _panelSettings;

        private DeckBuilder _deckBuilder;
        private TooltipManager _tooltipManager;
        private DeckbuildResults _results;

        private PanelRenderer _panelRenderer;
        private VisualElement _toolStep;
        private VisualElement _cardStep;
        private VisualElement _toolOptions;
        private Label _deckCounter;
        private VisualElement _offerCards;
        private VisualElement _deckPreview;
        private Button _menuButton;
        private bool _isConfigured;
        private bool _isSubscribed;
        private bool _isTransitioning;

        [Inject]
        public void Construct(DeckBuilder deckBuilder, TooltipManager tooltipManager, DeckbuildResults results)
        {
            _deckBuilder = deckBuilder;
            _tooltipManager = tooltipManager;
            _results = results;
        }

        private void OnEnable()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            if (_panelRenderer == null)
            {
                throw new InvalidOperationException("DeckBuild UI is missing its PanelRenderer.");
            }

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            UnsubscribeFromDeckBuilder();
            HideAllTooltips();
            _isConfigured = false;
            _isTransitioning = false;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (root == null || root.childCount == 0)
            {
                return;
            }

            HideAllTooltips();

            if (_menuButton != null)
            {
                _menuButton.clicked -= OnMenuClicked;
            }

            _toolStep = RequireElement<VisualElement>(root, "toolStep");
            _cardStep = RequireElement<VisualElement>(root, "cardStep");
            _toolOptions = RequireElement<VisualElement>(root, "toolOptions");
            _deckCounter = RequireElement<Label>(root, "deckCounter");
            _offerCards = RequireElement<VisualElement>(root, "offerCards");
            _deckPreview = RequireElement<VisualElement>(root, "deckPreview");
            _menuButton = RequireElement<Button>(root, "menuButton");

            if (!_isConfigured)
            {
                _isConfigured = true;
                _tooltipManager.ConfigurePanelSettings(_panelSettings);
            }

            _menuButton.clicked += OnMenuClicked;
            SubscribeToDeckBuilder();
            RenderCurrentState();
        }

        private void SubscribeToDeckBuilder()
        {
            if (_isSubscribed)
            {
                return;
            }

            _deckBuilder.OnSessionStarted += OnSessionStarted;
            _deckBuilder.OnToolSelected += OnToolSelected;
            _deckBuilder.OnCardSelected += OnCardSelected;
            _deckBuilder.OnSessionFinished += OnSessionFinished;
            _isSubscribed = true;
        }

        private void UnsubscribeFromDeckBuilder()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _deckBuilder.OnSessionStarted -= OnSessionStarted;
            _deckBuilder.OnToolSelected -= OnToolSelected;
            _deckBuilder.OnCardSelected -= OnCardSelected;
            _deckBuilder.OnSessionFinished -= OnSessionFinished;
            _isSubscribed = false;
        }

        private void OnSessionStarted()
        {
            RenderCurrentState();
        }

        private void OnToolSelected()
        {
            RenderCurrentState();
        }

        private void OnCardSelected(Card card)
        {
            if (_deckBuilder.CurrentPhase != DraftPhase.CardDrafting)
            {
                return;
            }

            RenderCardStep();
        }

        private void OnSessionFinished(DraftOutcome outcome)
        {
            HideAllTooltips();
        }

        private void RenderCurrentState()
        {
            if (_toolStep == null || _cardStep == null)
            {
                return;
            }

            switch (_deckBuilder.CurrentPhase)
            {
                case DraftPhase.ToolSelection:
                    SetToolStepVisible(true);
                    RenderToolOptions();
                    break;
                case DraftPhase.CardDrafting:
                    SetToolStepVisible(false);
                    RenderCardStep();
                    break;
            }
        }

        private void SetToolStepVisible(bool visible)
        {
            if (visible)
            {
                _toolStep.RemoveFromClassList("step-hidden");
                _cardStep.AddToClassList("step-hidden");
            }
            else
            {
                _toolStep.AddToClassList("step-hidden");
                _cardStep.RemoveFromClassList("step-hidden");
            }
        }

        private void RenderToolOptions()
        {
            _toolOptions.Clear();

            foreach (HeroTool tool in _deckBuilder.ToolOffer)
            {
                VisualElement option = CreateCardElement(tool.Icon, tool.ManaCost, FullCardWidth, FullCardHeight, "tool-option");
                WireTooltip(option, tool, GetToolTitle(tool), tool.Description);
                option.RegisterCallback<ClickEvent>(evt => OnToolOptionClicked(tool));
                _toolOptions.Add(option);
            }
        }

        private void RenderCardStep()
        {
            _deckCounter.text = $"Колода: {_deckBuilder.SelectedCount}/{_deckBuilder.DeckSize}";

            _offerCards.Clear();
            foreach (Card card in _deckBuilder.CardOffer)
            {
                VisualElement element = CreateCardElement(card.CardIcon, card.ManaCost, FullCardWidth, FullCardHeight, "offer-card", card);
                WireTooltip(element, card, card.CardName, card.MechanicDescription?.Description);
                element.RegisterCallback<ClickEvent>(evt => OnOfferCardClicked(card));
                _offerCards.Add(element);
            }

            _deckPreview.Clear();
            foreach (Card card in _deckBuilder.SelectedCards)
            {
                VisualElement miniCard = CreateCardElement(card.CardIcon, card.ManaCost, MiniCardWidth, MiniCardHeight, "mini-card", card);
                WireTooltip(miniCard, card, card.CardName, card.MechanicDescription?.Description);
                _deckPreview.Add(miniCard);
            }
        }

        private VisualElement CreateCardElement(
            Sprite icon,
            int cost,
            float width,
            float height,
            string sizeClass,
            Card card = null)
        {
            VisualElement root = _cardTemplate.CloneTree();
            root.style.flexGrow = 0f;
            root.style.width = new StyleLength(width);
            root.style.height = new StyleLength(height);
            root.AddToClassList(sizeClass);

            Image sprite = root.Q<Image>("Sprite");
            if (sprite != null)
            {
                sprite.sprite = icon;
            }

            Label resourceCost = root.Q<Label>("ResourceCost");
            if (resourceCost != null)
            {
                resourceCost.text = cost.ToString();
            }

            // Tool options и миникарты не показывают боевые характеристики.
            Label attack = root.Q<Label>("Attack");
            Label health = root.Q<Label>("Health");
            if (card == null)
            {
                if (attack != null)
                {
                    attack.style.display = DisplayStyle.None;
                }
                if (health != null)
                {
                    health.style.display = DisplayStyle.None;
                }
            }
            else
            {
                if (attack != null)
                {
                    attack.text = card.Attack.ToString();
                }
                if (health != null)
                {
                    health.text = card.Health.ToString();
                }
            }

            return root;
        }

        private void WireTooltip(VisualElement element, UnityEngine.Object owner, string title, string description)
        {
            element.RegisterCallback<PointerEnterEvent>(evt => _tooltipManager.Show(owner, title, description, transform), TrickleDown.TrickleDown);
            element.RegisterCallback<PointerLeaveEvent>(evt => _tooltipManager.Hide(owner), TrickleDown.TrickleDown);
        }

        private void HideAllTooltips()
        {
            foreach (HeroTool tool in _deckBuilder.ToolOffer)
            {
                _tooltipManager.Hide(tool);
            }

            foreach (Card card in _deckBuilder.CardOffer)
            {
                _tooltipManager.Hide(card);
            }

            foreach (Card card in _deckBuilder.SelectedCards)
            {
                _tooltipManager.Hide(card);
            }
        }

        private void OnToolOptionClicked(HeroTool tool)
        {
            _tooltipManager.Hide(tool);
            _deckBuilder.SelectTool(tool);
        }

        private void OnOfferCardClicked(Card card)
        {
            _tooltipManager.Hide(card);
            _deckBuilder.SelectCard(card);
        }

        private void OnMenuClicked()
        {
            if (_isTransitioning)
            {
                return;
            }

            _isTransitioning = true;
            _menuButton.SetEnabled(false);
            _deckBuilder.AbortDraft();
            _results.ResetRun();
            ReturnToMenuAsync().Forget();
        }

        private async UniTask ReturnToMenuAsync()
        {
            await SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync("DeckBuild").ToUniTask();
        }

        private static string GetToolTitle(HeroTool tool)
        {
            return string.IsNullOrWhiteSpace(tool.ToolName) ? tool.name : tool.ToolName;
        }

        private static T RequireElement<T>(VisualElement root, string elementName) where T : VisualElement
        {
            T element = root.Q<T>(elementName);
            if (element == null)
            {
                throw new InvalidOperationException($"DeckBuild UI is missing the required '{elementName}' element.");
            }

            return element;
        }
    }
}
