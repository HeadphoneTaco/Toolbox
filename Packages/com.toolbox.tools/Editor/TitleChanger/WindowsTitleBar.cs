#nullable enable
using System;
using System.Diagnostics;
#if UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
using System.Text;
#endif

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>
    /// Writes the editor's main window title straight through Windows. Unity adds the graphics API tag
    /// (such as "&lt;DX12&gt;") and, when it runs as administrator, a prefix in native code after the title hook runs, so the hook cannot remove it; this can.
    /// Does nothing on other platforms, and in batch mode, where there is no main window.
    /// </summary>
    internal static class WindowsTitleBar
    {
#if UNITY_EDITOR_WIN
        public static bool IsSupported => true; // A property, not a const, so callers get no unreachable-code warning.

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetWindowTextW(IntPtr window, string text);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowTextW(IntPtr window, StringBuilder text, int maxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowTextLengthW(IntPtr window);
#else
        public static bool IsSupported => false;
#endif

        /// <summary>The main window's current title, or null when there is no window to read.</summary>
        public static string? Read()
        {
#if UNITY_EDITOR_WIN
            IntPtr window = MainWindow();
            if (window == IntPtr.Zero)
            {
                return null;
            }

            int length = GetWindowTextLengthW(window);
            var current = new StringBuilder(length + 1);
            GetWindowTextW(window, current, current.Capacity);
            return current.ToString();
#else
            return null;
#endif
        }

        /// <summary>Sets the main window's title to exactly this text, unless it already is. Returns false when there is no window to set.</summary>
        public static bool SetIfDifferent(string title)
        {
#if UNITY_EDITOR_WIN
            IntPtr window = MainWindow();
            if (window == IntPtr.Zero)
            {
                return false;
            }

            int length = GetWindowTextLengthW(window);
            var current = new StringBuilder(length + 1);
            GetWindowTextW(window, current, current.Capacity);
            if (current.ToString() == title)
            {
                return true;
            }

            if (!SetWindowTextW(window, title))
            {
                UnityEngine.Debug.LogWarning($"Toolbox title changer: Windows refused the window title (error {Marshal.GetLastWin32Error()}).");
                return false;
            }

            return true;
#else
            return false;
#endif
        }

        private static IntPtr MainWindow()
        {
            using Process editor = Process.GetCurrentProcess();
            return editor.MainWindowHandle;
        }
    }
}
