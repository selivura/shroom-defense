using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    [AddComponentMenu("UnitComponents/TainstvoVorona")]
    public class TainstvoVoronaUnitComponent : UnitComponent
    {
        private StatisticsServer _statistics;
        [Inject]
        public void Construct(StatisticsServer statistics)
        {
            _statistics = statistics;
        }
        public override async UniTask DoComponentAction()
        {
            var enemies = unit.FindAllUnitsOnEnemyField();
            foreach (var enemy in enemies)
            {
                enemy.TakeDamage(new Damage(unit, _statistics.TotalVictimsCount));
            }
            Debug.Log($"{unit.name} damaged everyone on enemy team (ExecuteAction)");
        }
    }
}