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

        private readonly EditorCursorCapture _capture = new EditorCursorCapture();

        /// <summary>
        /// True only when the cursor is really captured. In a player: lockState is Locked and the application has
        /// focus. In the editor lockState just echoes the request, so the Game view must be focused and clicked
        /// (see <see cref="EditorCursorCapture"/>).
        /// </summary>
        public bool IsReallyLocked
        {
            get
            {
                if (RealLockOverride.HasValue)
                {
                    return RealLockOverride.Value;
                }

#if UNITY_EDITOR
                return Cursor.lockState == CursorLockMode.Locked && _capture.Captured && IsGameViewFocused();
#else
                return Cursor.lockState == CursorLockMode.Locked && Application.isFocused;
#endif
            }
        }

#if UNITY_EDITOR
        private static bool IsGameViewFocused()
        {
            UnityEditor.EditorWindow? window = UnityEditor.EditorWindow.focusedWindow;
            return window != null && window.GetType().Name == "GameView";
        }
#endif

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

#if UNITY_EDITOR
            Mouse? mouse = Mouse.current;
            _capture.Update(
                IsGameViewFocused(),
                keyboard != null && keyboard.escapeKey.wasPressedThisFrame,
                mouse != null && mouse.leftButton.wasPressedThisFrame);
#else
            // Ask again when the window regains focus, since Unity frees the cursor when focus is lost.
            bool focused = Application.isFocused;
            if (focused && !_wasFocused && _locked)
            {
                Request();
            }

            _wasFocused = focused;
#endif
            Sync(false);
        }

        /// <summary>Flips the wish to lock or free the cursor and updates the cursor and the listed behaviours.</summary>
        public void Toggle()
        {
            _locked = !_locked;
            Request();
#if UNITY_EDITOR
            _capture.Request(_locked, IsGameViewFocused());
#endif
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
