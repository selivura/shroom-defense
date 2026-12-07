using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;
using DG.Tweening;

namespace ShroomDefense.UI
{
    public class PopupView : MonoBehaviour
    {
        private PanelRenderer _panelRenderer;
        [CreateProperty] public string PopUpText = "?";
        [CreateProperty] public StyleColor PopUpColor = Color.white;

        [SerializeField] private float _moveY = 1;
        [SerializeField] private float _moveDuration = 0.5f;
        [SerializeField] private float _disappearDuration = 0.5f;

        Sequence _activeSequence;

        private void Awake()
        {
            _panelRenderer = GetComponentInChildren<PanelRenderer>();
            if (_panelRenderer == null)
            {
                throw new System.NullReferenceException("PanelRenderer not found in UnitHUDView or its children.");
            }
        }

        public void Animate()
        {
            transform.localScale = Vector3.one;
            _activeSequence?.Kill();
            _activeSequence = DOTween.Sequence(this)
                .Append(transform.DOMoveY(transform.position.y + _moveY, _moveDuration))
                .Append(transform.DOScale(Vector3.zero, _disappearDuration))
                .AppendCallback(() => gameObject.SetActive(false));
        }
        private void OnEnable()
        {
            _panelRenderer.RegisterUIReloadCallback(OnUIReolad);
            
        }
        private void OnDisable()
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReolad);
        }

        private void OnUIReolad(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            var popupLabel = rootElement.Q<Label>("PopupLabel");
            //var background = rootElement.Q<VisualElement>("Background");
            popupLabel.SetBinding("text", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(PopupView.PopUpText))
            });
            popupLabel.SetBinding("style.color", new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(PopupView.PopUpColor))
            });
            //background.SetBinding("style.border-left-color", new DataBinding
            //{
            //    dataSourcePath = new PropertyPath(nameof(PopupView.PopUpColor))
            //});
            //background.SetBinding("style.border-right-color", new DataBinding
            //{
            //    dataSourcePath = new PropertyPath(nameof(PopupView.PopUpColor))
            //});
            //background.SetBinding("style.border-top-color", new DataBinding
            //{
            //    dataSourcePath = new PropertyPath(nameof(PopupView.PopUpColor))
            //});
            //background.SetBinding("style.border-bottom-color", new DataBinding
            //{
            //    dataSourcePath = new PropertyPath(nameof(PopupView.PopUpColor))
            //});
            //background.dataSource = this;
            popupLabel.dataSource = this;
        }
    }
}
