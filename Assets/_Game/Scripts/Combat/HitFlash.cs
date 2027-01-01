using System.Collections;
using UnityEngine;

namespace DinoBrawler.Combat
{
    /// <summary>
    /// Flashes renderers briefly with a bright comic tint whenever the entity takes a hit.
    /// Uses MaterialPropertyBlock so materials are never duplicated at runtime.
    /// </summary>
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] private Renderer[] targetRenderers;
        [SerializeField] private Color flashColor = new Color(1f, 0.96f, 0.65f, 1f);
        [SerializeField] private float flashDuration = 0.08f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private MaterialPropertyBlock _propBlock;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
            if (targetRenderers == null || targetRenderers.Length == 0)
            {
                targetRenderers = GetComponentsInChildren<Renderer>();
            }
        }

        public void TriggerFlash()
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }
            _flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            ApplyColor(flashColor);
            yield return new WaitForSecondsRealtime(flashDuration);
            ClearOverride();
            _flashRoutine = null;
        }

        private void ApplyColor(Color color)
        {
            foreach (Renderer r in targetRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, color);
                _propBlock.SetColor(ColorId, color);
                r.SetPropertyBlock(_propBlock);
            }
        }

        private void ClearOverride()
        {
            foreach (Renderer r in targetRenderers)
            {
                if (r == null) continue;
                r.SetPropertyBlock(null);
            }
        }
    }
}
