using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PS4.Input;

namespace LSDR.Platform
{
    /// <summary>
    /// PS4 (Orbis) implementation using Unity's PS4 Input backend.
    /// Maps directly to DualShock 4 via ScePad.
    /// </summary>
#if UNITY_PS4 || ORBIS
    public class PlatformInput_PS4 : IPlatformInput
    {
        private DualShock4GamepadHID _ds4;

        public Vector2 LeftStick => _ds4 != null ? _ds4.leftStick.ReadValue() : Vector2.zero;
        public Vector2 RightStick => _ds4 != null ? _ds4.rightStick.ReadValue() : Vector2.zero;

        public bool ButtonSouth => _ds4 != null && _ds4.buttonSouth.isPressed;   // Cross
        public bool ButtonEast => _ds4 != null && _ds4.buttonEast.isPressed;     // Circle
        public bool ButtonWest => _ds4 != null && _ds4.buttonWest.isPressed;     // Square
        public bool ButtonNorth => _ds4 != null && _ds4.buttonNorth.isPressed;   // Triangle

        public bool LeftShoulder => _ds4 != null && _ds4.leftShoulder.isPressed;     // L1
        public bool RightShoulder => _ds4 != null && _ds4.rightShoulder.isPressed;   // R1
        public bool LeftTrigger => _ds4 != null && _ds4.leftTrigger.isPressed;       // L2 digital
        public bool RightTrigger => _ds4 != null && _ds4.rightTrigger.isPressed;     // R2 digital
        public float LeftTriggerAxis => _ds4 != null ? _ds4.leftTrigger.ReadValue() : 0f;
        public float RightTriggerAxis => _ds4 != null ? _ds4.rightTrigger.ReadValue() : 0f;

        public bool LeftStickClick => _ds4 != null && _ds4.leftStickPress.isPressed;   // L3
        public bool RightStickClick => _ds4 != null && _ds4.rightStickPress.isPressed; // R3

        public bool DPadUp => _ds4 != null && _ds4.dpad.up.isPressed;
        public bool DPadDown => _ds4 != null && _ds4.dpad.down.isPressed;
        public bool DPadLeft => _ds4 != null && _ds4.dpad.left.isPressed;
        public bool DPadRight => _ds4 != null && _ds4.dpad.right.isPressed;

        public bool OptionsButton => _ds4 != null && _ds4.startButton.isPressed;   // Options
        public bool TouchpadClick => _ds4 != null && _ds4.touchpadButton.isPressed; // Touchpad click
        public bool PSButton => _ds4 != null && _ds4.psButton.isPressed;            // PS button

        public Vector2 TouchpadPosition => _ds4 != null ? _ds4.touchpad.ReadValue() : Vector2.zero;
        public bool TouchpadTouched => _ds4 != null && _ds4.touchpadTouched.isPressed;

        public bool IsGamepadConnected => _ds4 != null;

        public bool AnyFaceButton => ButtonSouth || ButtonEast || ButtonWest || ButtonNorth;

        public void SetVibration(float lowFrequency, float highFrequency)
        {
            if (_ds4 != null)
            {
                _ds4.SetMotorSpeeds(lowFrequency, highFrequency);
            }
        }

        public void Update()
        {
            // Unity PS4 backend provides DualShock4GamepadHID
            _ds4 = DualShock4GamepadHID.current;
        }
    }
#endif
}