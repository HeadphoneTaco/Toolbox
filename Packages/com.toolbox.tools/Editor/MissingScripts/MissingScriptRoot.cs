#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>A root GameObject (scene root or prefab asset root) that has missing scripts somewhere below it.</summary>
    public sealed class MissingScriptRoot
    {
        public MissingScriptRoot(GameObject root, string? assetPath)
        {
            Root = root;
            AssetPath = assetPath;
        }

        public GameObject Root { get; }

        /// <summary>Asset path when <see cref="Root"/> is a prefab asset, null for a scene object.</summary>
        public string? AssetPath { get; }

        public List<MissingScriptEntry> Entries { get; } = new List<MissingScriptEntry>();
    }
}
