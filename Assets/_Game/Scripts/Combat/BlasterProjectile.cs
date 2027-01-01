using DinoBrawler.Combat;
using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Simple horizontal projectile fired by the temporary Metal Slug-style Blaster pickup.
    /// Reads facing direction from localScale.x (set by PlayerCombat.FireBlaster).
    /// </summary>
    public class BlasterProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 16f;
        [SerializeField] private float maxLifetime = 1.6f;
        [SerializeField] private int damage = 24;
        [SerializeField] private float knockbackForceX = 3.5f;
        [SerializeField] private float depthTolerance = 0.8f;

        private float _direction;
        private float _spawnTime;

        private void Start()
        {
            _direction = transform.localScale.x >= 0f ? 1f : -1f;
            _spawnTime = Time.time;
        }

        private void Update()
        {
            transform.position += Vector3.right * (_direction * speed * Time.deltaTime);

            if (Time.time - _spawnTime >= maxLifetime)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Hurtbox hurtbox = other.GetComponent<Hurtbox>();
            if (hurtbox == null || hurtbox.Faction == Faction.Player)
            {
                return;
            }

            float zDiff = Mathf.Abs(transform.position.z - hurtbox.transform.position.z);
            if (zDiff > depthTolerance)
            {
                return;
            }

            HitData data = new HitData
            {
                damage = damage,
                knockback = new Vector3(_direction * knockbackForceX, 0f, 0f),
                hitstopDuration = 0.02f,
                shakeIntensity = 0.08f,
                hitPoint = transform.position
            };

            if (hurtbox.ReceiveHit(data))
            {
                Destroy(gameObject);
            }
        }
    }
}
