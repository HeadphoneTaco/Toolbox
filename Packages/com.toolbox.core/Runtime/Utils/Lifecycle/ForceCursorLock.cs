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
        private bool _wasFocused;
        private bool? _applied;

        /// <summary>Test hook: replaces the real cursor state when set.</summary>
        internal bool? RealLockOverride { get; set; }

        /// <summary>The wish to lock the cursor (toggled by the key). The cursor may not be locked yet.</summary>
        public bool IsLocked => _locked;

        /// <summary>True only when Unity reports the cursor locked and the application has focus.</summary>
        public bool IsReallyLocked => RealLockOverride ?? (Cursor.lockState == CursorLockMode.Locked && Application.isFocused);

        /// <summary>Behaviours that are enabled only while the cursor is locked.</summary>
        public Behaviour[] EnableWhenLockedList
        {
            get => _enableWhenLockedList;
            set => _enableWhenLockedList = value;
        }

        private void OnEnable()
        {
            _wasFocused = Application.isFocused;
            Request();
            Sync(true);
        }

        private void LateUpdate()
        {
            Keyboard? keyboard = Keyboard.current;
            if (keyboard != null && keyboard[_key].wasReleasedThisFrame)
            {
                Toggle();
            }

            // Ask again when the window regains focus, since Unity frees the cursor when focus is lost.
            bool focused = Application.isFocused;
            if (focused && !_wasFocused && _locked)
            {
                Request();
            }

            _wasFocused = focused;
            Sync(false);
        }

        /// <summary>Flips the wish to lock or free the cursor and updates the cursor and the listed behaviours.</summary>
        public void Toggle()
        {
            _locked = !_locked;
            Request();
            Sync(true);
        }

        private void Request()
        {
            Cursor.lockState = _locked ? CursorLockMode.Locked : CursorLockMode.None;
        }

        // The listed behaviours follow the real cursor state, updated only when it changes.
        private void Sync(bool force)
        {
            bool real = _locked && IsReallyLocked;
            if (!force && _applied == real)
            {
                return;
            }

            _applied = real;
            Cursor.visible = !real;

            if (_enableWhenLockedList == null)
            {
                return;
            }

            foreach (Behaviour behaviour in _enableWhenLockedList)
            {
                if (behaviour)
                {
                    behaviour.enabled = real;
                }
            }
        }
    }
}
