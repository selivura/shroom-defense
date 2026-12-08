using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class WaveController : MonoBehaviour
    {
        private BattleMap _battleMap;
        private UnitFactory _unitFactory;
        public LevelData LevelData;

        [field: SerializeField] public int CurrentWaveIndex { get; private set; } = 0;

        private int _currentWaveDuration = 0;
        private List<Unit> _currentWaveUnits = new();
        private Queue<Unit> _enemiesForSpawnQueue = new();
        [SerializeField] private float _delayBetweenSpawns = 0.05f;

        [Inject]
        public void Construct(BattleMap battleMap, UnitFactory unitFactory)
        {
            _unitFactory = unitFactory;
            _battleMap = battleMap;

            CurrentWaveIndex = -1;
        }

        public async UniTask AdvanceWaves()
        {
            _currentWaveDuration--;

            if (_enemiesForSpawnQueue.Count > 0)
            {
                await TrySpawningQueuedEnemies();
                return;
            }
            RefreshUnitList();
            if (_currentWaveDuration > 0 && _currentWaveUnits.Count > 0)
            {
                return;
            }

            CurrentWaveIndex++;

            if (CurrentWaveIndex >= LevelData.Waves.Count)
            {
                Debug.Log("All waves were passed! PLAYER VICTORY!");
                return;
            }
            Debug.Log("NEW WAVE!");

            _currentWaveDuration = LevelData.Waves[CurrentWaveIndex].WaveDuration;

            foreach (var unitPrefab in LevelData.Waves[CurrentWaveIndex].UnitPrefabs)
            {
                _enemiesForSpawnQueue.Enqueue(unitPrefab);
            }

            await TrySpawningQueuedEnemies();
            RefreshUnitList();
        }

        private async UniTask TrySpawningQueuedEnemies()
        {
            for (int i = 0; i < LevelData.RowsNumber; i++)
            {
                if (_enemiesForSpawnQueue.Count <= 0)
                {
                    break;
                }

                int column = LevelData.FurthestEnemyColumn;
                if (_battleMap.Rows[i].Units.ContainsKey(column))
                {
                    continue;
                }
                var prefab = _enemiesForSpawnQueue.Dequeue();
                if (prefab == null)
                {
                    continue;
                }
                var createdUnit = _unitFactory.Create(prefab);
                _battleMap.PlaceUnitAt(new Vector2Int(column, i), createdUnit);
                _currentWaveUnits.Add(createdUnit);

                await UniTask.WaitForSeconds(_delayBetweenSpawns);
            }
        }

        private void RefreshUnitList()
        {
            var aliveUnits = new List<Unit>();
            foreach (var unit in _currentWaveUnits)
            {
                if(unit == null)
                {
                    continue;
                }
                if(unit.CurrentHP <= 0)
                {
                    continue;
                }
                aliveUnits.Add(unit);
            }
            _currentWaveUnits = aliveUnits;
        }
    }
}
