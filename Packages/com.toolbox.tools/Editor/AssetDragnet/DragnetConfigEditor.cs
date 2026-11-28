#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>Adds an "Open in Asset Dragnet Window" button above the normal inspector of a config.</summary>
    [CustomEditor(typeof(BaseDragnetConfig), true)]
    public class DragnetConfigEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            Button open = new Button(() => DragnetWindow.Init((BaseDragnetConfig)target)) { text = "Open in Asset Dragnet Window", name = "open-in-dragnet" };
            root.Add(open);
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            return root;
        }
    }
}
