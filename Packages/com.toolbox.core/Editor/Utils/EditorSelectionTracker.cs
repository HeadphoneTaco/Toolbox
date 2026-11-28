#nullable enable
using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>Raises events when the editor selection changes. Polls once per editor update.</summary>
    public static class EditorSelectionTracker
    {
        private static Object? _lastActive;
        private static Object[] _lastObjects = Array.Empty<Object>();

        public static event Action<Object?>? SelectionChanged;

        public static event Action<Object[]>? SelectedObjectsChanged;

        static EditorSelectionTracker()
        {
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
        }

        private static void Update()
        {
            Poll(Selection.activeObject, Selection.objects);
        }

        /// <summary>Raises the events when the selection differs from the last one seen. Returns whether it did.</summary>
        internal static bool Poll(Object? active, Object[] objects)
        {
            if (_lastActive == active && SameObjects(_lastObjects, objects))
            {
                return false;
            }

            _lastActive = active;
            _lastObjects = (Object[])objects.Clone();
            SelectionChanged?.Invoke(active);
            SelectedObjectsChanged?.Invoke(objects);
            return true;
        }

        internal static void Reset()
        {
            _lastActive = null;
            _lastObjects = Array.Empty<Object>();
        }

        private static bool SameObjects(Object[] a, Object[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
