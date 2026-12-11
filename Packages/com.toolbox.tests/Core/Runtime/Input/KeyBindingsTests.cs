#nullable enable
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the key-binding service, driven by fake Input System devices.</summary>
    public class KeyBindingsTests : InputTestFixture
    {
        private Keyboard _keyboard = null!;
        private Mouse _mouse = null!;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
        }

        public override void TearDown()
        {
            if (KeyBindings.Exists)
            {
                UnityEngine.Object.DestroyImmediate(KeyBindings.Instance.gameObject);
            }

            AppTracker.ResetState();
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator OnKeyDown_FiresOncePerPress()
        {
            int count = 0;
            KeyBindings.OnKeyDown("a", Key.A, () => count++);

            Press(_keyboard.aKey);
            yield return null;
            Assert.AreEqual(1, count);

            yield return null;
            Assert.AreEqual(1, count, "holding does not fire a Down binding again");
        }

        [UnityTest]
        public IEnumerator OnKeyUp_FiresOnRelease_NotOnPress()
        {
            int count = 0;
            KeyBindings.OnKeyUp("a", Key.A, () => count++);

            Press(_keyboard.aKey);
            yield return null;
            Assert.AreEqual(0, count);

            Release(_keyboard.aKey);
            yield return null;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator OnKeyHold_FiresEveryFrameWhileHeld()
        {
            int count = 0;
            KeyBindings.OnKeyHold("a", Key.A, () => count++);

            Press(_keyboard.aKey);
            yield return null;
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(count, 3);

            Release(_keyboard.aKey);
            yield return null;
            int afterRelease = count;
            yield return null;
            Assert.AreEqual(afterRelease, count, "stops once released");
        }

        [UnityTest]
        public IEnumerator Combination_NeedsTheOtherKeysHeld()
        {
            int count = 0;
            KeyBindings.OnKeyDown("save", new BindingKey[] { Key.LeftCtrl, Key.S }, () => count++);

            Press(_keyboard.sKey);
            yield return null;
            Assert.AreEqual(0, count, "S alone is not Ctrl+S");
            Release(_keyboard.sKey);
            yield return null;

            Press(_keyboard.leftCtrlKey);
            yield return null;
            Press(_keyboard.sKey);
            yield return null;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator Modifier_RightSideCountsAsLeft()
        {
            int count = 0;
            KeyBindings.OnKeyDown("save", new BindingKey[] { Key.LeftCtrl, Key.S }, () => count++);

            Press(_keyboard.rightCtrlKey);
            yield return null;
            Press(_keyboard.sKey);
            yield return null;

            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator LongerCombination_BlocksTheShorterOne()
        {
            int s = 0;
            int ctrlS = 0;
            KeyBindings.OnKeyDown("s", Key.S, () => s++);
            KeyBindings.OnKeyDown("ctrl s", new BindingKey[] { Key.LeftCtrl, Key.S }, () => ctrlS++);

            Press(_keyboard.leftCtrlKey);
            yield return null;
            Press(_keyboard.sKey);
            yield return null;

            Assert.AreEqual(1, ctrlS);
            Assert.AreEqual(0, s);
        }

        [UnityTest]
        public IEnumerator MouseButton_CanBeBound()
        {
            int count = 0;
            KeyBindings.OnKeyDown("click", MouseButton.Left, () => count++);

            Press(_mouse.leftButton);
            yield return null;

            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator ThrowingAction_IsLogged_AndDoesNotStopOthers()
        {
            int count = 0;
            KeyBindings.OnKeyDown("bad", new BindingKey[] { Key.LeftCtrl, Key.A }, () => throw new InvalidOperationException("boom"));
            KeyBindings.OnKeyDown("good", Key.B, () => count++);

            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("boom"));
            Press(_keyboard.leftCtrlKey);
            yield return null;
            Press(_keyboard.aKey);
            yield return null;
            Release(_keyboard.aKey);
            Release(_keyboard.leftCtrlKey);
            yield return null;

            Press(_keyboard.bKey);
            yield return null;
            Assert.AreEqual(1, count);
        }

        [Test]
        public void AllNoKeys_RegistersNothing()
        {
            Assert.IsNull(KeyBindings.OnKeyDown("none", Key.None, () => { }));
            Assert.IsNull(KeyBindings.OnKeyDown("none", new BindingKey[] { Key.None, Key.None }, () => { }));
        }

        [Test]
        public void Registering_ReturnsTheAction_AndItIsListed()
        {
            KeyAction? action = KeyBindings.OnKeyDown("Save", new BindingKey[] { Key.LeftCtrl, Key.S }, () => { });

            Assert.NotNull(action);
            Assert.IsTrue(KeyBindings.HasAction(action!));
            Assert.AreEqual("Ctrl-S: Save", action!.ToString());
            Assert.AreEqual("Ctrl-S: Save", KeyBindings.Instance.GuiText);
        }

        [Test]
        public void GuiText_ListsEachDistinctBindingOnce_OrderedByMainKey()
        {
            KeyBindings.OnKeyDown("Zoom", Key.Z, () => { });
            KeyBindings.OnKeyDown("Zoom", Key.Z, () => { });
            KeyBindings.OnKeyDown("Attack", Key.A, () => { });

            Assert.AreEqual("A: Attack\nZ: Zoom", KeyBindings.Instance.GuiText);
        }

        [Test]
        public void NameFunc_IsReadWhenShown()
        {
            string name = "first";
            KeyAction? action = KeyBindings.OnKeyDown(() => name, Key.A, () => { });
            name = "second";

            Assert.AreEqual("A: second", action!.ToString());
        }

        [Test]
        public void Labels_MouseLeftIsLClick_RightIsRClick()
        {
            // CoreUtils had these two swapped (Mouse0 was "RClick").
            Assert.AreEqual("LClick", ((BindingKey)MouseButton.Left).Label);
            Assert.AreEqual("RClick", ((BindingKey)MouseButton.Right).Label);
            Assert.AreEqual("Middle Click", ((BindingKey)MouseButton.Middle).Label);
        }

        [Test]
        public void Labels_UseShortNames()
        {
            Assert.AreEqual("Up", ((BindingKey)Key.UpArrow).Label);
            Assert.AreEqual("PgDn", ((BindingKey)Key.PageDown).Label);
            Assert.AreEqual("5", ((BindingKey)Key.Digit5).Label);
            Assert.AreEqual("Shift", ((BindingKey)Key.RightShift).Label);
            Assert.AreEqual("Ctrl", ((BindingKey)Key.LeftCtrl).Label);
            Assert.AreEqual("`", ((BindingKey)Key.Backquote).Label);
            Assert.AreEqual("Shift-Ctrl-Alt", new KeyAction(() => "", new BindingKey[] { Key.LeftShift, Key.RightCtrl, Key.LeftAlt }, KeyType.Down, () => { }).KeyLabel);
        }

        [Test]
        public void MainKey_SkipsAllModifiers_IncludingCtrl()
        {
            // CoreUtils left Ctrl out of its modifier list, so Ctrl+S sorted under Ctrl.
            KeyAction ctrlFirst = new KeyAction(() => "", new BindingKey[] { Key.LeftCtrl, Key.S }, KeyType.Down, () => { });
            KeyAction ctrlLast = new KeyAction(() => "", new BindingKey[] { Key.S, Key.RightCtrl }, KeyType.Down, () => { });
            KeyAction onlyModifier = new KeyAction(() => "", new BindingKey[] { Key.LeftShift }, KeyType.Down, () => { });

            Assert.AreEqual((BindingKey)Key.S, ctrlFirst.MainKey);
            Assert.AreEqual((BindingKey)Key.S, ctrlLast.MainKey);
            Assert.AreEqual((BindingKey)Key.LeftShift, onlyModifier.MainKey);
        }

        [Test]
        public void Registering_WhileQuitting_ReturnsNull_InsteadOfThrowing()
        {
            // CoreUtils read Instance.m_Actions, so registering with no service (not playing, quitting) threw.
            AppTracker.RaiseOnQuit();
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("already destroyed"));

            KeyAction? action = null;
            Assert.DoesNotThrow(() => action = KeyBindings.OnKeyDown("late", Key.A, () => { }));
            Assert.IsNull(action);
        }

        [Test]
        public void NullAction_IsRefused()
        {
            Assert.Throws<ArgumentNullException>(() => KeyBindings.OnKeyDown("x", Key.A, null!));
        }
    }
}
