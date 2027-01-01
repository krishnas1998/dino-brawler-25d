using System;
using System.IO;
using UnityEngine;

namespace DinoBrawler.Core
{
    [Serializable]
    public class SaveData
    {
        public int coins;
        public int hpLevel = 1;
        public int attackLevel = 1;
        public int specialLevel = 1;
        public int highestStage = 1;
        public bool soundEnabled = true;
    }

    /// <summary>
    /// Offline-first JSON persistence stored at Application.persistentDataPath/save.json.
    /// Zero backend, zero login, and child-safe (no personal data collected).
    /// </summary>
    public static class SaveSystem
    {
        private const string FileName = "save.json";

        private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                {
                    return new SaveData();
                }

                string json = File.ReadAllText(SavePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                return data ?? new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load save data, using defaults. {e.Message}");
                return new SaveData();
            }
        }

        public static void Save(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            try
            {
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Failed to write save data: {e.Message}");
            }
        }

        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
    }
}
