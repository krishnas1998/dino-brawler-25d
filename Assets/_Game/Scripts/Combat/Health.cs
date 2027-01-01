using System;
using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Tracks HP, invincibility frames, healing, and death events for heroes, enemies, bosses, and smashable props.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHp = 100;
        [SerializeField] private float invincibilityDuration = 0.2f;

        public int MaxHp => maxHp;
        public int CurrentHp { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsInvincible => Time.time < _invincibleUntil;

        public event Action<int, int> OnHealthChanged; // (currentHp, maxHp)
        public event Action<int, Vector3> OnDamaged;   // (damage, knockbackImpulse)
        public event Action OnDied;

        private float _invincibleUntil;

        private void Awake()
        {
            ResetHealth(maxHp);
        }

        public void ResetHealth(int newMaxHp)
        {
            maxHp = Mathf.Max(1, newMaxHp);
            CurrentHp = maxHp;
            IsDead = false;
            _invincibleUntil = 0f;
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }

        public void GrantInvincibility(float duration)
        {
            _invincibleUntil = Mathf.Max(_invincibleUntil, Time.time + duration);
        }

        public bool TakeDamage(int amount, Vector3 knockbackImpulse, bool ignoreInvincibility = false)
        {
            if (IsDead || amount <= 0)
            {
                return false;
            }

            if (!ignoreInvincibility && IsInvincible)
            {
                return false;
            }

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            _invincibleUntil = Time.time + invincibilityDuration;

            OnHealthChanged?.Invoke(CurrentHp, maxHp);
            OnDamaged?.Invoke(amount, knockbackImpulse);

            if (CurrentHp <= 0)
            {
                IsDead = true;
                OnDied?.Invoke();
            }

            return true;
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            CurrentHp = Mathf.Min(maxHp, CurrentHp + amount);
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }

        public void ReviveFull(float spawnInvincibility = 1.5f)
        {
            IsDead = false;
            CurrentHp = maxHp;
            GrantInvincibility(spawnInvincibility);
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }
    }
}
