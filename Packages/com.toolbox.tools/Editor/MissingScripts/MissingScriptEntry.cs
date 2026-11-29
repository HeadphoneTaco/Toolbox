#nullable enable
using UnityEngine;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>One component slot on one GameObject whose script is missing.</summary>
    public sealed class MissingScriptEntry
    {
        public MissingScriptEntry(GameObject gameObject, int componentIndex, string displayPath)
        {
            GameObject = gameObject;
            ComponentIndex = componentIndex;
            DisplayPath = displayPath;
        }

        public GameObject GameObject { get; }

        /// <summary>Zero based slot in the GameObject's component list.</summary>
        public int ComponentIndex { get; }

        /// <summary>Root name, path below the root, then the one based slot, for example <c>Root/Child #2</c>.</summary>
        public string DisplayPath { get; }
    }
}
