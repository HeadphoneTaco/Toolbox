#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Base for property drawers that need their attribute typed.</summary>
    public abstract class AttributeDrawer<T> : PropertyDrawer where T : PropertyAttribute
    {
        private T? _attribute;

        protected T Attribute => UnityUtils.GetOrSet(ref _attribute, () => (T)attribute)!;
    }
}
