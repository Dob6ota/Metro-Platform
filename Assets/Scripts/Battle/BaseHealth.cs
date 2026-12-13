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

        public void ReceiveDamage(float damage, DamageStats.Damage damageType)
        {
            if (Debugging)
            {
                Debug.Log($"<color=cyan>[ВХОД]</color> {gameObject.name} получил урон: {damage}, тип: {damageType}", this);
            }
            if (Debugging)
            {
                Debug.Log($"BaseHealth ReciveDamage damage {damage}", this);
            }
            float resistanceUsed = 0f;

            if (damageType == DamageStats.Damage.PsychologicalDamage)
            {
                _currentHealth.HitPoints = _currentHealth.HitPoints - Mathf.Max(0, damage - _currentHealth.ResistancePsychological);
            }
            if (damageType == DamageStats.Damage.MagicDamage)
            {
                _currentHealth.HitPoints = _currentHealth.HitPoints - Mathf.Max(0, damage - _currentHealth.ResistanceMagic);
            }
            if (damageType == DamageStats.Damage.JustDamage)
            {
                _currentHealth.HitPoints = _currentHealth.HitPoints - Mathf.Max(0, damage - _currentHealth.ResistanceJust);
            }

            // Лог 2: исправил плюс на минус, чтобы лог совпадал с твоей математикой выше
            if (Debugging)
            {
                Debug.Log($"<color=yellow>[РЕЗИСТ]</color> {gameObject.name} | Резист: {resistanceUsed} | Вычтено из ХП: {Mathf.Max(0, damage - resistanceUsed)}", this);
            }

            // Лог 3: сколько ХП осталось
            if (Debugging)
            {
                Debug.Log($"<color=green>[ХП]</color> {gameObject.name} | Осталось: {_currentHealth.HitPoints}", this);
            }

            if (_currentHealth.HitPoints <= 0) 
            {
                if (Debugging)
                {
                    Debug.Log($"BaseHealth ReciveDamage dying", this);
                }
                OnDie.Invoke();

                Destroy(gameObject);
            }
        }
    }
}
