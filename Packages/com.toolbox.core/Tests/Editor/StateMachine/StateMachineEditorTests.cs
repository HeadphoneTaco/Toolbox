#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Edit-mode tests for the state machine inspectors and their one-undo-step buttons.</summary>
    public class StateMachineEditorTests
    {
        private GameObject _root = null!;
        private StateMachine _machine = null!;
        private UnityEditor.Editor? _editor;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("machine");
            _machine = _root.AddComponent<StateMachine>();
            foreach (string n in new[] { "A", "B", "C" })
            {
                GameObject child = new GameObject(n);
                child.transform.SetParent(_root.transform);
                child.AddComponent<State>();
                child.SetActive(false);
            }

            Undo.IncrementCurrentGroup();
        }

        [TearDown]
        public void TearDown()
        {
            if (_editor != null)
            {
                Object.DestroyImmediate(_editor);
                _editor = null;
            }

            Object.DestroyImmediate(_root);
        }

        private List<bool> Flags()
        {
            List<bool> flags = new List<bool>();
            for (int i = 0; i < _root.transform.childCount; i++)
            {
                flags.Add(_root.transform.GetChild(i).gameObject.activeSelf);
            }

            return flags;
        }

        private void Click(VisualElement root, string buttonName)
        {
            Button button = root.Q<Button>(buttonName);
            Assert.NotNull(button, buttonName);
            // The inspector keeps each button's action in userData so a test can run it without a window.
            ((System.Action)button.userData).Invoke();
        }

        [Test]
        public void MachineInspector_HasAButtonPerStateAndNavigation()
        {
            _editor = UnityEditor.Editor.CreateEditor(_machine);
            Assert.IsInstanceOf<StateMachineEditor>(_editor);
            VisualElement root = _editor.CreateInspectorGUI();

            Assert.NotNull(root.Q<Button>(StateMachineEditor.ExitButtonName));
            Assert.AreEqual("0. A", root.Q<Button>("state-0").text);
            Assert.AreEqual("1. B", root.Q<Button>("state-1").text);
            Assert.AreEqual("2. C", root.Q<Button>("state-2").text);
            Assert.NotNull(root.Q<Button>(StateMachineEditor.PreviousButtonName));
            Assert.NotNull(root.Q<Button>(StateMachineEditor.NextButtonName));
            Assert.AreEqual(DisplayStyle.None, root.Q<HelpBox>(StateMachineEditor.HelpBoxName).style.display.value);
        }

        [Test]
        public void MachineInspector_WithNoChildren_ShowsTheHelpBoxAndNoButtons()
        {
            GameObject empty = new GameObject("empty");
            try
            {
                StateMachine machine = empty.AddComponent<StateMachine>();
                _editor = UnityEditor.Editor.CreateEditor(machine);
                VisualElement root = _editor.CreateInspectorGUI();

                Assert.AreEqual(DisplayStyle.Flex, root.Q<HelpBox>(StateMachineEditor.HelpBoxName).style.display.value);
                Assert.IsNull(root.Q<Button>(StateMachineEditor.ExitButtonName));
            }
            finally
            {
                Object.DestroyImmediate(empty);
            }
        }

        [Test]
        public void Buttons_WorkOutsidePlayMode_AndRefreshTheirColour()
        {
            _editor = UnityEditor.Editor.CreateEditor(_machine);
            VisualElement root = _editor.CreateInspectorGUI();

            Click(root, "state-1");

            CollectionAssert.AreEqual(new[] { false, true, false }, Flags());
            Assert.AreEqual("B", _machine.CurrentState!.name);
        }

        [Test]
        public void SelectButton_RecordsOneUndoStepNamedAfterTheAction_AndUndoRestoresEverything()
        {
            _root.transform.GetChild(2).gameObject.SetActive(true);
            Undo.IncrementCurrentGroup();
            List<bool> before = Flags();

            StateMachineActions.Select(_machine, _root.transform.GetChild(0).gameObject);

            Assert.AreEqual(StateMachineActions.SelectName, Undo.GetCurrentGroupName());
            CollectionAssert.AreEqual(new[] { true, false, false }, Flags());

            Undo.PerformUndo();

            CollectionAssert.AreEqual(before, Flags(), "one undo restored both the entered and the exited state");
        }

        [Test]
        public void ExitNextAndPrevious_EachRecordOneNamedStepThatUndoRestores()
        {
            (string Name, System.Action Act)[] actions =
            {
                (StateMachineActions.ExitName, () => StateMachineActions.Exit(_machine)),
                (StateMachineActions.NextName, () => StateMachineActions.Next(_machine)),
                (StateMachineActions.PreviousName, () => StateMachineActions.Previous(_machine)),
            };

            foreach ((string name, System.Action act) in actions)
            {
                _root.transform.GetChild(1).gameObject.SetActive(true);
                Undo.IncrementCurrentGroup();
                List<bool> before = Flags();

                act();

                Assert.AreEqual(name, Undo.GetCurrentGroupName());
                CollectionAssert.AreNotEqual(before, Flags(), name + " changed something");

                Undo.PerformUndo();

                CollectionAssert.AreEqual(before, Flags(), name + " undone in one step");
                _root.transform.GetChild(1).gameObject.SetActive(false);
            }
        }

        [Test]
        public void NextFromTheLastState_Exits_AndPreviousFromNone_GoesToTheLast()
        {
            _root.transform.GetChild(2).gameObject.SetActive(true);
            StateMachineActions.Next(_machine);
            Assert.IsNull(_machine.CurrentState);

            StateMachineActions.Previous(_machine);
            Assert.AreEqual("C", _machine.CurrentState!.name);
        }

        [Test]
        public void Regression_ChangeState_OutsidePlayMode_IgnoresAnObjectThatIsNotAChild()
        {
            // CoreUtils checked the parent only in Play mode, so edit mode could switch every child off for a stranger.
            GameObject stranger = new GameObject("stranger");
            try
            {
                _root.transform.GetChild(0).gameObject.SetActive(true);
                UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("is not a child"));

                _machine.ChangeState(stranger);

                CollectionAssert.AreEqual(new[] { true, false, false }, Flags());
            }
            finally
            {
                Object.DestroyImmediate(stranger);
            }
        }

        [Test]
        public void Regression_FirstButtonOutsidePlayMode_DoesNotResetTheStatesToTheDefaultFirst()
        {
            // CoreUtils ran its Play mode initialisation on the first call in edit mode too, so Next from B (default A)
            // switched everything off and went to A's neighbour instead of C.
            _machine.SetDefaultState("A");
            _root.transform.GetChild(1).gameObject.SetActive(true);

            StateMachineActions.Next(_machine);

            CollectionAssert.AreEqual(new[] { false, false, true }, Flags());
        }

        [Test]
        public void StateInspector_SelectAndExit_WorkAndEnableByCurrentState()
        {
            State b = _root.transform.GetChild(1).GetComponent<State>();
            _editor = UnityEditor.Editor.CreateEditor(b);
            Assert.IsInstanceOf<StateEditor>(_editor);
            VisualElement root = _editor.CreateInspectorGUI();

            Assert.IsFalse(root.Q<Button>(StateEditor.ExitButtonName).enabledSelf, "no current state yet");
            Click(root, StateEditor.SelectButtonName);
            CollectionAssert.AreEqual(new[] { false, true, false }, Flags());

            Undo.PerformUndo();
            CollectionAssert.AreEqual(new[] { false, false, false }, Flags(), "the Select button is one undo step too");
        }
    }
}
