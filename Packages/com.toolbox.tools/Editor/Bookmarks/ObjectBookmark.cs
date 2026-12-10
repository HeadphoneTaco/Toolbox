#nullable enable
using System;

namespace Toolbox.Tools.Editor
{
    /// <summary>What a bookmark points at.</summary>
    public enum BookmarkKind
    {
        /// <summary>A project asset, stored by GUID.</summary>
        Asset,

        /// <summary>A scene GameObject, stored by its hierarchy path.</summary>
        SceneObject
    }

    /// <summary>A saved reference to an asset (by GUID) or a scene object (by hierarchy path).</summary>
    public sealed class ObjectBookmark : IEquatable<ObjectBookmark>
    {
        public ObjectBookmark(BookmarkKind kind, string reference, string? scenePath = null)
        {
            Kind = kind;
            Reference = reference ?? throw new ArgumentNullException(nameof(reference));
            ScenePath = scenePath;
        }

        public BookmarkKind Kind { get; }

        /// <summary>The asset GUID, or the scene hierarchy path ("Root/Child/Leaf").</summary>
        public string Reference { get; }

        /// <summary>
        /// For a scene object: the asset path of its scene ("Assets/New Scene.unity"), or an empty string for a scene that was never saved.
        /// Null for an older bookmark saved without a scene (and always null for an asset), which is looked for in every loaded scene.
        /// </summary>
        public string? ScenePath { get; }

        public static ObjectBookmark ForAsset(string guid)
        {
            return new ObjectBookmark(BookmarkKind.Asset, guid);
        }

        public static ObjectBookmark ForSceneObject(string hierarchyPath, string? sceneAssetPath = null)
        {
            return new ObjectBookmark(BookmarkKind.SceneObject, hierarchyPath, sceneAssetPath);
        }

        public bool Equals(ObjectBookmark? other)
        {
            return other != null && other.Kind == Kind && other.Reference == Reference && other.ScenePath == ScenePath;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ObjectBookmark);
        }

        public override int GetHashCode()
        {
            return ((((int)Kind * 397) ^ Reference.GetHashCode()) * 397) ^ (ScenePath?.GetHashCode() ?? 0);
        }

        public override string ToString()
        {
            return ScenePath == null ? Kind + ":" + Reference : Kind + ":" + ScenePath + ":" + Reference;
        }
    }
}
