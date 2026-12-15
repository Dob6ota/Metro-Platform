using UnityEngine;
using UnityEngine.Events;

namespace MetroPlatform
{
    public class BaseHealth : DebuggableMonoBehaviour, IDamageable
    {
        [SerializeField] private HealthBank _currentHealth;
        [SerializeField] private HealthStats _healthStats;

        public UnityEvent OnDie;

        public float HealthNorm => _currentHealth.HitPoints / _healthStats.MaxHealth.HitPoints;
        void Start()
        {
            _currentHealth.HitPoints = _healthStats.MaxHealth.HitPoints;

            _currentHealth.ResistancePsychological = _healthStats.MaxHealth.ResistancePsychological;
            _currentHealth.ResistanceMagic = _healthStats.MaxHealth.ResistanceMagic;
            _currentHealth.ResistanceJust = _healthStats.MaxHealth.ResistanceJust;
        }

        public void ReceiveDamage(DamageStats damageStats)
        {
            float finalDamage = 0f;

            if (damageStats.PsychologicalDamage > 0)
            {
                float final = Mathf.Max(0, damageStats.PsychologicalDamage - _currentHealth.ResistancePsychological);
                finalDamage += final;
                if (Debugging) Debug.Log($"[ПСИХ] {damageStats.PsychologicalDamage} - резист {_currentHealth.ResistancePsychological} = {final}");
            }

            if (damageStats.MagicDamage > 0)
            {
                float final = Mathf.Max(0, damageStats.MagicDamage - _currentHealth.ResistanceMagic);
                finalDamage += final;
                if (Debugging) Debug.Log($"[МАГИЯ] {damageStats.MagicDamage} - резист {_currentHealth.ResistanceMagic} = {final}");
            }

            if (damageStats.JustDamage > 0)
            {
                float final = Mathf.Max(0, damageStats.JustDamage - _currentHealth.ResistanceJust);
                finalDamage += final;
                if (Debugging) Debug.Log($"[ФИЗ] {damageStats.JustDamage} - резист {_currentHealth.ResistanceJust} = {final}");
            }

            if (Debugging) Debug.Log($"[ИТОГ] {gameObject.name} получил {finalDamage}, осталось ХП: {_currentHealth.HitPoints - finalDamage}");

            _currentHealth.HitPoints -= finalDamage;

            if (_currentHealth.HitPoints <= 0)
            {
                OnDie.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
