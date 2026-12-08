using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using ShroomDefense.EventChannels;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public enum TurnType
    {
        EnemyAdvance,
        PlayerAdvance,
        PlayerExecute,
        EnemyExecute
    }

    public class TurnManager : MonoBehaviour
    {
        private const float MinimumEnemyTurnDuration = 1f;

        private BattleMap _battleMap;
        private bool _isGameOver;
        [field:SerializeField] [field:ReadOnly] public TurnType CurrentTurn { get; private set; } = TurnType.EnemyAdvance;
        public UnityEvent<TurnType> OnTurnChanged;

        [SerializeField] [Required] private EventChannel _playerExecuteEndChannel;
        [SerializeField] [Required] private EventChannel _enemyExecuteEndChannel;
        [SerializeField] private float _actionExecutionDelay = .5f;
        [SerializeField] private float _delayBetweenAdvances = .05f;

        private WaveController _waveController;

        [Inject]
        public void Construct(BattleMap map, WaveController waveController)
        {
            _battleMap = map;
            _waveController = waveController;
        }

        public async UniTask StartGame()
        {
            if (_isGameOver)
            {
                return;
            }

            float enemyTurnStartedAt = Time.time;
            await AdvanceEnemy();
            if (_isGameOver)
            {
                return;
            }

            await WaitForMinimumEnemyTurnDuration(enemyTurnStartedAt);
            SetTurn(TurnType.PlayerAdvance);
        }

        public void StopGame()
        {
            _isGameOver = true;
        }

        public void FinishPlayerAdvance()
        {
            if (_isGameOver)
            {
                return;
            }
            if (CurrentTurn != TurnType.PlayerAdvance)
            {
                Debug.LogWarning("FinishPlayerAdvance called when not in PlayerAdvance turn!");
                return;
            }
            UniTask.Create(() => ExecuteTurnCycle());
        }

        private async UniTask ExecuteTurnCycle()
        {
            await ExecutePlayerTurn();
            if (_isGameOver)
            {
                return;
            }

            float enemyTurnStartedAt = Time.time;
            await ExecuteEnemyTurn();
            if (_isGameOver)
            {
                return;
            }

            await AdvanceEnemy();
            if (_isGameOver)
            {
                return;
            }

            await WaitForMinimumEnemyTurnDuration(enemyTurnStartedAt);
            SetTurn(TurnType.PlayerAdvance);
        }

        private static async UniTask WaitForMinimumEnemyTurnDuration(float startedAt)
        {
            float remaining = MinimumEnemyTurnDuration - (Time.time - startedAt);
            if (remaining > 0f)
            {
                await UniTask.WaitForSeconds(remaining);
            }
        }

        private void SetTurn(TurnType turnType)
        {
            CurrentTurn = turnType;
            OnTurnChanged.Invoke(CurrentTurn);
        }

        private async UniTask AdvanceEnemy()
        {
            if (_isGameOver)
            {
                return;
            }

            SetTurn(TurnType.EnemyAdvance);
            List<AdvanceUnitComponent> unitsToAdvance = new List<AdvanceUnitComponent>();
            foreach (var row in _battleMap.Rows)
            {
                foreach (var pair in row.Units)
                {
                    if (pair.Key <= 0)
                    {
                        continue;
                    }
                    if(pair.Value.TryGetComponent(out AdvanceUnitComponent advanceUnitComponent))
                    {
                        unitsToAdvance.Add(advanceUnitComponent);
                    }
                }
            }
            foreach (var unit in unitsToAdvance)
            {
                if (_isGameOver)
                {
                    return;
                }

                await unit.Advance();
                await UniTask.WaitForSeconds(_delayBetweenAdvances);
            }
            if (_isGameOver)
            {
                return;
            }

            await _waveController.AdvanceWaves();
            Debug.Log("Enemy advanced...");
        }

        private async UniTask ExecuteEnemyTurn()
        {
            if (_isGameOver)
            {
                return;
            }

            SetTurn(TurnType.EnemyExecute);
            foreach (var row in _battleMap.Rows)
            {
                var unitsSnapshot = new Dictionary<int, Unit>(row.Units);
                foreach (var pair in unitsSnapshot)
                {
                    if (_isGameOver)
                    {
                        return;
                    }
                    if (pair.Key <= 0)
                    {
                        continue;
                    }

                    await pair.Value.ExecuteAction();
                    await UniTask.WaitForSeconds(_actionExecutionDelay);
                }
            }
        }

        private async UniTask ExecutePlayerTurn()
        {
            SetTurn(TurnType.PlayerExecute);
            foreach (var row in _battleMap.Rows)
            {
                var unitsSnapshot = new Dictionary<int, Unit>(row.Units);
                foreach (var pair in unitsSnapshot)
                {
                    if (pair.Key >= 0)
                    {
                        continue;
                    }
                    await pair.Value.ExecuteAction();
                    await UniTask.WaitForSeconds(_actionExecutionDelay);
                }
            }
        }
    }
}
