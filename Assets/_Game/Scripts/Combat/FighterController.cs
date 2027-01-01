using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Shared 2.5D belt-scroller movement controller for both the hero and enemies.
    /// Moves on a constrained X-Z ground plane with vertical Y jumping and knockback decay.
    /// </summary>
    public class FighterController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeedX = 6.5f;
        [SerializeField] private float moveSpeedZ = 4.2f;
        [SerializeField] private float jumpVelocity = 9.5f;
        [SerializeField] private float gravity = -26f;

        [Header("Lane Bounds")]
        [SerializeField] private float groundY = 0f;
        [SerializeField] private float minZ = -2.8f;
        [SerializeField] private float maxZ = 2.8f;
        [SerializeField] private bool clampToCameraX = true;
        [SerializeField] private float minX = -50f;
        [SerializeField] private float maxX = 200f;

        [Header("Knockback")]
        [SerializeField] private float knockbackDamping = 12f;

        [Header("Visuals")]
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Transform shadowBlob;
        [SerializeField] private float shadowBaseScale = 1f;
        [SerializeField] private float shadowMinScale = 0.45f;

        public int FacingDirection { get; private set; } = 1; // 1 = right, -1 = left
        public bool IsGrounded { get; private set; } = true;
        public bool IsKnockedBack => _knockbackVelocity.sqrMagnitude > 0.04f;
        public bool MovementLocked { get; set; }
        public Vector2 MoveInput { get; set; }
        public float GroundY => groundY;

        private float _verticalVelocity;
        private Vector3 _knockbackVelocity;

        private void Awake()
        {
            if (modelRoot == null)
            {
                modelRoot = transform;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector3 pos = transform.position;

            // Apply horizontal input unless locked or recovering from strong knockback.
            if (!MovementLocked && !IsKnockedBack)
            {
                float vx = MoveInput.x * moveSpeedX;
                float vz = MoveInput.y * moveSpeedZ;
                pos.x += vx * dt;
                pos.z += vz * dt;

                if (Mathf.Abs(MoveInput.x) > 0.05f)
                {
                    SetFacing(MoveInput.x > 0f ? 1 : -1);
                }
            }

            // Apply knockback impulse with exponential decay.
            if (_knockbackVelocity.sqrMagnitude > 0.0001f)
            {
                pos.x += _knockbackVelocity.x * dt;
                pos.z += _knockbackVelocity.z * dt;
                _knockbackVelocity = Vector3.Lerp(_knockbackVelocity, Vector3.zero, knockbackDamping * dt);
            }

            // Apply vertical jump / gravity physics.
            if (!IsGrounded || _verticalVelocity > 0f)
            {
                _verticalVelocity += gravity * dt;
                pos.y += _verticalVelocity * dt;

                if (pos.y <= groundY)
                {
                    pos.y = groundY;
                    _verticalVelocity = 0f;
                    IsGrounded = true;
                }
            }
            else
            {
                pos.y = groundY;
            }

            // Clamp to walkable belt-scrolling lane.
            pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
            if (clampToCameraX)
            {
                pos.x = Mathf.Clamp(pos.x, minX, maxX);
            }

            transform.position = pos;
            UpdateShadowBlob(pos);
        }

        public void TryJump()
        {
            if (!IsGrounded || MovementLocked || IsKnockedBack)
            {
                return;
            }

            _verticalVelocity = jumpVelocity;
            IsGrounded = false;
        }

        public void ApplyKnockback(Vector3 impulse, float upwardPop = 0f)
        {
            _knockbackVelocity = new Vector3(impulse.x, 0f, impulse.z);
            if (upwardPop > 0f)
            {
                _verticalVelocity = Mathf.Max(_verticalVelocity, upwardPop);
                IsGrounded = false;
            }
        }

        public void SetFacing(int direction)
        {
            if (direction == 0)
            {
                return;
            }

            FacingDirection = direction > 0 ? 1 : -1;
            if (modelRoot != null)
            {
                Vector3 scale = modelRoot.localScale;
                scale.x = Mathf.Abs(scale.x) * FacingDirection;
                modelRoot.localScale = scale;
            }
        }

        public void SetHorizontalBounds(float left, float right)
        {
            minX = left;
            maxX = right;
            clampToCameraX = true;
        }

        public void SetLaneBounds(float backZ, float frontZ)
        {
            minZ = Mathf.Min(backZ, frontZ);
            maxZ = Mathf.Max(backZ, frontZ);
        }

        private void UpdateShadowBlob(Vector3 currentPos)
        {
            if (shadowBlob == null)
            {
                return;
            }

            shadowBlob.position = new Vector3(currentPos.x, groundY + 0.02f, currentPos.z);
            float height = Mathf.Max(0f, currentPos.y - groundY);
            float t = Mathf.Clamp01(height / 3f);
            float scale = Mathf.Lerp(shadowBaseScale, shadowMinScale, t);
            shadowBlob.localScale = new Vector3(scale, 1f, scale);
        }
    }
}
