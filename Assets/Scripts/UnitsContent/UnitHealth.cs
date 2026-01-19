using System;
using UnityEngine;

namespace UnitsContent
{
    public class UnitHealth : MonoBehaviour
    {
        [SerializeField] private UnitHealthView _unitHealthView;

        public event Action OnDeath;
        public event Action<float> OnHealthChanged;

        public float MaxHP { get; private set; }
        public float CurrentHP { get; private set; }

        public void Init(float maxHp)
        {
            MaxHP = maxHp;
            CurrentHP = maxHp;
            _unitHealthView.Init(this);
            Notify();
        }

        public void TakeDamage(float dmg)
        {
            CurrentHP -= dmg;
            CurrentHP = Mathf.Max(CurrentHP, 0);
            Notify();

            if (CurrentHP <= 0)
                OnDeath?.Invoke();
        }

        private void Notify() => OnHealthChanged?.Invoke(CurrentHP / MaxHP);
    }
}