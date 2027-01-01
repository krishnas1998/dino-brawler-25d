using System;
using System.Collections;
using DinoBrawler.CameraSystem;
using DinoBrawler.Combat;
using UnityEngine;

namespace DinoBrawler.Enemies
{
    /// <summary>
    /// Stage 01 Mech-Dino Hybrid Boss with two telegraphed attack patterns:
    /// 1) Charge Dash across the belt lane
    /// 2) Ground Stomp shockwave with screen shake
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    [RequireComponent(typeof(Health))]
    public class BossController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Hitbox chargeHitbox;
        [SerializeField] private Hitbox stompHitbox;
        [SerializeField] private HitFlash hitFlash;

        [Header("Pattern Settings")]
        [SerializeField] private float decisionCooldown = 1.8f;
        [SerializeField] private float telegraphDuration = 0.65f;
        [SerializeField] private float chargeSpeedImpulse = 13f;
        [SerializeField] private int chargeDamage = 18;
        [SerializeField] private int stompDamage = 22;
        [SerializeField] private float stompShake = 0.35f;

        public event Action<int, int> OnBossHealthChanged; // (current, max)
        public event Action OnBossDefeated;

        private FighterController _fighter;
        private Health _health;
        private Transform _player;
        private bool _isActing;
        private bool _useChargeNext = true;
        private float _nextActionTime;

        private void Awake()
        {
            _fighter = GetComponent<FighterController>();
            _health = GetComponent<Health>();
            if (hitFlash == null) hitFlash = GetComponentInChildren<HitFlash>();
        }

        private void OnEnable()
        {
            _health.OnHealthChanged += HandleHealthChanged;
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            _health.OnHealthChanged -= HandleHealthChanged;
            _health.OnDied -= HandleDied;
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
            }
            _nextActionTime = Time.time + 1f;
        }

        public void SetTarget(Transform playerTransform)
        {
            _player = playerTransform;
        }

        private void Update()
        {
            if (_health.IsDead || _player == null || _isActing)
            {
                _fighter.MoveInput = Vector2.zero;
                return;
            }

            Vector3 delta = _player.position - transform.position;
            _fighter.SetFacing(delta.x >= 0f ? 1 : -1);

            // Slowly stalk player along Z and maintain mid-range on X.
            float moveX = Mathf.Abs(delta.x) > 3.5f ? Mathf.Sign(delta.x) * 0.6f : 0f;
            float moveZ = Mathf.Abs(delta.z) > 0.5f ? Mathf.Sign(delta.z) * 0.65f : 0f;
            _fighter.MoveInput = new Vector2(moveX, moveZ);

            if (Time.time >= _nextActionTime)
            {
                if (_useChargeNext)
                {
                    StartCoroutine(ChargeRoutine());
                }
                else
                {
                    StartCoroutine(StompRoutine());
                }
                _useChargeNext = !_useChargeNext;
            }
        }

        private IEnumerator ChargeRoutine()
        {
            _isActing = true;
            _fighter.MovementLocked = true;

            if (hitFlash != null) hitFlash.TriggerFlash();
            yield return new WaitForSeconds(telegraphDuration);

            if (!_health.IsDead)
            {
                _fighter.ApplyKnockback(new Vector3(_fighter.FacingDirection * chargeSpeedImpulse, 0f, 0f));
                if (chargeHitbox != null)
                {
                    chargeHitbox.BeginSwing(_fighter.FacingDirection, chargeDamage, 0.05f, 0.2f);
                }

                yield return new WaitForSeconds(0.45f);

                if (chargeHitbox != null)
                {
                    chargeHitbox.EndSwing();
                }
            }

            _nextActionTime = Time.time + decisionCooldown;
            _fighter.MovementLocked = false;
            _isActing = false;
        }

        private IEnumerator StompRoutine()
        {
            _isActing = true;
            _fighter.MovementLocked = true;

            if (hitFlash != null) hitFlash.TriggerFlash();
            yield return new WaitForSeconds(telegraphDuration);

            if (!_health.IsDead)
            {
                if (stompHitbox != null)
                {
                    stompHitbox.BeginSwing(_fighter.FacingDirection, stompDamage, 0.06f, stompShake);
                }

                if (BeltScrollCamera.Instance != null)
                {
                    BeltScrollCamera.Instance.AddShake(stompShake);
                }

                yield return new WaitForSeconds(0.35f);

                if (stompHitbox != null)
                {
                    stompHitbox.EndSwing();
                }
            }

            _nextActionTime = Time.time + decisionCooldown;
            _fighter.MovementLocked = false;
            _isActing = false;
        }

        private void HandleHealthChanged(int current, int max)
        {
            OnBossHealthChanged?.Invoke(current, max);
        }

        private void HandleDied()
        {
            StopAllCoroutines();
            if (chargeHitbox != null) chargeHitbox.EndSwing();
            if (stompHitbox != null) stompHitbox.EndSwing();
            _fighter.MovementLocked = true;
            OnBossDefeated?.Invoke();
            Destroy(gameObject, 0.5f);
        }
    }
}
