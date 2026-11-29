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
        public ObjectBookmark(BookmarkKind kind, string reference)
        {
            Kind = kind;
            Reference = reference ?? throw new ArgumentNullException(nameof(reference));
        }

        public BookmarkKind Kind { get; }

        /// <summary>The asset GUID, or the scene hierarchy path ("Root/Child/Leaf").</summary>
        public string Reference { get; }

        public static ObjectBookmark ForAsset(string guid)
        {
            return new ObjectBookmark(BookmarkKind.Asset, guid);
        }

        public static ObjectBookmark ForSceneObject(string scenePath)
        {
            return new ObjectBookmark(BookmarkKind.SceneObject, scenePath);
        }

        public bool Equals(ObjectBookmark? other)
        {
            return other != null && other.Kind == Kind && other.Reference == Reference;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ObjectBookmark);
        }

        public override int GetHashCode()
        {
            return ((int)Kind * 397) ^ Reference.GetHashCode();
        }

        public override string ToString()
        {
            return Kind + ":" + Reference;
        }
    }
}
