using UnityEngine;

namespace MetroPlatform
{
    public interface IDamageable
    {
        void ReceiveDamage(float damage, DamageStats.Damage damageType)
        {

        }
    }
}
