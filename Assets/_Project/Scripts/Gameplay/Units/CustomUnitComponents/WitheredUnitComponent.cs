using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using System.Linq;
using UnityEngine;

namespace ShroomDefense.Gameplay
{
    [AddComponentMenu("UnitComponents/Withered")]
    public class WitheredUnitComponent : UnitComponent
    {
        [SerializeField][Required] private StatType _attackStatType;
        [SerializeField] private float _attackThreshold = 3f;

        public override async UniTask DoComponentAction()
        {
            var suitableEnemies = unit.FindAllUnitsOnEnemyField()
                .Where(enemy =>
                {
                    bool sameRowAndNotDead = enemy.Position.y == unit.Position.y && enemy.CurrentHP > 0;
                    return sameRowAndNotDead;
                });
            if(suitableEnemies == null)
            {
                return;
            }
            
            foreach(var enemy in suitableEnemies)
            {
                if (!enemy.StatController.GetStat(_attackStatType, out Stat attackStat))
                {
                    continue;
                }
                if (attackStat.Value > _attackThreshold)
                {
                    continue;
                }

                enemy.Instakill(new Damage(unit, 0));
                return;
            }
        }
    }
}

