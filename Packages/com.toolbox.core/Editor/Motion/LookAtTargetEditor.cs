#nullable enable
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="LookAtTarget"/>: the default fields plus a button that turns the selected objects to face their
    /// target now, as one undo step named "Look At Target". Rebuilt in UI Toolkit from CoreUtils LookAtTargetEditor.
    /// </summary>
    [CustomEditor(typeof(LookAtTarget)), CanEditMultipleObjects]
    public class LookAtTargetEditor : Editor<LookAtTarget>
    {
        internal const string ButtonName = "update-look-button";
        internal const string UndoName = "Look At Target";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            UnityEditor.UIElements.InspectorElement.FillDefaultInspector(root, serializedObject, this);
            root.Add(new Button(() => UpdateLook(Targets)) { name = ButtonName, text = "Update Look At Target" });
            return root;
        }

        /// <summary>Turns each component's object to face its target, recorded as exactly one undo step.</summary>
        internal static void UpdateLook(LookAtTarget[] targets)
        {
            int group = Undo.GetCurrentGroup();
            Undo.RecordObjects(targets.Select(t => (Object)t.transform).ToArray(), UndoName);
            foreach (LookAtTarget t in targets)
            {
                t.UpdateLook();
            }

            Undo.SetCurrentGroupName(UndoName);
            Undo.CollapseUndoOperations(group);
        }
    }
}
