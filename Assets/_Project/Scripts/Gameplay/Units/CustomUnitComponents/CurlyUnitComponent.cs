using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using System.Linq;
using UnityEngine;

namespace ShroomDefense.Gameplay
{
    [AddComponentMenu("UnitComponents/Curly")]
    public class CurlyUnitComponent : UnitComponent
    {
        [SerializeField] [Required] private StatType _attackStatType;
        [SerializeField] [Required] private StatType _maxHPStatType;

        [InfoBox("Stat Value will be overriden by the component")]
        [SerializeField] private StatModifier _attackModifier;

        [InfoBox("Stat Value will be overriden by the component")]
        [SerializeField] private StatModifier _maxHPModifier;

        public override async UniTask DoComponentAction()
        {
            var allies = unit.FindAllUnitsOnMyTeam()
                .Where(ally => ally != unit && ally.CurrentHP > 0)
                .ToList();
            if (allies.Count == 0)
            {
                return;
            }

            float maxAttack = allies.Max(unit =>
            {
                if (unit.StatController.GetStat(_attackStatType, out var stat))
                {
                    return stat.Value;
                }
                return 0;
            });
            float maxHP = allies.Max(unit =>
            {
                if (unit.StatController.GetStat(_maxHPStatType, out var stat))
                {
                    return stat.Value;
                }
                return 0;
            });

            Stat ownAttackStat;
            Stat ownMaxHealthStat;
            if (unit.StatController.GetStat(_attackStatType, out ownAttackStat))
            {
                _attackModifier
                    .WithValue(maxAttack - ownAttackStat.Value)
                    .WithSource(unit);

                ownAttackStat.AddModifier(_attackModifier);
            }
            if (unit.StatController.GetStat(_maxHPStatType, out ownMaxHealthStat))
            {
                float hpDifference = maxHP - ownMaxHealthStat.Value;

                _maxHPModifier
                    .WithValue(maxHP - ownMaxHealthStat.Value)
                    .WithSource(unit);

                ownMaxHealthStat.AddModifier(_maxHPModifier);
                if (hpDifference > 0)
                {
                    unit.Heal(Mathf.RoundToInt(hpDifference));
                }
            } 
        }
    }
}

