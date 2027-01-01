using System.Collections;
using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Unscaled brief freeze-frame (hitstop) manager for punchy arcade combat feel.
    /// </summary>
    public class HitstopController : MonoBehaviour
    {
        public static HitstopController Instance { get; private set; }

        private Coroutine _activeRoutine;
        private float _savedTimeScale = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Trigger(float durationSeconds)
        {
            if (durationSeconds <= 0f)
            {
                return;
            }

            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
            }
            else
            {
                _savedTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            }

            _activeRoutine = StartCoroutine(HitstopRoutine(durationSeconds));
        }

        private IEnumerator HitstopRoutine(float durationSeconds)
        {
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(durationSeconds);
            Time.timeScale = _savedTimeScale;
            _activeRoutine = null;
        }

        private void OnDisable()
        {
            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
                _activeRoutine = null;
                Time.timeScale = _savedTimeScale;
            }
        }
    }
}
