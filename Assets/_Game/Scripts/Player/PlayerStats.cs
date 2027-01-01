using DinoBrawler.Combat;
using DinoBrawler.Core;
using UnityEngine;

namespace DinoBrawler.Player
{
    /// <summary>
    /// Applies saved upgrade levels (HP, Attack, Special) onto the player prefab when a stage loads.
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PlayerCombat))]
    public class PlayerStats : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private int baseMaxHp = 100;
        [SerializeField] private int hpPerLevel = 20;
        [SerializeField] private int attackBonusPerLevel = 4;
        [SerializeField] private float specialStartBonusPerLevel = 8f;

        private void Start()
        {
            ApplyUpgrades();
        }

        public void ApplyUpgrades()
        {
            if (GameManager.Instance == null || GameManager.Instance.Data == null)
            {
                return;
            }

            SaveData data = GameManager.Instance.Data;

            Health health = GetComponent<Health>();
            int scaledHp = baseMaxHp + ((data.hpLevel - 1) * hpPerLevel);
            health.ResetHealth(scaledHp);

            PlayerCombat combat = GetComponent<PlayerCombat>();
            int bonusDamage = (data.attackLevel - 1) * attackBonusPerLevel;
            combat.SetBonusAttackDamage(bonusDamage);

            float startingSpecial = (data.specialLevel - 1) * specialStartBonusPerLevel;
            if (startingSpecial > 0f)
            {
                combat.AddSpecialCharge(startingSpecial);
            }
        }
    }
}
