using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class Unit : MonoBehaviour, IDamageable, IDamageSource
    {
        [SerializeField] private int _currentHP = 5;
        [SerializeField] private float _delayBetweenActions = 0.5f;
        [field: SerializeField] public StatController StatController;
        [field: SerializeField] public StatType _maxHpStatType;
        public MechanicDescription MechanicDescription;
        private List<UnitComponent> _unitComponents = new();
        private IObjectResolver _resolver;
        private bool _isShielded;
        private bool _hasBeenPlaced;
        private Vector2Int _position;
        private bool _isPositionDirty = true;
        protected BattleMap _battleMap;
        
        [CreateProperty]
        public int CurrentHP
        {
            get => _currentHP;
        }
        public UnitFaction Faction;
        public Vector2Int Position
        {
            get
            {
                if(_isPositionDirty)
                {
                    var rows = _battleMap.Rows;
                    int x = 0;
                    int y = 0;
                    for (int i = 0; i < rows.Count; i++)
                    {
                        if (rows[i].Units.ContainsValue(this))
                        {
                            x = rows[i].Units.FirstOrDefault(x => x.Value == this).Key;
                            y = i;
                            break;
                        }
                    }
                    _isPositionDirty = false;
                    _position = new Vector2Int(x, y);
                }
                return _position;
            }
        }

        public UnityEvent OnUnitDeath;
        public UnityEvent OnBeforeExecutingActions;
        public UnityEvent OnAfterExecutingActions;

        public UnityEvent OnDamageAbsorbed;
        public UnityEvent OnShieldRecieved;
        public UnityEvent<int> OnTakeDamage;
        public UnityEvent<int> OnTakeHeal;
        
        private StatisticsServer _statistics;

        [Inject]
        public void Construct(BattleMap map, IObjectResolver resolver, StatisticsServer statistics)
        {
            _battleMap = map;
            _resolver = resolver;
            _statistics = statistics;

            if (StatController.GetStatValue(_maxHpStatType, out float value))
            {
                _currentHP = Mathf.RoundToInt(value);
            }

            var unitComponents = GetComponents<UnitComponent>().ToList();
            foreach (var component in unitComponents)
            {
                RegisterComponent(component);
            }
        }

        /// <summary>
        /// Этот метод предназначен для регистрации компонентов добавленных после запуска игры.
        /// </summary>
        /// <param name="component"></param>
        public void RegisterComponent(UnitComponent component)
        {
            if (_unitComponents.Contains(component))
            {
                Debug.LogWarning($"Component {component.GetType().Name} is already registered to unit {name}");
                return;
            }
            _resolver.Inject(component);
            component.InitializeComponent(this);
            _unitComponents.Add(component);
            if (_hasBeenPlaced)
            {
                UniTask.Void(() => component.OnUnitInitialize());
            }
        }

        internal void OnPlaced()
        {
            _hasBeenPlaced = true;

            foreach (var component in _unitComponents)
            {
                UniTask.Void(() => component.OnUnitInitialize());
            }
        }

        /// <summary>
        /// В компонентах вызывается <see cref="UnitComponent.OnExecuteAction"/> в порядке в котором они расположены в инспекторе
        /// </summary>
        public async UniTask ExecuteAction()
        {
            OnBeforeExecutingActions.Invoke();
            foreach (var component in _unitComponents)
            {
                await UniTask.WaitForSeconds(component.DelayBeforeAction);
                await component.OnUnitExecuteAction();
                await UniTask.WaitForSeconds(component.DelayAfterAction);
            }
            OnAfterExecutingActions.Invoke();
        }
        public void TakeDamage(Damage damage)
        {
            if (_isShielded & damage.Amount > 0)
            {
                _isShielded = false; // Щит ломается и поглощает весь урон
                OnDamageAbsorbed.Invoke();
                return;
            }
            _currentHP -= damage.Amount;
            OnTakeDamage.Invoke(damage.Amount);
            if (_currentHP <= 0)
            {
                Die();
            }
        }

        public void Instakill(Damage damage)
        {
            _currentHP = 0;
            TakeDamage(damage);
        }


        private void Die()
        {
            _statistics.OnUnitDied(Position);
            _battleMap.ClearCell(Position);
            gameObject.SetActive(false);
            OnUnitDeath.Invoke();
            Debug.Log($"Unit {name} has died.");
        }

        public void Move(Vector2Int newCoords)
        {
            if(!_battleMap.ValidatePosition(newCoords))
            {
                throw new InvalidOperationException($"Cannot move unit {name} to {newCoords}. Position is invalid or occupied.");
            }

            _battleMap.ClearCell(Position);
            _battleMap.PlaceUnitAt(newCoords, this);

            _isPositionDirty = true;
        }

        public bool IsShielded => _isShielded;
        public void AddShield()
        {
            _isShielded = true;
            OnShieldRecieved.Invoke();
        }

        public void Heal(int amount)
        {
            if (CurrentHP <= 0)
            {
                return;
            }
            if (StatController.GetStatValue(_maxHpStatType, out float maxHpValue))
            {
                int maxHp = Mathf.RoundToInt(maxHpValue);
                _currentHP = Mathf.Min(_currentHP + amount, maxHp);
            }
            else
            {
                _currentHP += amount; 
            }

            OnTakeHeal.Invoke(amount);
        }


        // Helper methods
        public List<Unit> FindAllUnitsOnMyTeam()
        {
            return FindAllUnitsOnTeam(Position.x < 0 ? -1 : 1);
        }

        public List<Unit> FindAllUnitsOnEnemyField()
        {
            return FindAllUnitsOnTeam(Position.x < 0 ? 1 : -1);
        }

        public List<Unit> FindAllUnitsOnTeam(int team)
        {
            if (team == 0)
            {
                throw new ArgumentException($"Team can't be ZERO!", nameof(team));
            }
            List<Unit> output = new List<Unit>();
            foreach (var row in _battleMap.Rows)
            {
                var unitsInRow = row.Units.Values
                    .Where(candidate => team * candidate.Position.x > 0)
                    .ToList();
                foreach (var unitInRow in unitsInRow)
                {
                    output.Add(unitInRow);
                }
            }
            return output;
        }

        public Unit GetUnitAt(Vector2Int position)
        {
            if (!_battleMap.ValidatePosition(position))
            {
                return null;
            }
            if (_battleMap.Rows[position.y].Units.TryGetValue(position.x, out Unit unit))
            {
                return unit;
            }
            return null;
        }
    }
}
