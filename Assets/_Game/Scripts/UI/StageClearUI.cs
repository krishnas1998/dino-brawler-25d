using DinoBrawler.Combat;
using DinoBrawler.Core;
using DinoBrawler.Enemies;
using DinoBrawler.Monetization;
using UnityEngine;
using UnityEngine.UI;

namespace DinoBrawler.UI
{
    /// <summary>
    /// Handles KO / Revive and Stage Clear / 2x Coins overlays.
    /// Always displays an explicit Skip / No Thanks button beside every rewarded ad prompt.
    /// </summary>
    public class StageClearUI : MonoBehaviour
    {
        [Header("Scene Links")]
        [SerializeField] private Health playerHealth;
        [SerializeField] private BossController stageBoss;

        [Header("KO / Revive Panel")]
        [SerializeField] private GameObject koPanel;
        [SerializeField] private Button watchReviveButton;

        [Header("Stage Clear Panel")]
        [SerializeField] private GameObject stageClearPanel;
        [SerializeField] private Text summaryCoinsText;
        [SerializeField] private Button watchDoubleCoinsButton;

        private void OnEnable()
        {
            if (playerHealth != null) playerHealth.OnDied += ShowKoPanel;
            if (stageBoss != null) stageBoss.OnBossDefeated += ShowStageClearPanel;
        }

        private void OnDisable()
        {
            if (playerHealth != null) playerHealth.OnDied -= ShowKoPanel;
            if (stageBoss != null) stageBoss.OnBossDefeated -= ShowStageClearPanel;
        }

        private void Start()
        {
            if (koPanel != null) koPanel.SetActive(false);
            if (stageClearPanel != null) stageClearPanel.SetActive(false);
        }

        private void ShowKoPanel()
        {
            Time.timeScale = 0f;
            if (koPanel != null) koPanel.SetActive(true);

            bool canRevive = GameManager.Instance != null
                && !GameManager.Instance.UsedReviveThisRun
                && AdManager.Instance != null
                && AdManager.Instance.IsReviveAdReady();

            if (watchReviveButton != null)
            {
                watchReviveButton.gameObject.SetActive(canRevive);
            }
        }

        private void ShowStageClearPanel()
        {
            Time.timeScale = 0f;
            if (stageClearPanel != null) stageClearPanel.SetActive(true);

            int runCoins = GameManager.Instance != null ? GameManager.Instance.RunCoins : 0;
            if (summaryCoinsText != null)
            {
                summaryCoinsText.text = $"Coins Earned: {runCoins}";
            }

            bool canDouble = GameManager.Instance != null
                && !GameManager.Instance.UsedDoubleCoinsThisStage
                && runCoins > 0
                && AdManager.Instance != null
                && AdManager.Instance.IsDoubleCoinsAdReady();

            if (watchDoubleCoinsButton != null)
            {
                watchDoubleCoinsButton.gameObject.SetActive(canDouble);
            }
        }

        // Hooked to UI button: "Watch Ad to Continue"
        public void OnClickWatchRevive()
        {
            if (AdManager.Instance == null)
            {
                OnClickSkipToMenu();
                return;
            }

            AdManager.Instance.ShowReviveRewardedAd(
                onRewardEarned: () =>
                {
                    if (GameManager.Instance != null) GameManager.Instance.MarkReviveUsed();
                    if (koPanel != null) koPanel.SetActive(false);
                    Time.timeScale = 1f;
                    if (playerHealth != null) playerHealth.ReviveFull(spawnInvincibility: 2f);
                },
                onClosedOrFailed: OnClickSkipToMenu
            );
        }

        // Hooked to UI button: "Watch Ad for 2x Coins"
        public void OnClickWatchDoubleCoins()
        {
            if (AdManager.Instance == null || GameManager.Instance == null)
            {
                OnClickContinueFromClear();
                return;
            }

            AdManager.Instance.ShowDoubleCoinsRewardedAd(
                onRewardEarned: () =>
                {
                    GameManager.Instance.DoubleRunCoinsAndCommit();
                    GameManager.Instance.ReturnToMainMenu();
                },
                onClosedOrFailed: OnClickContinueFromClear
            );
        }

        // Hooked to explicit "Skip / No Thanks" button on Stage Clear panel.
        public void OnClickContinueFromClear()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CommitRunCoins(advanceStage: true);
                GameManager.Instance.ReturnToMainMenu();
            }
        }

        // Hooked to explicit "No Thanks / Menu" button on KO panel.
        public void OnClickSkipToMenu()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CommitRunCoins(advanceStage: false);
                GameManager.Instance.ReturnToMainMenu();
            }
        }
    }
}
