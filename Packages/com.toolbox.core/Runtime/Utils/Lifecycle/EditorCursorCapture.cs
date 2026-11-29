#nullable enable
namespace Toolbox.Core
{
    /// <summary>
    /// Tracks whether the editor has really captured the cursor. In the Unity editor, Cursor.lockState only echoes
    /// the request, so the cursor counts as captured only after a click in the Game view (or a lock request made
    /// while the Game view is focused), and stops being captured on Escape or when the Game view loses focus.
    /// </summary>
    internal sealed class EditorCursorCapture
    {
        public bool Captured { get; private set; }

        /// <summary>Call once per frame with this frame's input.</summary>
        public void Update(bool gameViewFocused, bool escapePressed, bool clickedThisFrame)
        {
            if (!gameViewFocused || escapePressed)
            {
                Captured = false;
                return;
            }

            if (clickedThisFrame)
            {
                Captured = true;
            }
        }

        /// <summary>Call when code asks for the cursor to be locked or freed.</summary>
        public void Request(bool lockWanted, bool gameViewFocused)
        {
            Captured = lockWanted && gameViewFocused;
        }
    }
}
