#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="ToggleBinding"/>: the default fields plus a foldout that shows the bound variable
    /// asset's own inspector, so it can be read and edited without leaving this object. Derived from the empty
    /// CoreUtils ToggleBindingEditor, which existed only to make the referenced asset expandable.
    /// </summary>
    [CustomEditor(typeof(ToggleBinding))]
    public class ToggleBindingEditor : UnityEditor.Editor
    {
        internal const string VariableProperty = "_variable";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            SerializedProperty variable = serializedObject.FindProperty(VariableProperty);
            Foldout foldout = new Foldout { text = "Variable", value = false };
            VisualElement holder = new VisualElement();
            foldout.Add(holder);
            root.Add(foldout);

            void Rebuild()
            {
                holder.Clear();
                Object? asset = variable.objectReferenceValue;
                foldout.style.display = asset != null ? DisplayStyle.Flex : DisplayStyle.None;
                if (asset != null)
                {
                    holder.Add(new InspectorElement(asset));
                }
            }

            Rebuild();
            root.TrackPropertyValue(variable, _ => Rebuild());
            return root;
        }
    }
}
