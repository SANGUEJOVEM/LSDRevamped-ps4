using UnityEngine;
using UnityEngine.InputSystem;

namespace LSDR.Platform
{
    /// <summary>
    /// Desktop/Editor implementation using Unity Input System.
    /// Supports Keyboard+Mouse and any connected Gamepad.
    /// </summary>
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_LINUX || UNITY_OSX || UNITY_WSA
    public class PlatformInput_Desktop : IPlatformInput
    {
        private Gamepad _gamepad;
        private Keyboard _keyboard;
        private Mouse _mouse;

        public Vector2 LeftStick
        {
            get
            {
                if (_gamepad != null) return _gamepad.leftStick.ReadValue();
                // Keyboard fallback: WASD / Arrow keys
                Vector2 v = Vector2.zero;
                if (_keyboard != null)
                {
                    if (_keyboard.wKey.isPressed || _keyboard.upArrowKey.isPressed) v.y += 1;
                    if (_keyboard.sKey.isPressed || _keyboard.downArrowKey.isPressed) v.y -= 1;
                    if (_keyboard.aKey.isPressed || _keyboard.leftArrowKey.isPressed) v.x -= 1;
                    if (_keyboard.dKey.isPressed || _keyboard.rightArrowKey.isPressed) v.x += 1;
                }
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public Vector2 RightStick
        {
            get
            {
                if (_gamepad != null) return _gamepad.rightStick.ReadValue();
                // Mouse fallback for look
                if (_mouse != null) return _mouse.delta.ReadValue() * 0.01f;
                return Vector2.zero;
            }
        }

        public bool ButtonSouth => _gamepad != null && _gamepad.buttonSouth.isPressed; // Cross / A
        public bool ButtonEast => _gamepad != null && _gamepad.buttonEast.isPressed;   // Circle / B
        public bool ButtonWest => _gamepad != null && _gamepad.buttonWest.isPressed;   // Square / X
        public bool ButtonNorth => _gamepad != null && _gamepad.buttonNorth.isPressed; // Triangle / Y

        public bool LeftShoulder => _gamepad != null && _gamepad.leftShoulder.isPressed;
        public bool RightShoulder => _gamepad != null && _gamepad.rightShoulder.isPressed;
        public bool LeftTrigger => _gamepad != null && _gamepad.leftTrigger.isPressed;
        public bool RightTrigger => _gamepad != null && _gamepad.rightTrigger.isPressed;
        public float LeftTriggerAxis => _gamepad != null ? _gamepad.leftTrigger.ReadValue() : 0f;
        public float RightTriggerAxis => _gamepad != null ? _gamepad.rightTrigger.ReadValue() : 0f;

        public bool LeftStickClick => _gamepad != null && _gamepad.leftStickPress.isPressed;
        public bool RightStickClick => _gamepad != null && _gamepad.rightStickPress.isPressed;

        public bool DPadUp => _gamepad != null && _gamepad.dpad.up.isPressed;
        public bool DPadDown => _gamepad != null && _gamepad.dpad.down.isPressed;
        public bool DPadLeft => _gamepad != null && _gamepad.dpad.left.isPressed;
        public bool DPadRight => _gamepad != null && _gamepad.dpad.right.isPressed;

        public bool OptionsButton => _gamepad != null && _gamepad.startButton.isPressed;
        public bool TouchpadClick => false; // Not on desktop gamepads
        public bool PSButton => false;

        public Vector2 TouchpadPosition => Vector2.zero;
        public bool TouchpadTouched => false;

        public bool IsGamepadConnected => _gamepad != null;

        public bool AnyFaceButton => ButtonSouth || ButtonEast || ButtonWest || ButtonNorth;

        public void SetVibration(float lowFrequency, float highFrequency)
        {
            if (_gamepad != null)
            {
                _gamepad.SetMotorSpeeds(lowFrequency, highFrequency);
            }
        }

        public void Update()
        {
            // Refresh device references each frame (handles connect/disconnect)
            _gamepad = Gamepad.current;
            _keyboard = Keyboard.current;
            _mouse = Mouse.current;
        }
    }
#endif
}