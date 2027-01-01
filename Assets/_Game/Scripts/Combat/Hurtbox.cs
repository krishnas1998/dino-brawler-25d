using System;
using UnityEngine;

namespace DinoBrawler.Combat
{
    public enum Faction
    {
        Player,
        Enemy,
        Prop
    }

    /// <summary>
    /// Receiving target for 2.5D belt-scroller attacks.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class Hurtbox : MonoBehaviour
    {
        [SerializeField] private Faction faction = Faction.Enemy;
        [SerializeField] private FighterController fighter;
        [SerializeField] private HitFlash hitFlash;

        public Faction Faction => faction;
        public Health Health { get; private set; }

        public event Action<HitData> OnHitReceived;

        private void Awake()
        {
            Health = GetComponent<Health>();
            if (fighter == null) fighter = GetComponentInParent<FighterController>();
            if (hitFlash == null) hitFlash = GetComponentInParent<HitFlash>();
        }

        public bool ReceiveHit(HitData data)
        {
            bool applied = Health.TakeDamage(data.damage, data.knockback);
            if (!applied)
            {
                return false;
            }

            if (fighter != null && data.knockback.sqrMagnitude > 0.001f)
            {
                fighter.ApplyKnockback(data.knockback, data.upwardPop);
            }

            if (hitFlash != null)
            {
                hitFlash.TriggerFlash();
            }

            OnHitReceived?.Invoke(data);
            return true;
        }
    }

    [Serializable]
    public struct HitData
    {
        public int damage;
        public Vector3 knockback;
        public float upwardPop;
        public float hitstopDuration;
        public float shakeIntensity;
        public Vector3 hitPoint;
    }
}
