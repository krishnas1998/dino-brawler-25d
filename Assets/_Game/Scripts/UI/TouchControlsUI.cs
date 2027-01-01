using DinoBrawler.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DinoBrawler.UI
{
    /// <summary>
    /// Floating left thumbstick handler feeding PlayerInputBridge.
    /// Attach to a full left-half transparent UI touch zone.
    /// </summary>
    public class TouchControlsUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private PlayerInputBridge inputBridge;
        [SerializeField] private RectTransform joystickBase;
        [SerializeField] private RectTransform joystickHandle;
        [SerializeField] private float maxRadius = 80f;

        private Vector2 _startPos;

        private void Start()
        {
            if (joystickBase != null)
            {
                joystickBase.gameObject.SetActive(false);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _startPos = eventData.position;
            if (joystickBase != null)
            {
                joystickBase.position = _startPos;
                joystickBase.gameObject.SetActive(true);
            }
            if (joystickHandle != null)
            {
                joystickHandle.anchoredPosition = Vector2.zero;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = eventData.position - _startPos;
            Vector2 clamped = Vector2.ClampMagnitude(delta, maxRadius);
            if (joystickHandle != null)
            {
                joystickHandle.anchoredPosition = clamped;
            }
            if (inputBridge != null)
            {
                inputBridge.SetTouchMove(clamped / maxRadius);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (joystickBase != null)
            {
                joystickBase.gameObject.SetActive(false);
            }
            if (inputBridge != null)
            {
                inputBridge.ClearTouchMove();
            }
        }
    }
}
