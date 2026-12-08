using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ShroomDefense.Gameplay
{
    public enum ActionExecuteType
    {
        Never,
        OnExecuteAction,
        OnInitialize,
    }
    [RequireComponent(typeof(Unit))]
    public abstract class UnitComponent : MonoBehaviour
    {
        protected Unit unit { get; private set; }
        public float DelayBeforeAction = 0;
        public float DelayAfterAction = 0.1f;
        [SerializeField] private ActionExecuteType _autoExecuteActionOn = ActionExecuteType.Never;
        private bool _hasRunInitializationAction;

        public void InitializeComponent(Unit unit)
        {
            this.unit = unit;
        }

        internal async UniTaskVoid OnUnitInitialize()
        {
            if (_hasRunInitializationAction || _autoExecuteActionOn != ActionExecuteType.OnInitialize)
            {
                return;
            }

            _hasRunInitializationAction = true;
            await DoComponentAction();
        }

        internal async UniTask OnUnitExecuteAction()
        {
            if (_autoExecuteActionOn == ActionExecuteType.OnExecuteAction)
            {
                await DoComponentAction();
            }
        }

        public virtual async UniTask DoComponentAction()
        {
            // Перенести реализацию сюда
        }
    }
}
