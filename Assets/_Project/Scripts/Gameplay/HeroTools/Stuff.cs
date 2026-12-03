using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class Stuff : MonoBehaviour, IDamageSource
    {
        private BattleMap _battleMap;
        private CardTargetData _pos1;

        [Inject]
        public void Construct(BattleMap battleMap)
        {
            _battleMap = battleMap;
        }
        public void SetPos1(CardTargetData pos1)
        {
            _pos1 = pos1;
        }
        public void StuffUse()
        {
            _battleMap.Rows[_pos1.MapPostion.y].Units[_pos1.MapPostion.x].TakeDamage(new Damage(this, 2));
            _pos1 = null;
        }
    }
}
