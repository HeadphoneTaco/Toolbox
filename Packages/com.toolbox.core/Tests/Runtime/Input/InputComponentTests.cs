#nullable enable
using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the key-press, input-action and escape-quit components.</summary>
    public class InputComponentTests : InputTestFixture
    {
        private Keyboard _keyboard = null!;
        private GameObject? _go;
        private GameEvent? _event;
        private int _raised;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _raised = 0;
            _event = ScriptableObject.CreateInstance<GameEvent>();
            _event.GenericEvent += () => _raised++;
        }

        public override void TearDown()
        {
            if (_go != null)
            {
                Object.DestroyImmediate(_go);
            }

            if (_event != null)
            {
                Object.DestroyImmediate(_event);
            }

            base.TearDown();
        }

        private T Make<T>(out GameObject go) where T : Component
        {
            go = new GameObject(typeof(T).Name);
            go.SetActive(false);
            _go = go;
            return go.AddComponent<T>();
        }

        // RaiseEventOnKeyPress

        [UnityTest]
        public IEnumerator KeyPress_DefaultKeyIsEscape_RaisesTheEvent()
        {
            RaiseEventOnKeyPress component = Make<RaiseEventOnKeyPress>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            go.SetActive(true);

            Press(_keyboard.escapeKey);
            yield return null;

            Assert.AreEqual(1, _raised);
        }

        [UnityTest]
        public IEnumerator KeyPress_OtherKey_DoesNothing()
        {
            RaiseEventOnKeyPress component = Make<RaiseEventOnKeyPress>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            UiTestUtils.Set(component, "_key", Key.F);
            go.SetActive(true);

            Press(_keyboard.escapeKey);
            yield return null;
            Assert.AreEqual(0, _raised);

            Press(_keyboard.fKey);
            yield return null;
            Assert.AreEqual(1, _raised);
        }

        [UnityTest]
        public IEnumerator KeyPress_RequiredModifiers_MustBeHeld()
        {
            RaiseEventOnKeyPress component = Make<RaiseEventOnKeyPress>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            UiTestUtils.Set(component, "_key", Key.F);
            UiTestUtils.Set(component, "_shift", true);
            UiTestUtils.Set(component, "_control", true);
            go.SetActive(true);

            Press(_keyboard.fKey);
            yield return null;
            Assert.AreEqual(0, _raised, "no modifiers held");
            Release(_keyboard.fKey);
            yield return null;

            Press(_keyboard.leftShiftKey);
            Press(_keyboard.fKey);
            yield return null;
            Assert.AreEqual(0, _raised, "Ctrl missing");
            Release(_keyboard.fKey);
            yield return null;

            Press(_keyboard.rightCtrlKey);
            Press(_keyboard.fKey);
            yield return null;
            Assert.AreEqual(1, _raised, "Shift and Ctrl held (either side)");
        }

        [UnityTest]
        public IEnumerator KeyPress_NoEventAssigned_WarnsInsteadOfThrowing()
        {
            // CoreUtils threw a NullReferenceException every press.
            RaiseEventOnKeyPress component = Make<RaiseEventOnKeyPress>(out GameObject go);
            go.SetActive(true);

            LogAssert.Expect(LogType.Warning, new Regex("no event assigned"));
            Press(_keyboard.escapeKey);
            yield return null;

            Assert.IsNotNull(component);
        }

        // RaiseGameEventOnInput

        private InputActionAsset MakeActions(string actionName)
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap map = asset.AddActionMap("test");
            map.AddAction(actionName, InputActionType.Button, "<Keyboard>/m");
            return asset;
        }

        [UnityTest]
        public IEnumerator InputEvent_RaisesWhenTheActionIsReleased_NotPressed()
        {
            InputActionAsset asset = MakeActions("Menu");
            RaiseGameEventOnInput component = Make<RaiseGameEventOnInput>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            component.Actions = asset;
            go.SetActive(true);

            Press(_keyboard.mKey);
            yield return null;
            Assert.AreEqual(0, _raised);

            Release(_keyboard.mKey);
            yield return null;
            Assert.AreEqual(1, _raised);

            Object.DestroyImmediate(asset);
        }

        [UnityTest]
        public IEnumerator InputEvent_UnknownActionName_WarnsOnce()
        {
            InputActionAsset asset = MakeActions("Other");
            RaiseGameEventOnInput component = Make<RaiseGameEventOnInput>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            component.Actions = asset;
            LogAssert.Expect(LogType.Warning, new Regex("found no input action named 'Menu'"));
            go.SetActive(true);

            yield return null;
            yield return null;

            Assert.AreEqual(0, _raised);
            Object.DestroyImmediate(asset);
        }

        [UnityTest]
        public IEnumerator InputEvent_NoEventAssigned_WarnsInsteadOfThrowing()
        {
            InputActionAsset asset = MakeActions("Menu");
            RaiseGameEventOnInput component = Make<RaiseGameEventOnInput>(out GameObject go);
            component.Actions = asset;
            go.SetActive(true);
            Press(_keyboard.mKey);
            yield return null;

            LogAssert.Expect(LogType.Warning, new Regex("no event assigned"));
            Release(_keyboard.mKey);
            yield return null;

            Object.DestroyImmediate(asset);
        }

        [UnityTest]
        public IEnumerator InputEvent_DisablingStopsItAndLeavesTheActionOff()
        {
            InputActionAsset asset = MakeActions("Menu");
            RaiseGameEventOnInput component = Make<RaiseGameEventOnInput>(out GameObject go);
            UiTestUtils.Set(component, "_event", _event);
            component.Actions = asset;
            go.SetActive(true);
            yield return null;
            InputAction action = asset.FindAction("Menu", true);
            Assert.IsTrue(action.enabled);

            go.SetActive(false);
            Assert.IsFalse(action.enabled);

            Object.DestroyImmediate(asset);
        }

        // EscapeQuit

        [UnityTest]
        public IEnumerator EscapeQuit_QuitsWhileEscapeIsHeld()
        {
            EscapeQuit component = Make<EscapeQuit>(out GameObject go);
            int quits = 0;
            component.QuitOverride = () => quits++;
            go.SetActive(true);

            yield return null;
            Assert.AreEqual(0, quits);

            Press(_keyboard.escapeKey);
            yield return null;
            Assert.GreaterOrEqual(quits, 1);
        }

        [UnityTest]
        public IEnumerator EscapeQuit_OtherKeys_DoNotQuit()
        {
            EscapeQuit component = Make<EscapeQuit>(out GameObject go);
            int quits = 0;
            component.QuitOverride = () => quits++;
            go.SetActive(true);

            Press(_keyboard.qKey);
            yield return null;

            Assert.AreEqual(0, quits);
        }

        [Test]
        public void EscapeQuit_PublicQuit_CanBeCalledFromAnEvent()
        {
            EscapeQuit component = Make<EscapeQuit>(out _);
            int quits = 0;
            component.QuitOverride = () => quits++;

            component.Quit();

            Assert.AreEqual(1, quits);
        }
    }
}
