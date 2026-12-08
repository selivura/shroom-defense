using ShroomDefense.UI;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class HandCardDraggable : MonoBehaviour, IDraggable
    {
        [SerializeField] private int _cardIndex;
        [SerializeField] private CardViewModel _cardVM;
        private PlayerUIHandCardsController _handCardsController;
        private Card _card;
        private Vector3 _handLocalPosition;
        private float _dragStartWorldZ;
        private bool _isDragging;

        public int CardIndex => _cardIndex;
        public bool IsDragging => _isDragging;

        [Inject]
        public void Construct(PlayerUIHandCardsController handCardsController)
        {
            _handCardsController = handCardsController;
        }
        public void SetCardIndex(int index)
        {
            _cardIndex = index;
        }

        public void SetCard(int index, Card card)
        {
            SetCardIndex(index);
            _card = card;
            _cardVM.ResourceCost = card.GetCurrentCost();
            _cardVM.Attack = card.Attack;
            _cardVM.Health = card.Health;
            _cardVM.Sprite = card.CardIcon;
            _cardVM.TooltipTitle = string.IsNullOrWhiteSpace(card.CardName) ? card.name : card.CardName;
            string stats = $"Cost: {card.GetCurrentCost()}\nAttack: {card.Attack}\nHealth: {card.Health}";
            string mechanicDescription = card.MechanicDescription != null ? card.MechanicDescription.Description : string.Empty;
            _cardVM.TooltipDescription = string.IsNullOrWhiteSpace(mechanicDescription)
                ? stats
                : $"{mechanicDescription}\n\n{stats}";
        }

        public bool RepresentsCard(Card card)
        {
            return _card == card;
        }

        public void SetHandPosition(Vector3 localPosition)
        {
            _handLocalPosition = localPosition;
            if (!_isDragging)
            {
                transform.localPosition = localPosition;
            }
        }

        public void BeginDrag()
        {
            _handLocalPosition = transform.localPosition;
            _isDragging = true;
            _dragStartWorldZ = transform.position.z;
        }

        public void CancelDrag()
        {
            transform.localPosition = _handLocalPosition;
            _isDragging = false;
        }

        public void FinishDrag()
        {
            var colliders = Physics2D.OverlapPointAll(transform.position);
            foreach (var collider in colliders)
            {
                var worldMapCell = collider.GetComponent<MapWorldCell>();
                if (worldMapCell != null)
                {
                    var cardTarget = new CardTargetData
                    {
                        MapPostion = worldMapCell.MapPosition
                    };

                    if (!_handCardsController.TryPlayCard(_cardIndex, cardTarget))
                    {
                        CancelDrag();
                    }
                    else
                    {
                        _isDragging = false;
                    }
                    return;
                }
            }
            CancelDrag();
        }

        public void UpdateDrag(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, _dragStartWorldZ);
        }
    }

}
