using UnityEngine;
using UnityEngine.UI;

namespace UnitsContent
{
    public class UnitHealthView : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private UnitHealth health;

        public void Init(UnitHealth unitHealth)
        {
            health = unitHealth;
            health.OnDeath += OnUnitDeath;
            health.OnHealthChanged += UpdateFill;
            UpdateFill(1f);
        }

        void UpdateFill(float normalizedHp)
        {
            fillImage.fillAmount = normalizedHp;
        }

        private void OnUnitDeath()
        {
            if (health == null)
                return;

            health.OnDeath -= OnUnitDeath;
            health.OnHealthChanged -= UpdateFill;
        }
    }
}