using UnityEngine;

namespace LSDR.Platform
{
    /// <summary>
    /// Platform-agnostic gamepad input abstraction.
    /// Maps to DualShock 4 on PS4; Keyboard/Mouse/Gamepad on Desktop.
    /// </summary>
    public interface IPlatformInput
    {
        // Stick axes (normalized -1..1)
        Vector2 LeftStick { get; }
        Vector2 RightStick { get; }

        // Face buttons (Cross, Circle, Square, Triangle)
        bool ButtonSouth { get; }   // Cross (accept)
        bool ButtonEast { get; }    // Circle (cancel)
        bool ButtonWest { get; }    // Square
        bool ButtonNorth { get; }   // Triangle

        // Shoulders / Triggers
        bool LeftShoulder { get; }   // L1
        bool RightShoulder { get; }  // R1
        bool LeftTrigger { get; }    // L2 (digital)
        bool RightTrigger { get; }   // R2 (digital)
        float LeftTriggerAxis { get; }  // L2 analog (0..1)
        float RightTriggerAxis { get; } // R2 analog (0..1)

        // Stick clicks
        bool LeftStickClick { get; }   // L3
        bool RightStickClick { get; }  // R3

        // D-Pad
        bool DPadUp { get; }
        bool DPadDown { get; }
        bool DPadLeft { get; }
        bool DPadRight { get; }

        // System buttons
        bool OptionsButton { get; }      // Options (pause/menu)
        bool TouchpadClick { get; }      // Touchpad press
        bool PSButton { get; }           // PS button (home)

        // Touchpad (optional - for mouse-like input)
        Vector2 TouchpadPosition { get; }
        bool TouchpadTouched { get; }

        // Connection state
        bool IsGamepadConnected { get; }

        // Helper: any face button pressed
        bool AnyFaceButton { get; }

        // Vibration (optional)
        void SetVibration(float lowFrequency, float highFrequency);
    }
}