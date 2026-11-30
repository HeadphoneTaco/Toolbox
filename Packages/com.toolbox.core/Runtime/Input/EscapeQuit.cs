#nullable enable
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Toolbox.Core
{
    /// <summary>
    /// Quits while the Escape key is held (in the editor it leaves play mode). Quitting goes through
    /// <see cref="UnityUtils.Quit"/>. Reads the new Input System.
    /// </summary>
    public class EscapeQuit : MonoBehaviour
    {
        /// <summary>Test hook: replaces the real quit when set.</summary>
        internal Action? QuitOverride { get; set; }

        private void Update()
        {
            Keyboard? keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.isPressed)
            {
                Quit();
            }
        }

        /// <summary>Quits the application, or leaves play mode in the editor. Can be called from a UnityEvent.</summary>
        public void Quit()
        {
            if (QuitOverride != null)
            {
                QuitOverride();
                return;
            }

            UnityUtils.Quit();
        }
    }
}
