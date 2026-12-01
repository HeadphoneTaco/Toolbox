#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for <see cref="StateMachine"/>: the default fields plus a button per state, Exit, Previous and Next. Works outside Play mode. Rebuilt in UI Toolkit from CoreUtils StateMachineEditor.</summary>
    [CustomEditor(typeof(StateMachine), true)]
    public class StateMachineEditor : UnityEditor.Editor
    {
        internal const string ButtonsName = "state-buttons";
        internal const string ExitButtonName = "state-exit";
        internal const string PreviousButtonName = "state-previous";
        internal const string NextButtonName = "state-next";
        internal const string HelpBoxName = "no-states-help";
        internal const string StateButtonPrefix = "state-";

        private const float ColumnWidth = 200f;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            StateMachine machine = (StateMachine)target;

            HelpBox help = new HelpBox("Add child GameObjects for this State Machine to control.", HelpBoxMessageType.Warning) { name = HelpBoxName };
            VisualElement fields = new VisualElement();
            InspectorElement.FillDefaultInspector(fields, serializedObject, this);
            VisualElement buttons = new VisualElement { name = ButtonsName };
            root.Add(help);
            root.Add(fields);
            root.Add(buttons);

            void Refresh()
            {
                if (machine == null)
                {
                    return;
                }

                bool any = machine.transform.childCount > 0;
                help.style.display = any ? DisplayStyle.None : DisplayStyle.Flex;
                fields.style.display = any ? DisplayStyle.Flex : DisplayStyle.None;
                Rebuild(buttons, machine);
            }

            Refresh();

            // Activating a state changes the hierarchy; undo and redo change it too. Follow both while the inspector is open.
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

        internal static void Rebuild(VisualElement container, StateMachine machine)
        {
            container.Clear();
            int count = machine.transform.childCount;
            if (count == 0)
            {
                return;
            }

            GameObject? currentState = machine.CurrentState;

            VisualElement grid = new VisualElement();
            grid.style.flexDirection = FlexDirection.Row;
            grid.style.flexWrap = Wrap.Wrap;
            container.Add(grid);

            Button exit = MakeButton("-1. Exit", ExitButtonName, () => StateMachineActions.Exit(machine));
            Tint(exit, currentState == null ? Color.green : Colors.LightRed);
            grid.Add(exit);

            for (int i = 0; i < count; i++)
            {
                GameObject child = machine.transform.GetChild(i).gameObject;
                Button button = MakeButton($"{i}. {child.name}", StateButtonPrefix + i, () => StateMachineActions.Select(machine, child));
                if (child == currentState)
                {
                    Tint(button, Color.green);
                }

                grid.Add(button);
            }

            VisualElement nav = new VisualElement();
            nav.style.flexDirection = FlexDirection.Row;
            Button previous = MakeButton("Previous", PreviousButtonName, () => StateMachineActions.Previous(machine));
            Button next = MakeButton("Next", NextButtonName, () => StateMachineActions.Next(machine));
            Tint(previous, Colors.DeepSkyBlue);
            Tint(next, Colors.DeepSkyBlue);
            nav.Add(previous);
            nav.Add(next);
            container.Add(nav);
        }

        internal static Button MakeButton(string text, string name, System.Action onClick)
        {
            Button button = new Button(onClick) { name = name, text = text };
            button.userData = onClick;
            button.style.flexGrow = 1;
            button.style.flexBasis = ColumnWidth;
            return button;
        }

        internal static void Tint(Button button, Color color)
        {
            button.style.backgroundColor = color;
            button.style.color = Color.black;
        }
    }
}
