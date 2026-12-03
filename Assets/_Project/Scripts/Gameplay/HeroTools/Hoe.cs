using ShroomDefense.Gameplay;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class Hoe : MonoBehaviour, IDamageSource
    {
        private BattleMap _battleMap;
        private PlayerController _player;
        private CardTargetData _pos1;
        [Inject]
        public void Construct(BattleMap battleMap, PlayerController player)
        {
            _battleMap = battleMap;
            _player = player;
        }

        public void SetPos1(CardTargetData pos1)
        {
            _pos1 = pos1;
        }

        public void HoeUse()
        {
            _battleMap.Rows[_pos1.MapPostion.y].Units[_pos1.MapPostion.x].Instakill(new Damage(this,0));
            _player.IncreaseCurrentMana(3);
        }
    }
}
