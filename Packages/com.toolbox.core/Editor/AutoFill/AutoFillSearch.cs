#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Search logic for the AutoFill attributes. Implemented by hand because the built-in
    /// GetComponentInChildren/Parent calls skip components on disabled objects in some cases.
    /// </summary>
    internal static class AutoFillSearch
    {
        internal static Object? FindInSelf(Transform root, Type searchType)
        {
            return GetOn(root, searchType);
        }

        /// <summary>Breadth first, so children nearer the root win.</summary>
        internal static Object? FindInChildren(Transform root, Type searchType)
        {
            Queue<Transform> queue = new Queue<Transform>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                Transform t = queue.Dequeue();
                Object? found = GetOn(t, searchType);
                if (found != null)
                {
                    return found;
                }

                foreach (Transform child in t)
                {
                    queue.Enqueue(child);
                }
            }

            return null;
        }

        internal static Object? FindInParent(Transform root, Type searchType)
        {
            Transform? t = root;
            while (t != null)
            {
                Object? found = GetOn(t, searchType);
                if (found != null)
                {
                    return found;
                }

                t = t.parent;
            }

            return null;
        }

        /// <summary>Searches loaded scenes, including inactive objects.</summary>
        internal static Object? FindInScene(Type searchType)
        {
            if (searchType == typeof(GameObject))
            {
                return null;
            }

            Object[] all = Object.FindObjectsByType(searchType, FindObjectsInactive.Include, FindObjectsSortMode.None);
            return all.Length > 0 ? all[0] : null;
        }

        private static Object? GetOn(Transform t, Type searchType)
        {
            if (searchType == typeof(GameObject))
            {
                return t.gameObject;
            }

            return t.GetComponent(searchType);
        }
    }
}
