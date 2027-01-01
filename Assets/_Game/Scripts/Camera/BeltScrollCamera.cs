using System;
using UnityEngine;

namespace DinoBrawler.CameraSystem
{
    /// <summary>
    /// 2.5D belt-scroller camera that follows the player on X, locks during wave encounters,
    /// fires a "GO ->" event on unlock, and applies damped screen-shake impulses.
    /// </summary>
    public class BeltScrollCamera : MonoBehaviour
    {
        public static BeltScrollCamera Instance { get; private set; }

        [Header("Follow")]
        [SerializeField] private Transform target;
        [SerializeField] private float followOffsetX = 1.5f;
        [SerializeField] private float smoothSpeed = 6f;
        [SerializeField] private float stageMinX = 0f;
        [SerializeField] private float stageMaxX = 60f;
        [SerializeField] private bool preventBacktracking = true;

        [Header("Shake")]
        [SerializeField] private float shakeDecay = 8f;

        public bool IsLocked { get; private set; }
        public float LockedX { get; private set; }

        /// <summary>Fired with true when a wave clears and the player should advance right.</summary>
        public event Action<bool> OnGoPromptChanged;

        private float _currentBaseX;
        private float _baseY;
        private float _baseZ;
        private float _shakeIntensity;
        private bool _goPromptVisible;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Vector3 pos = transform.position;
            _currentBaseX = pos.x;
            _baseY = pos.y;
            _baseZ = pos.z;
        }

        private void LateUpdate()
        {
            if (target != null)
            {
                float desiredX = IsLocked
                    ? LockedX
                    : Mathf.Clamp(target.position.x + followOffsetX, stageMinX, stageMaxX);

                if (!IsLocked && preventBacktracking)
                {
                    desiredX = Mathf.Max(_currentBaseX, desiredX);
                }

                _currentBaseX = Mathf.Lerp(_currentBaseX, desiredX, smoothSpeed * Time.unscaledDeltaTime);

                // Hide the GO arrow once the player starts advancing past the lock point.
                if (_goPromptVisible && !IsLocked && target.position.x > LockedX + 2.5f)
                {
                    SetGoPrompt(false);
                }
            }

            Vector3 shakeOffset = Vector3.zero;
            if (_shakeIntensity > 0.001f)
            {
                Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * _shakeIntensity;
                shakeOffset = new Vector3(randomCircle.x, randomCircle.y, 0f);
                _shakeIntensity = Mathf.Lerp(_shakeIntensity, 0f, shakeDecay * Time.unscaledDeltaTime);
            }
            else
            {
                _shakeIntensity = 0f;
            }

            transform.position = new Vector3(_currentBaseX, _baseY, _baseZ) + shakeOffset;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void LockAt(float lockX)
        {
            IsLocked = true;
            LockedX = Mathf.Clamp(lockX, stageMinX, stageMaxX);
            SetGoPrompt(false);
        }

        public void UnlockAndPromptGo()
        {
            IsLocked = false;
            SetGoPrompt(true);
        }

        public void AddShake(float intensity)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        }

        private void SetGoPrompt(bool visible)
        {
            if (_goPromptVisible == visible)
            {
                return;
            }
            _goPromptVisible = visible;
            OnGoPromptChanged?.Invoke(visible);
        }
    }
}
