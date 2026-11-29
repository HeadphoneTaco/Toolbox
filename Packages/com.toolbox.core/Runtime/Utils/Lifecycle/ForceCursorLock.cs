#nullable enable
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Locks the cursor while enabled; releasing a key (Caps Lock by default) toggles between locked and free.
    /// Listed behaviours are enabled only while the cursor is locked. Reads the new Input System.
    /// </summary>
    public class ForceCursorLock : MonoBehaviour
    {
        [SerializeField] private Key _key = Key.CapsLock;
        [SerializeField, FormerlySerializedAs("m_EnableWhenLockedList")] private Behaviour[] _enableWhenLockedList = new Behaviour[0];

        private bool _locked = true;

        public bool IsLocked => _locked;

        /// <summary>Behaviours that are enabled only while the cursor is locked.</summary>
        public Behaviour[] EnableWhenLockedList
        {
            get => _enableWhenLockedList;
            set => _enableWhenLockedList = value;
        }

        private void OnEnable()
        {
            Apply();
        }

        private void LateUpdate()
        {
            Keyboard? keyboard = Keyboard.current;
            if (keyboard != null && keyboard[_key].wasReleasedThisFrame)
            {
                Toggle();
            }
        }

        /// <summary>Flips between locked and free and updates the cursor and the listed behaviours.</summary>
        public void Toggle()
        {
            _locked = !_locked;
            Apply();
        }

        private void Apply()
        {
            Cursor.lockState = _locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !_locked;

            if (_enableWhenLockedList == null)
            {
                return;
            }

            foreach (Behaviour behaviour in _enableWhenLockedList)
            {
                if (behaviour)
                {
                    behaviour.enabled = _locked;
                }
            }
        }
    }
}
