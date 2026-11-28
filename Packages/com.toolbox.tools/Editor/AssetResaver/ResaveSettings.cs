#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>
    /// What the Asset Resaver skips and how often it saves. Shared with the project (ProjectSettings/) and shown on
    /// the Project Settings "Toolbox" page.
    /// </summary>
    [FilePath("ProjectSettings/ToolboxAssetResaver.asset", FilePathAttribute.Location.ProjectFolder)]
    public class ResaveSettings : ScriptableSingleton<ResaveSettings>
    {
        public const int DefaultGroupSize = 1000;

        public static readonly string[] DefaultSkippedExtensions = { ".unity", ".cs", ".dll", ".shader", ".cginc" };
        public static readonly string[] DefaultIgnoredNamespaces = { "UnityEngine", "UnityEditor", "UnityEngine.UI" };

        [SerializeField] private List<string> _skippedExtensions = new List<string>(DefaultSkippedExtensions);
        [SerializeField] private List<string> _ignoredNamespaces = new List<string>(DefaultIgnoredNamespaces);
        [SerializeField] private int _groupSize = DefaultGroupSize;

        /// <summary>File extensions (with the dot) that are never resaved.</summary>
        public List<string> SkippedExtensions => _skippedExtensions;

        /// <summary>Types in these namespaces are assumed to have no custom inspector that changes them.</summary>
        public List<string> IgnoredNamespaces => _ignoredNamespaces;

        /// <summary>Assets resaved between two intermediate saves (keeps memory down).</summary>
        public int GroupSize
        {
            get => _groupSize;
            set => _groupSize = Math.Max(1, value);
        }

        public ResaveOptions ToOptions()
        {
            return new ResaveOptions(_skippedExtensions, _ignoredNamespaces, _groupSize);
        }

        public void SaveSettings()
        {
            Save(true);
        }
    }
}
