using System;
using System.Collections.Generic;
using DinoBrawler.CameraSystem;
using UnityEngine;

namespace DinoBrawler.Enemies
{
    /// <summary>
    /// Locks the BeltScrollCamera when the player enters a zone, spawns enemies,
    /// and unlocks the camera with a "GO ->" arrow once every enemy is defeated.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WaveTrigger : MonoBehaviour
    {
        [Serializable]
        public struct SpawnEntry
        {
            public EnemyAI enemyPrefab;
            public Vector3 localOffset;
        }

        [Header("Encounter Setup")]
        [SerializeField] private float cameraLockX;
        [SerializeField] private SpawnEntry[] spawns;

        public bool IsTriggered { get; private set; }
        public bool IsCleared { get; private set; }

        public event Action OnWaveStarted;
        public event Action OnWaveCleared;

        private readonly List<EnemyAI> _aliveEnemies = new List<EnemyAI>();

        private void Reset()
        {
            cameraLockX = transform.position.x;
            Collider col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsTriggered || !other.CompareTag("Player"))
            {
                return;
            }

            StartWave(other.transform);
        }

        public void StartWave(Transform player)
        {
            IsTriggered = true;

            if (BeltScrollCamera.Instance != null)
            {
                float lockPos = Mathf.Approximately(cameraLockX, 0f) ? transform.position.x : cameraLockX;
                BeltScrollCamera.Instance.LockAt(lockPos);
            }

            OnWaveStarted?.Invoke();

            foreach (SpawnEntry entry in spawns)
            {
                if (entry.enemyPrefab == null) continue;
                Vector3 spawnPos = transform.position + entry.localOffset;
                EnemyAI enemy = Instantiate(entry.enemyPrefab, spawnPos, Quaternion.identity);
                enemy.SetTarget(player);
                enemy.OnDefeated += HandleEnemyDefeated;
                _aliveEnemies.Add(enemy);
            }

            if (_aliveEnemies.Count == 0)
            {
                ClearWave();
            }
        }

        private void HandleEnemyDefeated(EnemyAI enemy)
        {
            enemy.OnDefeated -= HandleEnemyDefeated;
            _aliveEnemies.Remove(enemy);

            if (_aliveEnemies.Count == 0 && !IsCleared)
            {
                ClearWave();
            }
        }

        private void ClearWave()
        {
            IsCleared = true;
            if (BeltScrollCamera.Instance != null)
            {
                BeltScrollCamera.Instance.UnlockAndPromptGo();
            }
            OnWaveCleared?.Invoke();
        }
    }
}
