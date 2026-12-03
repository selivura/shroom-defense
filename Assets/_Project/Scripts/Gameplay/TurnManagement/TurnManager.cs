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
        private BattleMap _battleMap;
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
            await AdvanceEnemy();
            SetTurn(TurnType.PlayerAdvance);
        }

        public void FinishPlayerAdvance()
        {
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
            await ExecuteEnemyTurn();
            await AdvanceEnemy();
            SetTurn(TurnType.PlayerAdvance);
        }

        private void SetTurn(TurnType turnType)
        {
            CurrentTurn = turnType;
            OnTurnChanged.Invoke(CurrentTurn);
        }

        private async UniTask AdvanceEnemy()
        {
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
                await unit.Advance();
                await UniTask.WaitForSeconds(_delayBetweenAdvances);
            }
            await _waveController.AdvanceWaves();
            Debug.Log("Enemy advanced...");
        }

        private async UniTask ExecuteEnemyTurn()
        {
            SetTurn(TurnType.EnemyExecute);
            foreach (var row in _battleMap.Rows)
            {
                var unitsSnapshot = new Dictionary<int, Unit>(row.Units);
                foreach (var pair in unitsSnapshot)
                {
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
