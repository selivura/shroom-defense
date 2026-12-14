using NaughtyAttributes;
using ShroomDefense.Gameplay;
using System;
using UnityEngine;

namespace ShroomDefense.UI
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class UnitBubble : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        [SerializeField] [Required] private Unit _unit;
        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void OnEnable()
        {
            _unit.OnDamageAbsorbed.AddListener(OnDamageAbsorbed);
            _unit.OnShieldRecieved.AddListener(OnShieldRecieved);
        }

        private void OnShieldRecieved()
        {
            _spriteRenderer.enabled = true;
        }

        private void OnDamageAbsorbed()
        {
            _spriteRenderer.enabled = false;
        }
    }
}
