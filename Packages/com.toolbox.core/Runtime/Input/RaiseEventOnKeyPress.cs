#nullable enable
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Raises a game event when a key is pressed, optionally only while Shift, Ctrl or Command (Windows key) is held.
    /// Reads the new Input System.
    /// </summary>
    public class RaiseEventOnKeyPress : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("m_Shift")] private bool _shift;
        [SerializeField, FormerlySerializedAs("m_Control")] private bool _control;
        [SerializeField, FormerlySerializedAs("m_Command")] private bool _command;
        [SerializeField] private Key _key = Key.Escape;
        [SerializeField, FormerlySerializedAs("m_Event")] private GameEvent? _event;

        private bool ShiftCheck => !_shift || ((BindingKey)Key.LeftShift).IsHeld();
        private bool ControlCheck => !_control || ((BindingKey)Key.LeftCtrl).IsHeld();
        private bool CommandCheck => !_command || ((BindingKey)Key.LeftMeta).IsHeld();

        private void Update()
        {
            BindingKey key = _key;
            if (key.IsNone || !key.WasPressedThisFrame() || !ShiftCheck || !ControlCheck || !CommandCheck)
            {
                return;
            }

            if (_event == null)
            {
                Debug.LogWarning($"{nameof(RaiseEventOnKeyPress)} on '{name}' has no event assigned.", this);
                return;
            }

            _event.Raise();
        }
    }
}
