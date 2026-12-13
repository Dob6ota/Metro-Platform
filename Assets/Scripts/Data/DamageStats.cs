using UnityEngine;

namespace MetroPlatform
{
    [CreateAssetMenu(fileName = "DamageStats", menuName = "Scriptable Objects/DamageStats")]
    public class DamageStats : ScriptableObject
    {
        public float PsychologicalDamage = 0;
        public float MagicDamage = 0;
        public float JustDamage = 0;

        public enum Damage { PsychologicalDamage, MagicDamage, JustDamage }
        public Damage Type;

        public float GetDamage(Damage damageType)
        {
            if (damageType == Damage.PsychologicalDamage) 
                return PsychologicalDamage;

            if (damageType == Damage.MagicDamage)
                return MagicDamage;

            if (damageType == Damage.JustDamage) 
                return JustDamage;

            return 0;
        }
    }
}