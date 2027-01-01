using System;
using System.Collections;
using DinoBrawler.Combat;
using UnityEngine;

namespace DinoBrawler.Enemies
{
    public enum EnemyArchetype
    {
        StreetThug,
        RaptorDasher,
        HeavyBrute
    }

    /// <summary>
    /// Simple readable state-machine AI supporting the 3 MVP enemy archetypes:
    /// StreetThug (melee), RaptorDasher (telegraphed lunge), and HeavyBrute (slow heavy slam).
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    [RequireComponent(typeof(Health))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Archetype")]
        [SerializeField] private EnemyArchetype archetype = EnemyArchetype.StreetThug;
        [SerializeField] private Hitbox attackHitbox;
        [SerializeField] private HitFlash hitFlash;

        [Header("Ranges & Timing")]
        [SerializeField] private float attackRangeX = 1.6f;
        [SerializeField] private float attackRangeZ = 0.65f;
        [SerializeField] private float attackCooldown = 1.3f;
        [SerializeField] private float telegraphDuration = 0.35f;
        [SerializeField] private float attackActiveDuration = 0.2f;
        [SerializeField] private int attackDamage = 10;

        [Header("Raptor Dash")]
        [SerializeField] private float dashImpulse = 10f;

        [Header("Rewards")]
        [SerializeField] private int coinDropAmount = 10;

        public EnemyArchetype Archetype => archetype;
        public int CoinDropAmount => coinDropAmount;
        public event Action<EnemyAI> OnDefeated;

        private FighterController _fighter;
        private Health _health;
        private Transform _player;
        private bool _isAttacking;
        private float _nextAttackTime;

        private void Awake()
        {
            _fighter = GetComponent<FighterController>();
            _health = GetComponent<Health>();
            if (hitFlash == null) hitFlash = GetComponentInChildren<HitFlash>();

            ApplyArchetypeDefaults();
        }

        private void OnEnable()
        {
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleDied;
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
            }
        }

        public void SetTarget(Transform playerTransform)
        {
            _player = playerTransform;
        }

        private void Update()
        {
            if (_health.IsDead || _player == null || _isAttacking || _fighter.IsKnockedBack)
            {
                _fighter.MoveInput = Vector2.zero;
                return;
            }

            Vector3 delta = _player.position - transform.position;
            float absX = Mathf.Abs(delta.x);
            float absZ = Mathf.Abs(delta.z);

            _fighter.SetFacing(delta.x >= 0f ? 1 : -1);

            if (absX <= attackRangeX && absZ <= attackRangeZ && Time.time >= _nextAttackTime)
            {
                _fighter.MoveInput = Vector2.zero;
                StartCoroutine(AttackRoutine());
                return;
            }

            float moveX = absX > attackRangeX * 0.85f ? Mathf.Sign(delta.x) : 0f;
            float moveZ = absZ > attackRangeZ * 0.6f ? Mathf.Sign(delta.z) : 0f;
            _fighter.MoveInput = new Vector2(moveX, moveZ);
        }

        private IEnumerator AttackRoutine()
        {
            _isAttacking = true;
            _fighter.MovementLocked = true;

            // Telegraph hitflash so attacks are readable for all ages.
            if (hitFlash != null)
            {
                hitFlash.TriggerFlash();
            }
            yield return new WaitForSeconds(telegraphDuration);

            if (!_health.IsDead)
            {
                if (archetype == EnemyArchetype.RaptorDasher)
                {
                    _fighter.ApplyKnockback(new Vector3(_fighter.FacingDirection * dashImpulse, 0f, 0f));
                }

                if (attackHitbox != null)
                {
                    float hitstop = archetype == EnemyArchetype.HeavyBrute ? 0.05f : 0.025f;
                    float shake = archetype == EnemyArchetype.HeavyBrute ? 0.2f : 0.08f;
                    attackHitbox.BeginSwing(_fighter.FacingDirection, attackDamage, hitstop, shake);
                }

                yield return new WaitForSeconds(attackActiveDuration);

                if (attackHitbox != null)
                {
                    attackHitbox.EndSwing();
                }
            }

            _nextAttackTime = Time.time + attackCooldown;
            _fighter.MovementLocked = false;
            _isAttacking = false;
        }

        private void ApplyArchetypeDefaults()
        {
            switch (archetype)
            {
                case EnemyArchetype.StreetThug:
                    attackRangeX = 1.55f;
                    telegraphDuration = 0.32f;
                    attackCooldown = 1.25f;
                    attackDamage = 8;
                    coinDropAmount = 10;
                    break;
                case EnemyArchetype.RaptorDasher:
                    attackRangeX = 3.8f;
                    telegraphDuration = 0.45f;
                    attackCooldown = 1.9f;
                    attackDamage = 12;
                    coinDropAmount = 15;
                    break;
                case EnemyArchetype.HeavyBrute:
                    attackRangeX = 1.9f;
                    telegraphDuration = 0.6f;
                    attackCooldown = 2.2f;
                    attackDamage = 18;
                    coinDropAmount = 25;
                    break;
            }
        }

        private void HandleDied()
        {
            StopAllCoroutines();
            if (attackHitbox != null) attackHitbox.EndSwing();
            _fighter.MovementLocked = true;
            OnDefeated?.Invoke(this);
            Destroy(gameObject, 0.25f);
        }
    }
}
