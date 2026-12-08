using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public abstract class Card : MonoBehaviour
    {
        protected BattleMap battleMap;
        public Sprite CardIcon;
        [field: SerializeField] public int ManaCost { get; private set; } = 1;
        [field: SerializeField] public string CardName { get; private set; }
        [field: SerializeField, TextArea(2, 6)] public string Description { get; private set; }
        public abstract int Attack { get; }
        public abstract int Health { get; }

        protected StatisticsServer statistics;

        [Inject]
        public void Construct(BattleMap battleMap, StatisticsServer statisticsServer)
        {
            this.battleMap = battleMap;
            statistics = statisticsServer;
        }
        public abstract bool ExecuteAction(CardTargetData target);
        public virtual int GetCurrentCost()
        {
            return ManaCost;
        }

    }

    public class CardTargetData
    {
        public Vector2Int MapPostion;
    }
}
