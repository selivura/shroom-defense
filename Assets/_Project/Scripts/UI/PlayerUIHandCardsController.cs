using ShroomDefense.UI;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ShroomDefense.Gameplay
{
    public class PlayerUIHandCardsController : MonoBehaviour
    {
        [SerializeField] private HandCardDraggable _draggablePrefab;
        [SerializeField] private float _cardSpacing = 2.5f;
        [SerializeField] private float _handEdgePadding = 0.5f;
        [SerializeField] private float _cardDepthSpacing = 0.01f;
        [SerializeField] private PlayerController _playerController;
        private PopupFactory _popupFactory;

        private readonly List<HandCardDraggable> _draggableCards = new();
        private BattleMap _map;
        private IObjectResolver _resolver;

        [Inject]
        public void Construct(BattleMap map, IObjectResolver resolver, PopupFactory popupFactory)
        {
            _map = map;
            _resolver = resolver;
            _popupFactory = popupFactory;
        }

        private void OnEnable()
        {
            _playerController.OnHandChanged += SyncHand;
        }

        private void OnDisable()
        {
            _playerController.OnHandChanged -= SyncHand;
        }

        public void SyncHand(IReadOnlyCollection<Card> hand)
        {
            if (hand.Count == 0)
            {
                foreach (var draggableCard in _draggableCards)
                {
                    draggableCard.gameObject.SetActive(false);
                }

                return;
            }

            if (_draggablePrefab == null)
            {
                Debug.LogError("A card prefab is required to lay out hand cards.", this);
                return;
            }

            Camera mainCamera = Camera.main;
            BoxCollider2D cardCollider = _draggablePrefab.GetComponent<BoxCollider2D>();
            if (mainCamera == null || cardCollider == null)
            {
                Debug.LogError("A main camera and a BoxCollider2D on the card prefab are required to lay out hand cards.", this);
                return;
            }

            float parentScaleX = Mathf.Abs(transform.lossyScale.x);
            float cardWidth = Mathf.Abs(cardCollider.size.x * _draggablePrefab.transform.localScale.x);
            if (parentScaleX <= Mathf.Epsilon || cardWidth <= Mathf.Epsilon)
            {
                Debug.LogError("The hand transform and card prefab must have a positive width to lay out hand cards.", this);
                return;
            }

            float handAreaWidth = (mainCamera.orthographicSize * mainCamera.aspect * 2f - 2f * Mathf.Max(0f, _handEdgePadding)) / parentScaleX;
            if (handAreaWidth <= Mathf.Epsilon)
            {
                Debug.LogError("The configured hand edge padding leaves no room for hand cards.", this);
                return;
            }

            float spacing = Mathf.Max(_cardSpacing, cardWidth);
            float unscaledRowWidth = cardWidth + (hand.Count - 1) * spacing;
            float layoutScale = Mathf.Min(1f, handAreaWidth / unscaledRowWidth);
            float scaledSpacing = spacing * layoutScale;
            float centerOffset = (hand.Count - 1) * scaledSpacing * 0.5f;

            var assignedCards = new HashSet<HandCardDraggable>();
            int i = 0;
            foreach (Card card in hand)
            {
                HandCardDraggable draggableCard = null;

                foreach (HandCardDraggable existingCard in _draggableCards)
                {
                    if (!assignedCards.Contains(existingCard) && existingCard.RepresentsCard(card))
                    {
                        draggableCard = existingCard;
                        break;
                    }
                }

                if (draggableCard == null)
                {
                    foreach (HandCardDraggable pooledCard in _draggableCards)
                    {
                        if (!assignedCards.Contains(pooledCard) && !pooledCard.IsDragging)
                        {
                            draggableCard = pooledCard;
                            break;
                        }
                    }
                }

                if (draggableCard == null)
                {
                    draggableCard = _resolver.Instantiate(_draggablePrefab);
                    draggableCard.transform.SetParent(transform, false);
                    _draggableCards.Add(draggableCard);
                }

                assignedCards.Add(draggableCard);
                draggableCard.gameObject.SetActive(true);
                draggableCard.SetCard(i, card);
                draggableCard.transform.localScale = _draggablePrefab.transform.localScale * layoutScale;
                draggableCard.SetHandPosition(new Vector3(i * scaledSpacing - centerOffset, 0f, -i * Mathf.Abs(_cardDepthSpacing)));
                i++;
            }

            foreach (HandCardDraggable draggableCard in _draggableCards)
            {
                if (!assignedCards.Contains(draggableCard))
                {
                    draggableCard.gameObject.SetActive(false);
                }
            }
        }

        public bool TryPlayCard(int cardIndex, CardTargetData targetData)
        {
            HandCardDraggable draggableCard = _draggableCards.Find(card => card.gameObject.activeSelf && card.CardIndex == cardIndex);
            if (!_map.ValidatePosition(targetData.MapPostion))
            {
                return false;
            }

            var playResult = _playerController.PlayCardFromHand(cardIndex, targetData);
            if (playResult != PlayerCardPlayResult.Success)
            {
                if (playResult == PlayerCardPlayResult.NotEnoughMana)
                {
                    _popupFactory.Create("Not enough mana!", Color.red, draggableCard.transform.position);
                }
                if (playResult == PlayerCardPlayResult.NotPlayerTurn)
                {
                    _popupFactory.Create("Not your turn!", Color.red, draggableCard.transform.position);
                }
                return false;
            }
            return true;
        }

    }
}
