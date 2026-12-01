#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for <see cref="State"/>: the default fields plus Select and Exit buttons for its machine. Works outside Play mode. Rebuilt in UI Toolkit from CoreUtils StateEditor.</summary>
    [CustomEditor(typeof(State), true)]
    public class StateEditor : UnityEditor.Editor
    {
        internal const string SelectButtonName = "state-select";
        internal const string ExitButtonName = "state-exit";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            State state = (State)target;
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            System.Action selectAction = () =>
            {
                StateMachine? machine = state.StateMachine;
                if (machine != null)
                {
                    StateMachineActions.Select(machine, state.gameObject);
                }
            };
            Button select = new Button(selectAction) { name = SelectButtonName, text = "Select", userData = selectAction };
            System.Action exitAction = () =>
            {
                StateMachine? machine = state.StateMachine;
                if (machine != null)
                {
                    StateMachineActions.Exit(machine);
                }
            };
            Button exit = new Button(exitAction) { name = ExitButtonName, text = "Exit", userData = exitAction };
            StateMachineEditor.Tint(select, Color.green);
            StateMachineEditor.Tint(exit, Colors.LightRed);
            select.style.flexGrow = 1;
            exit.style.flexGrow = 1;
            row.Add(select);
            row.Add(exit);
            root.Add(row);

            void Refresh()
            {
                if (state == null)
                {
                    return;
                }

                StateMachine? machine = state.transform.parent != null ? state.transform.parent.GetComponent<StateMachine>() : null;
                row.style.display = machine != null ? DisplayStyle.Flex : DisplayStyle.None;
                if (machine != null)
                {
                    select.SetEnabled(machine.CurrentState != state.gameObject);
                    exit.SetEnabled(machine.CurrentState != null);
                }
            }

            Refresh();
            void OnChanged() => Refresh();
            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                EditorApplication.hierarchyChanged += OnChanged;
                Undo.undoRedoPerformed += OnChanged;
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                EditorApplication.hierarchyChanged -= OnChanged;
                Undo.undoRedoPerformed -= OnChanged;
            });
            return root;
        }
    }
}
