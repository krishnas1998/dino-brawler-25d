using System;
using DinoBrawler.Combat;
using DinoBrawler.Player;
using UnityEngine;

namespace DinoBrawler.Pickups
{
    public enum PickupType
    {
        Coin,
        ArcadeSnack,
        Blaster
    }

    /// <summary>
    /// Auto-pickup item collected simply by walking over it on the 2.5D belt lane.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PickupItem : MonoBehaviour
    {
        [SerializeField] private PickupType pickupType = PickupType.Coin;
        [SerializeField] private int value = 10; // coins, heal HP, or blaster ammo count
        [SerializeField] private float bobSpeed = 3f;
        [SerializeField] private float bobHeight = 0.12f;

        /// <summary>Global event for HUD / run coin tracking when a coin is collected.</summary>
        public static event Action<int> OnCoinCollected;

        private float _baseY;

        private void Start()
        {
            _baseY = transform.position.y;
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void Update()
        {
            Vector3 pos = transform.position;
            pos.y = _baseY + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = pos;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            switch (pickupType)
            {
                case PickupType.Coin:
                    OnCoinCollected?.Invoke(value);
                    break;

                case PickupType.ArcadeSnack:
                    Health health = other.GetComponentInParent<Health>();
                    if (health != null)
                    {
                        health.Heal(value);
                    }
                    break;

                case PickupType.Blaster:
                    PlayerCombat combat = other.GetComponentInParent<PlayerCombat>();
                    if (combat != null)
                    {
                        combat.EquipBlaster(value);
                    }
                    break;
            }

            Destroy(gameObject);
        }
    }
}
