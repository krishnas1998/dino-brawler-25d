using DinoBrawler.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DinoBrawler.UI
{
    /// <summary>
    /// Main Menu screen for starting Stage 01, toggling sound, and buying HP / Attack / Special upgrades.
    /// </summary>
    public class MainMenuUpgradeUI : MonoBehaviour
    {
        [Header("Currency")]
        [SerializeField] private Text coinsText;

        [Header("HP Upgrade")]
        [SerializeField] private Text hpLabelText;
        [SerializeField] private Button hpBuyButton;

        [Header("Attack Upgrade")]
        [SerializeField] private Text attackLabelText;
        [SerializeField] private Button attackBuyButton;

        [Header("Special Upgrade")]
        [SerializeField] private Text specialLabelText;
        [SerializeField] private Button specialBuyButton;

        [Header("Audio")]
        [SerializeField] private Text soundButtonText;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSaveDataChanged += Refresh;
                Refresh(GameManager.Instance.Data);
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnSaveDataChanged -= Refresh;
            }
        }

        public void OnClickPlay() => GameManager.Instance?.StartStage01();
        public void OnClickBuyHp() => GameManager.Instance?.TryBuyUpgrade(UpgradeStat.Hp);
        public void OnClickBuyAttack() => GameManager.Instance?.TryBuyUpgrade(UpgradeStat.Attack);
        public void OnClickBuySpecial() => GameManager.Instance?.TryBuyUpgrade(UpgradeStat.Special);
        public void OnClickToggleSound() => GameManager.Instance?.ToggleSound();

        private void Refresh(SaveData data)
        {
            if (data == null || GameManager.Instance == null)
            {
                return;
            }

            if (coinsText != null) coinsText.text = $"Coins: {data.coins}";

            UpdateUpgradeRow(UpgradeStat.Hp, "HP", data.hpLevel, hpLabelText, hpBuyButton, data.coins);
            UpdateUpgradeRow(UpgradeStat.Attack, "Attack", data.attackLevel, attackLabelText, attackBuyButton, data.coins);
            UpdateUpgradeRow(UpgradeStat.Special, "Special", data.specialLevel, specialLabelText, specialBuyButton, data.coins);

            if (soundButtonText != null)
            {
                soundButtonText.text = data.soundEnabled ? "Sound: ON" : "Sound: OFF";
            }
        }

        private static void UpdateUpgradeRow(UpgradeStat stat, string label, int level, Text textField, Button button, int coins)
        {
            int cost = GameManager.Instance.GetUpgradeCost(stat);
            if (textField != null)
            {
                textField.text = $"{label} Lv.{level} ({cost}c)";
            }
            if (button != null)
            {
                button.interactable = coins >= cost;
            }
        }
    }
}
