using DinoBrawler.CameraSystem;
using DinoBrawler.Combat;
using DinoBrawler.Core;
using DinoBrawler.Enemies;
using DinoBrawler.Player;
using UnityEngine;
using UnityEngine.UI;

namespace DinoBrawler.UI
{
    /// <summary>
    /// Updates in-game HUD elements: HP bar, Special meter, Coins, Blaster ammo, Boss HP bar, and GO arrow.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Player References")]
        [SerializeField] private Health playerHealth;
        [SerializeField] private PlayerCombat playerCombat;
        [SerializeField] private BossController stageBoss;

        [Header("UI Widgets")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Slider specialSlider;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text ammoText;
        [SerializeField] private GameObject goPromptObject;
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private Slider bossHpSlider;

        private void OnEnable()
        {
            if (playerHealth != null) playerHealth.OnHealthChanged += UpdatePlayerHp;
            if (playerCombat != null)
            {
                playerCombat.OnSpecialChanged += UpdateSpecial;
                playerCombat.OnAmmoChanged += UpdateAmmo;
            }
            if (stageBoss != null)
            {
                stageBoss.OnBossHealthChanged += UpdateBossHp;
                stageBoss.OnBossDefeated += HideBossBar;
            }
            if (BeltScrollCamera.Instance != null)
            {
                BeltScrollCamera.Instance.OnGoPromptChanged += SetGoPrompt;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnRunCoinsChanged += UpdateCoins;
                UpdateCoins(GameManager.Instance.RunCoins);
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null) playerHealth.OnHealthChanged -= UpdatePlayerHp;
            if (playerCombat != null)
            {
                playerCombat.OnSpecialChanged -= UpdateSpecial;
                playerCombat.OnAmmoChanged -= UpdateAmmo;
            }
            if (stageBoss != null)
            {
                stageBoss.OnBossHealthChanged -= UpdateBossHp;
                stageBoss.OnBossDefeated -= HideBossBar;
            }
            if (BeltScrollCamera.Instance != null)
            {
                BeltScrollCamera.Instance.OnGoPromptChanged -= SetGoPrompt;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnRunCoinsChanged -= UpdateCoins;
            }
        }

        private void Start()
        {
            SetGoPrompt(false);
            if (bossBarRoot != null) bossBarRoot.SetActive(false);
            UpdateAmmo(playerCombat != null ? playerCombat.BlasterAmmo : 0);
        }

        private void UpdatePlayerHp(int current, int max)
        {
            if (hpSlider != null)
            {
                hpSlider.maxValue = max;
                hpSlider.value = current;
            }
        }

        private void UpdateSpecial(float current, float max)
        {
            if (specialSlider != null)
            {
                specialSlider.maxValue = max;
                specialSlider.value = current;
            }
        }

        private void UpdateCoins(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = coins.ToString();
            }
        }

        private void UpdateAmmo(int ammo)
        {
            if (ammoText != null)
            {
                ammoText.gameObject.SetActive(ammo > 0);
                ammoText.text = $"AMMO: {ammo}";
            }
        }

        private void SetGoPrompt(bool visible)
        {
            if (goPromptObject != null)
            {
                goPromptObject.SetActive(visible);
            }
        }

        private void UpdateBossHp(int current, int max)
        {
            if (bossBarRoot != null && !bossBarRoot.activeSelf)
            {
                bossBarRoot.SetActive(true);
            }
            if (bossHpSlider != null)
            {
                bossHpSlider.maxValue = max;
                bossHpSlider.value = current;
            }
        }

        private void HideBossBar()
        {
            if (bossBarRoot != null)
            {
                bossBarRoot.SetActive(false);
            }
        }
    }
}
