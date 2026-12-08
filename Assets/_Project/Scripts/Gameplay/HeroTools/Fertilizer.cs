using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class Fertilizer : MonoBehaviour, IDamageSource
    {
        private BattleMap _battleMap;
        private CardTargetData _pos1;


        [SerializeField] [Min(0)]private int _healAmount = 2;

        [Inject]
        public void Construct(BattleMap battleMap)
        {
            _battleMap = battleMap;
        }
        public void SetPos1(CardTargetData pos1)
        {
            _pos1 = pos1;
        }
        public void FertilizerUse()
        {
            _battleMap.Rows[_pos1.MapPostion.y].Units[_pos1.MapPostion.x].Heal(_healAmount);
            _pos1 = null;
        }
    }
}
