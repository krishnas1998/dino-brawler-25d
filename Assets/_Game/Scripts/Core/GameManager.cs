using System;
using DinoBrawler.Pickups;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DinoBrawler.Core
{
    public enum UpgradeStat
    {
        Hp,
        Attack,
        Special
    }

    /// <summary>
    /// Persistent singleton holding SaveData, current run coins, upgrade purchasing, and scene transitions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string stage01Scene = "Stage_01";

        [Header("Upgrade Economy")]
        [SerializeField] private int baseUpgradeCost = 50;
        [SerializeField] private int costPerLevel = 40;
        [SerializeField] private int maxUpgradeLevel = 10;

        public SaveData Data { get; private set; }
        public int RunCoins { get; private set; }
        public bool UsedReviveThisRun { get; private set; }
        public bool UsedDoubleCoinsThisStage { get; private set; }

        public event Action<int> OnRunCoinsChanged;
        public event Action<SaveData> OnSaveDataChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Data = SaveSystem.Load();
            AudioListener.volume = Data.soundEnabled ? 1f : 0f;
        }

        private void OnEnable()
        {
            PickupItem.OnCoinCollected += AddRunCoins;
        }

        private void OnDisable()
        {
            PickupItem.OnCoinCollected -= AddRunCoins;
        }

        public void StartStage01()
        {
            RunCoins = 0;
            UsedReviveThisRun = false;
            UsedDoubleCoinsThisStage = false;
            OnRunCoinsChanged?.Invoke(RunCoins);
            SceneManager.LoadScene(stage01Scene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }

        public void AddRunCoins(int amount)
        {
            if (amount <= 0) return;
            RunCoins += amount;
            OnRunCoinsChanged?.Invoke(RunCoins);
        }

        public void MarkReviveUsed()
        {
            UsedReviveThisRun = true;
        }

        public void DoubleRunCoinsAndCommit()
        {
            if (UsedDoubleCoinsThisStage) return;
            UsedDoubleCoinsThisStage = true;
            CommitRunCoins(RunCoins * 2, advanceStage: false);
        }

        public void CommitRunCoins(int overrideTotal = -1, bool advanceStage = true)
        {
            int coinsToAdd = overrideTotal >= 0 ? overrideTotal : RunCoins;
            if (coinsToAdd > 0)
            {
                Data.coins += coinsToAdd;
                RunCoins = 0;
                OnRunCoinsChanged?.Invoke(RunCoins);
            }

            if (advanceStage)
            {
                Data.highestStage = Mathf.Max(Data.highestStage, 2);
            }

            SaveSystem.Save(Data);
            OnSaveDataChanged?.Invoke(Data);
        }

        public int GetUpgradeLevel(UpgradeStat stat)
        {
            return stat switch
            {
                UpgradeStat.Hp => Data.hpLevel,
                UpgradeStat.Attack => Data.attackLevel,
                UpgradeStat.Special => Data.specialLevel,
                _ => 1
            };
        }

        public int GetUpgradeCost(UpgradeStat stat)
        {
            int level = GetUpgradeLevel(stat);
            return baseUpgradeCost + ((level - 1) * costPerLevel);
        }

        public bool TryBuyUpgrade(UpgradeStat stat)
        {
            int currentLevel = GetUpgradeLevel(stat);
            if (currentLevel >= maxUpgradeLevel)
            {
                return false;
            }

            int cost = GetUpgradeCost(stat);
            if (Data.coins < cost)
            {
                return false;
            }

            Data.coins -= cost;
            switch (stat)
            {
                case UpgradeStat.Hp:
                    Data.hpLevel++;
                    break;
                case UpgradeStat.Attack:
                    Data.attackLevel++;
                    break;
                case UpgradeStat.Special:
                    Data.specialLevel++;
                    break;
            }

            SaveSystem.Save(Data);
            OnSaveDataChanged?.Invoke(Data);
            return true;
        }

        public void ToggleSound()
        {
            Data.soundEnabled = !Data.soundEnabled;
            AudioListener.volume = Data.soundEnabled ? 1f : 0f;
            SaveSystem.Save(Data);
            OnSaveDataChanged?.Invoke(Data);
        }
    }
}
