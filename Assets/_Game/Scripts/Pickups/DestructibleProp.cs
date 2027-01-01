using DinoBrawler.CameraSystem;
using DinoBrawler.Combat;
using UnityEngine;

namespace DinoBrawler.Pickups
{
    /// <summary>
    /// Smashable street prop (wooden crate, oil drum) that pops out coins, snacks, or a blaster on break.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class DestructibleProp : MonoBehaviour
    {
        [Header("Loot Drop")]
        [SerializeField] private PickupItem lootPrefab;
        [SerializeField] private int dropCount = 1;
        [SerializeField] private float scatterRadius = 0.6f;

        [Header("Feedback")]
        [SerializeField] private GameObject smashVfxPrefab;
        [SerializeField] private float breakShake = 0.16f;

        private Health _health;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _health.OnDied += HandleSmashed;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleSmashed;
        }

        private void HandleSmashed()
        {
            if (BeltScrollCamera.Instance != null)
            {
                BeltScrollCamera.Instance.AddShake(breakShake);
            }

            if (smashVfxPrefab != null)
            {
                Instantiate(smashVfxPrefab, transform.position, Quaternion.identity);
            }

            if (lootPrefab != null)
            {
                for (int i = 0; i < dropCount; i++)
                {
                    Vector2 offset = Random.insideUnitCircle * scatterRadius;
                    Vector3 dropPos = transform.position + new Vector3(offset.x, 0.35f, offset.y);
                    Instantiate(lootPrefab, dropPos, Quaternion.identity);
                }
            }

            Destroy(gameObject);
        }
    }
}
