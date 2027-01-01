using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DinoBrawler.Player
{
    /// <summary>
    /// Unified input bridge supporting mobile touch UI callbacks and keyboard/gamepad fallback in the Unity Editor.
    /// </summary>
    public class PlayerInputBridge : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }

        public event Action OnAttackPressed;
        public event Action OnJumpPressed;
        public event Action OnSpecialPressed;

        [Header("Keyboard Fallback (Editor Testing)")]
        [SerializeField] private bool enableKeyboardFallback = true;

        private Vector2 _touchMove;
        private bool _touchActive;

        private void Update()
        {
            if (_touchActive)
            {
                MoveInput = Vector2.ClampMagnitude(_touchMove, 1f);
            }
            else if (enableKeyboardFallback && Keyboard.current != null)
            {
                ReadKeyboardFallback();
            }
            else
            {
                MoveInput = Vector2.zero;
            }
        }

        private void ReadKeyboardFallback()
        {
            Keyboard kb = Keyboard.current;
            float x = 0f;
            float y = 0f;

            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;

            MoveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);

            if (kb.jKey.wasPressedThisFrame) OnAttackPressed?.Invoke();
            if (kb.kKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame) OnJumpPressed?.Invoke();
            if (kb.lKey.wasPressedThisFrame) OnSpecialPressed?.Invoke();
        }

        // Called by mobile floating thumbstick UI.
        public void SetTouchMove(Vector2 input)
        {
            _touchMove = input;
            _touchActive = input.sqrMagnitude > 0.001f;
        }

        public void ClearTouchMove()
        {
            _touchMove = Vector2.zero;
            _touchActive = false;
        }

        // Called by mobile on-screen buttons.
        public void TriggerAttack() => OnAttackPressed?.Invoke();
        public void TriggerJump() => OnJumpPressed?.Invoke();
        public void TriggerSpecial() => OnSpecialPressed?.Invoke();
    }
}
