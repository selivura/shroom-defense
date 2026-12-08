using ShroomDefense.Gameplay;
using System;
using UnityEngine;
using VContainer;

namespace ShroomDefense.UI
{
    [RequireComponent(typeof(ToolTargetSelector))]
    public class TargetSelectorPopups : MonoBehaviour
    {
        private PopupFactory _popupFactory;
        private ToolTargetSelector _toolTargetSelector;

        [Header("Failure Popup Settings")]
        [SerializeField] private Color _failColor;

        [Header("Success Popup Settings")]
        [SerializeField] private Color _successColor;
        [SerializeField] private string _successText = "Target selected!";

        [Inject]
        public void Construct(PopupFactory popupFactory)
        {
            _popupFactory = popupFactory;
            _toolTargetSelector = GetComponent<ToolTargetSelector>();
        }

        private void OnEnable()
        {
            _toolTargetSelector.OnSelectionFailure += ShowFailurePopup;
            _toolTargetSelector.OnTargetSelectionSuccess += ShowSuccessPopup;
        }

        private void OnDisable()
        {
            _toolTargetSelector.OnSelectionFailure -= ShowFailurePopup;
            _toolTargetSelector.OnTargetSelectionSuccess -= ShowSuccessPopup;
        }

        private void ShowSuccessPopup(CardTargetData data)
        {
            _popupFactory.Create(_successText, _successColor, _toolTargetSelector.TargetSelector.transform.position);
        }

        private void ShowFailurePopup(CardTargetData data, string arg2)
        {
            _popupFactory.Create(arg2, _failColor, _toolTargetSelector.TargetSelector.transform.position);
        }
    }
}
