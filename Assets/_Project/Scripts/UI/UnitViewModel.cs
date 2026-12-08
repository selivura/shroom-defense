using ShroomDefense.Gameplay;
using System;
using Unity.Properties;
using UnityEngine;

namespace ShroomDefense.UI
{
    public class UnitViewModel : MonoBehaviour
    {
        [SerializeField] Unit _unit;
        [SerializeField] private StatType _damageStatType;

        [CreateProperty] public int Health => _unit.CurrentHP;
        private Stat _unitDamageStat = null;

        [CreateProperty]
        public int Damage
        {
            get
            {
                if (_unit == null)
                {
                    throw new InvalidOperationException("Unit view model requires a unit.");
                }

                if (_unitDamageStat == null && !_unit.StatController.GetStat(_damageStatType, out _unitDamageStat))
                {
                    throw new InvalidOperationException($"Unit '{_unit.name}' is missing damage stat '{_damageStatType}'.");
                }

                return Mathf.RoundToInt(_unitDamageStat.Value);
            }
        }
    }
}
