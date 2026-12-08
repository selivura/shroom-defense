using UnityEngine;

namespace ShroomDefense.Gameplay
{
    public class StatisticsServer
    {
        public int DeadPlayerUnitsCount { get; private set; } = 0;
        public int DeadEnemyUnitsCount { get; private set; } = 0;
        public int TotalVictimsCount { get; private set; } = 0;
        public void OnUnitDied(Vector2Int position)
        {
            if (position.x < 0) DeadPlayerUnitsCount++;
            else if (position.x > 0) DeadEnemyUnitsCount++;
        }

        public void RegisterVictim()
        {
            TotalVictimsCount++;
        }
    }
}
