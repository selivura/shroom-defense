using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class WaveController : MonoBehaviour
    {
        private BattleMap _battleMap;
        private UnitFactory _unitFactory;
        private DeckbuildResults _persistentDeck;
        public LevelData LevelData;
        public event Action LevelCompleted;

        [field: SerializeField] public int CurrentWaveIndex { get; private set; } = 0;
        public bool IsFinalLevel => _persistentDeck.IsFinalLevel;
        public bool IsCompleted { get; private set; }

        private int _currentWaveDuration = 0;
        private List<Unit> _currentWaveUnits = new();
        private Queue<Unit> _enemiesForSpawnQueue = new();
        [SerializeField] private float _delayBetweenSpawns = 0.05f;

        [Inject]
        public void Construct(BattleMap battleMap, UnitFactory unitFactory, DeckbuildResults persistentDeck)
        {
            _unitFactory = unitFactory;
            _battleMap = battleMap;
            _persistentDeck = persistentDeck;
            LevelData = _persistentDeck.CurrentLevel;

            CurrentWaveIndex = -1;
        }

        public void ResetRunProgress()
        {
            _persistentDeck.ResetRun();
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
            if (CurrentWaveIndex >= LevelData.Waves.Count)
            {
                CompleteLevelIfNoEnemiesRemain();
                return;
            }
            if (_currentWaveDuration > 0 && _currentWaveUnits.Count > 0)
            {
                return;
            }

            CurrentWaveIndex++;

            if (CurrentWaveIndex >= LevelData.Waves.Count)
            {
                CompleteLevelIfNoEnemiesRemain();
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

        private void CompleteLevelIfNoEnemiesRemain()
        {
            if (IsCompleted || HasEnemiesOnField())
            {
                return;
            }

            IsCompleted = true;
            _persistentDeck.MarkLevelCompletionPending();
            Debug.Log("All waves were passed! PLAYER VICTORY!");
            LevelCompleted?.Invoke();
        }

        private bool HasEnemiesOnField()
        {
            foreach (var row in _battleMap.Rows)
            {
                foreach (var pair in row.Units)
                {
                    if (pair.Key > 0 && pair.Value != null && pair.Value.CurrentHP > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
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
