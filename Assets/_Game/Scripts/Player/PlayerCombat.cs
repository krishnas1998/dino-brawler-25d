using System;
using System.Collections;
using DinoBrawler.Combat;
using UnityEngine;

namespace DinoBrawler.Player
{
    /// <summary>
    /// Handles player movement wiring, 3-hit auto-chained melee combo, mid-air jump kick,
    /// meter-based AOE Special with i-frames, and temporary Metal Slug-style blaster ammo.
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    [RequireComponent(typeof(PlayerInputBridge))]
    [RequireComponent(typeof(Health))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Hitbox meleeHitbox;
        [SerializeField] private Hitbox specialHitbox;
        [SerializeField] private Transform blasterMuzzle;
        [SerializeField] private GameObject blasterProjectilePrefab;

        [Header("Combo Settings")]
        [SerializeField] private int[] comboDamages = { 14, 18, 28 };
        [SerializeField] private float[] comboDurations = { 0.18f, 0.2f, 0.28f };
        [SerializeField] private float comboResetWindow = 0.55f;

        [Header("Jump Kick")]
        [SerializeField] private int jumpKickDamage = 20;
        [SerializeField] private float jumpKickDuration = 0.25f;

        [Header("Special Move")]
        [SerializeField] private float maxSpecialMeter = 100f;
        [SerializeField] private float specialGainPerHit = 12f;
        [SerializeField] private int specialDamage = 45;
        [SerializeField] private float specialDuration = 0.45f;
        [SerializeField] private float specialIFrames = 0.7f;

        public float SpecialMeter { get; private set; }
        public float MaxSpecialMeter => maxSpecialMeter;
        public int BlasterAmmo { get; private set; }
        public bool CanUseSpecial => SpecialMeter >= maxSpecialMeter;

        public event Action<float, float> OnSpecialChanged; // (current, max)
        public event Action<int> OnAmmoChanged;

        private FighterController _fighter;
        private PlayerInputBridge _input;
        private Health _health;

        private int _comboStep;
        private float _lastAttackTime;
        private bool _isAttacking;
        private int _bonusAttackDamage;

        private void Awake()
        {
            _fighter = GetComponent<FighterController>();
            _input = GetComponent<PlayerInputBridge>();
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _input.OnAttackPressed += HandleAttack;
            _input.OnJumpPressed += HandleJump;
            _input.OnSpecialPressed += HandleSpecial;
        }

        private void OnDisable()
        {
            _input.OnAttackPressed -= HandleAttack;
            _input.OnJumpPressed -= HandleJump;
            _input.OnSpecialPressed -= HandleSpecial;
        }

        private void Update()
        {
            _fighter.MoveInput = _health.IsDead ? Vector2.zero : _input.MoveInput;

            if (!_isAttacking && _comboStep > 0 && Time.time - _lastAttackTime > comboResetWindow)
            {
                _comboStep = 0;
            }
        }

        public void SetBonusAttackDamage(int bonus)
        {
            _bonusAttackDamage = Mathf.Max(0, bonus);
        }

        public void AddSpecialCharge(float amount)
        {
            SpecialMeter = Mathf.Clamp(SpecialMeter + amount, 0f, maxSpecialMeter);
            OnSpecialChanged?.Invoke(SpecialMeter, maxSpecialMeter);
        }

        public void EquipBlaster(int ammoCount)
        {
            BlasterAmmo = Mathf.Max(0, BlasterAmmo + ammoCount);
            OnAmmoChanged?.Invoke(BlasterAmmo);
        }

        private void HandleJump()
        {
            if (_health.IsDead || _isAttacking)
            {
                return;
            }

            _fighter.TryJump();
        }

        private void HandleAttack()
        {
            if (_health.IsDead || _isAttacking)
            {
                return;
            }

            if (BlasterAmmo > 0 && blasterProjectilePrefab != null && blasterMuzzle != null)
            {
                FireBlaster();
                return;
            }

            if (!_fighter.IsGrounded)
            {
                StartCoroutine(JumpKickRoutine());
                return;
            }

            StartCoroutine(MeleeComboRoutine());
        }

        private void HandleSpecial()
        {
            if (_health.IsDead || _isAttacking || !CanUseSpecial)
            {
                return;
            }

            SpecialMeter = 0f;
            OnSpecialChanged?.Invoke(SpecialMeter, maxSpecialMeter);
            StartCoroutine(SpecialRoutine());
        }

        private void FireBlaster()
        {
            BlasterAmmo = Mathf.Max(0, BlasterAmmo - 1);
            OnAmmoChanged?.Invoke(BlasterAmmo);

            GameObject proj = Instantiate(blasterProjectilePrefab, blasterMuzzle.position, Quaternion.identity);
            // Projectile scripts attach their own velocity; orient right/left using localScale.x.
            Vector3 scale = proj.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * _fighter.FacingDirection;
            proj.transform.localScale = scale;
            AddSpecialCharge(specialGainPerHit * 0.5f);
        }

        private IEnumerator MeleeComboRoutine()
        {
            _isAttacking = true;
            _fighter.MovementLocked = true;

            int step = _comboStep;
            int dmg = comboDamages[step] + _bonusAttackDamage;
            float duration = comboDurations[step];
            bool isFinisher = step == comboDamages.Length - 1;

            if (meleeHitbox != null)
            {
                meleeHitbox.BeginSwing(
                    _fighter.FacingDirection,
                    dmg,
                    isFinisher ? 0.05f : 0.025f,
                    isFinisher ? 0.22f : 0.09f
                );
            }

            yield return new WaitForSeconds(duration);

            if (meleeHitbox != null)
            {
                meleeHitbox.EndSwing();
            }

            AddSpecialCharge(specialGainPerHit);
            _lastAttackTime = Time.time;
            _comboStep = (step + 1) % comboDamages.Length;
            _fighter.MovementLocked = false;
            _isAttacking = false;
        }

        private IEnumerator JumpKickRoutine()
        {
            _isAttacking = true;

            if (meleeHitbox != null)
            {
                meleeHitbox.BeginSwing(
                    _fighter.FacingDirection,
                    jumpKickDamage + _bonusAttackDamage,
                    0.04f,
                    0.15f
                );
            }

            yield return new WaitForSeconds(jumpKickDuration);

            if (meleeHitbox != null)
            {
                meleeHitbox.EndSwing();
            }

            AddSpecialCharge(specialGainPerHit);
            _isAttacking = false;
        }

        private IEnumerator SpecialRoutine()
        {
            _isAttacking = true;
            _fighter.MovementLocked = true;
            _health.GrantInvincibility(specialIFrames);

            if (specialHitbox != null)
            {
                specialHitbox.BeginSwing(
                    _fighter.FacingDirection,
                    specialDamage + (_bonusAttackDamage * 2),
                    0.06f,
                    0.35f
                );
            }

            yield return new WaitForSeconds(specialDuration);

            if (specialHitbox != null)
            {
                specialHitbox.EndSwing();
            }

            _comboStep = 0;
            _fighter.MovementLocked = false;
            _isAttacking = false;
        }
    }
}
