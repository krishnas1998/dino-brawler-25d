using System.Collections.Generic;
using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Active attack volume that applies damage once per swing using generous 2.5D Z-depth tolerance.
    /// </summary>
    public class Hitbox : MonoBehaviour
    {
        [Header("Targeting")]
        [SerializeField] private Faction attackerFaction = Faction.Player;
        [SerializeField] private float depthTolerance = 0.75f;
        [SerializeField] private Vector3 boxSize = new Vector3(1.4f, 1.4f, 1.4f);
        [SerializeField] private LayerMask targetLayers = ~0;

        [Header("Default Hit Values")]
        [SerializeField] private int damage = 15;
        [SerializeField] private float knockbackForceX = 4.5f;
        [SerializeField] private float upwardPop = 0f;
        [SerializeField] private float hitstopDuration = 0.035f;
        [SerializeField] private float shakeIntensity = 0.12f;

        private readonly HashSet<Hurtbox> _hitThisSwing = new HashSet<Hurtbox>();
        private readonly Collider[] _overlapBuffer = new Collider[16];
        private bool _isActive;
        private int _facingDirection = 1;

        public void BeginSwing(int facingDirection, int? overrideDamage = null, float? overrideHitstop = null, float? overrideShake = null)
        {
            _hitThisSwing.Clear();
            _facingDirection = facingDirection >= 0 ? 1 : -1;
            if (overrideDamage.HasValue) damage = overrideDamage.Value;
            if (overrideHitstop.HasValue) hitstopDuration = overrideHitstop.Value;
            if (overrideShake.HasValue) shakeIntensity = overrideShake.Value;
            _isActive = true;
            CheckOverlaps();
        }

        public void EndSwing()
        {
            _isActive = false;
            _hitThisSwing.Clear();
        }

        private void FixedUpdate()
        {
            if (_isActive)
            {
                CheckOverlaps();
            }
        }

        private void CheckOverlaps()
        {
            Vector3 center = transform.position;
            Vector3 halfExtents = boxSize * 0.5f;
            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, _overlapBuffer, transform.rotation, targetLayers, QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                Hurtbox hurtbox = _overlapBuffer[i].GetComponent<Hurtbox>();
                if (hurtbox == null || _hitThisSwing.Contains(hurtbox))
                {
                    continue;
                }

                if (!CanHitFaction(attackerFaction, hurtbox.Faction))
                {
                    continue;
                }

                // Generous arcade Z-depth check so hits feel forgiving on a 2.5D lane.
                float zDiff = Mathf.Abs(transform.position.z - hurtbox.transform.position.z);
                if (zDiff > depthTolerance)
                {
                    continue;
                }

                _hitThisSwing.Add(hurtbox);

                HitData data = new HitData
                {
                    damage = damage,
                    knockback = new Vector3(_facingDirection * knockbackForceX, 0f, 0f),
                    upwardPop = upwardPop,
                    hitstopDuration = hitstopDuration,
                    shakeIntensity = shakeIntensity,
                    hitPoint = hurtbox.transform.position
                };

                if (hurtbox.ReceiveHit(data))
                {
                    if (hitstopDuration > 0f && HitstopController.Instance != null)
                    {
                        HitstopController.Instance.Trigger(hitstopDuration);
                    }
                    if (shakeIntensity > 0f && CameraSystem.BeltScrollCamera.Instance != null)
                    {
                        CameraSystem.BeltScrollCamera.Instance.AddShake(shakeIntensity);
                    }
                }
            }
        }

        private static bool CanHitFaction(Faction attacker, Faction target)
        {
            if (attacker == target) return false;
            if (attacker == Faction.Player) return target == Faction.Enemy || target == Faction.Prop;
            if (attacker == Faction.Enemy) return target == Faction.Player;
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.45f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(Vector3.zero, boxSize);
        }
    }
}
