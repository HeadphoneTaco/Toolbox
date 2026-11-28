#nullable enable
using Toolbox.Core.Editor;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>A typed editor exposing its protected members to the tests. Not registered with [CustomEditor].</summary>
    public class InspectorTestEditor : Editor<InspectorTestData>
    {
        public InspectorTestData ExposedTarget => Target;

        public InspectorTestData[] ExposedTargets => Targets;
    }

    /// <summary>A typed drawer exposing its attribute.</summary>
    public class InspectorTestDrawer : AttributeDrawer<ReadOnlyAttribute>
    {
        public ReadOnlyAttribute ExposedAttribute => Attribute;

        public void SetAttribute(PropertyAttribute value)
        {
            typeof(UnityEditor.PropertyDrawer).GetField("m_Attribute", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(this, value);
        }
    }
}
