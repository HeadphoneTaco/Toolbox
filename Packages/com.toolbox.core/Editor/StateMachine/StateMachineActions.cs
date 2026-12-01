#nullable enable
using System;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// The state changes behind the inspector buttons. Each one records exactly one undo step named after the action, and
    /// undoing it puts every state object back as it was.
    /// </summary>
    internal static class StateMachineActions
    {
        internal const string SelectName = "Select State";
        internal const string ExitName = "Exit State";
        internal const string NextName = "Next State";
        internal const string PreviousName = "Previous State";

        internal static void Select(StateMachine machine, GameObject? state)
        {
            if (state == null)
            {
                Exit(machine);
                return;
            }

            Run(machine, SelectName, () => machine.ChangeState(state));
        }

        internal static void Exit(StateMachine machine)
        {
            Run(machine, ExitName, machine.Exit);
        }

        /// <summary>Next state; from the last state it exits instead.</summary>
        internal static void Next(StateMachine machine)
        {
            Run(machine, NextName, () =>
            {
                if (machine.CurrentState != null && machine.CurrentState == machine.LastState)
                {
                    machine.Exit();
                }
                else
                {
                    machine.Next();
                }
            });
        }

        /// <summary>Previous state; from the first state it exits, and from no state it goes to the last.</summary>
        internal static void Previous(StateMachine machine)
        {
            Run(machine, PreviousName, () =>
            {
                GameObject? current = machine.CurrentState;
                if (current != null && current == machine.FirstState)
                {
                    machine.Exit();
                }
                else if (current == null && machine.LastState != null)
                {
                    machine.ChangeState(machine.LastState);
                }
                else
                {
                    machine.Previous();
                }
            });
        }

        private static void Run(StateMachine machine, string name, Action action)
        {
            int group = Undo.GetCurrentGroup();

            // Every state object may change its active flag, so each is recorded before the change.
            for (int i = 0; i < machine.transform.childCount; i++)
            {
                Undo.RecordObject(machine.transform.GetChild(i).gameObject, name);
            }

            action();

            EditorUtility.SetDirty(machine);
            Undo.SetCurrentGroupName(name);
            Undo.CollapseUndoOperations(group);
        }
    }
}
