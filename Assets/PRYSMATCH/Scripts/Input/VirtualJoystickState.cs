using UnityEngine;

namespace Prysmatch.Input
{
    /// UI-independent joystick state. Touch UI writes this; the player input router reads it.
    public sealed class VirtualJoystickState : MonoBehaviour
    {
        public Vector2 Value { get; private set; }
        public bool SprintHeld { get; private set; }
        public void SetValue(Vector2 value) => Value = Vector2.ClampMagnitude(value, 1f);
        public void SetSprint(bool held) => SprintHeld = held;
        public void Release() { Value = Vector2.zero; SprintHeld = false; }
    }
}
