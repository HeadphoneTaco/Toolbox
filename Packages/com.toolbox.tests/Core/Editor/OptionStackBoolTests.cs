#nullable enable
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Stack logic of OptionStackBool.</summary>
    public class OptionStackBoolTests
    {
        private OptionStackBool _stack = null!;
        private GameObject _a = null!;
        private GameObject _b = null!;
        private int _raised;

        private static OptionStackBool Make(bool initial)
        {
            OptionStackBool stack = ScriptableObject.CreateInstance<OptionStackBool>();
            stack.name = "TestStack";
            JsonUtility.FromJsonOverwrite("{\"_initialValue\":" + (initial ? "true" : "false") + "}", stack);
            stack.ResetValue();
            return stack;
        }

        [SetUp]
        public void SetUp()
        {
            _stack = Make(false);
            _a = new GameObject("A");
            _b = new GameObject("B");
            _raised = 0;
            _stack.Changed += _ => _raised++;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_a);
            Object.DestroyImmediate(_b);
            Object.DestroyImmediate(_stack);
        }

        [Test]
        public void EmptyStackHasInitialValue()
        {
            Assert.IsFalse(_stack.Value);
            Assert.AreEqual(0, _stack.OptionCount);
            Assert.IsTrue(Make(true).Value);
        }

        [Test]
        public void PushSetsValueAndPopFallsBackToInitial()
        {
            Assert.IsTrue(_stack.AddOption(_a, true));
            Assert.IsTrue(_stack.Value);
            Assert.IsFalse(_stack.RemoveOption(_a));
            Assert.IsFalse(_stack.Value);
        }

        [Test]
        public void LatestEntryWinsAndPopRevealsPreviousOne()
        {
            _stack.AddOption(_a, true);
            _stack.AddOption(_b, false);
            Assert.IsFalse(_stack.Value);
            _stack.RemoveOption(_b);
            Assert.IsTrue(_stack.Value);
            _stack.RemoveOption(_a);
            Assert.IsFalse(_stack.Value);
        }

        [Test]
        public void RemovingAnOlderEntryKeepsTheLatest()
        {
            _stack.AddOption(_a, true);
            _stack.AddOption(_b, false);
            _stack.RemoveOption(_a);
            Assert.IsFalse(_stack.Value);
            Assert.AreEqual(1, _stack.OptionCount);
        }

        [Test]
        public void AddingAgainMovesTheEntryToTheTopAndWarns()
        {
            _stack.AddOption(_a, true);
            _stack.AddOption(_b, false);
            LogAssert.Expect(LogType.Warning, "Existing pair for A found. Resetting value to True.");
            _stack.AddOption(_a, true);
            Assert.IsTrue(_stack.Value);
            Assert.AreEqual(2, _stack.OptionCount);
        }

        [Test]
        public void DestroyedControllerIsPruned()
        {
            _stack.AddOption(_a, true);
            _stack.AddOption(_b, false);
            Object.DestroyImmediate(_b);
            Assert.AreEqual(1, _stack.OptionCount);
            Assert.IsTrue(_stack.RemoveOption(_a) == false);
        }

        [Test]
        public void DestroyedControllerIsPrunedOnNextPush()
        {
            GameObject c = new GameObject("C");
            _stack.AddOption(c, true);
            Object.DestroyImmediate(c);
            _stack.AddOption(_a, false);
            Assert.AreEqual(1, _stack.OptionCount);
            Assert.IsFalse(_stack.Value);
        }

        [Test]
        public void TwoDestroyedControllersAreNotTreatedAsTheSameEntry()
        {
            // Unity's == says any two destroyed objects are equal; entries must still be told apart.
            GameObject c = new GameObject("C");
            GameObject d = new GameObject("D");
            _stack.AddOption(c, true);
            _stack.AddOption(d, true);
            Object.DestroyImmediate(c);
            Object.DestroyImmediate(d);
            Assert.AreEqual(0, _stack.OptionCount);
            Assert.IsTrue(_stack.Value, "the value is re-evaluated on the next push or pop, as in CoreUtils");

            LogAssert.Expect(LogType.Warning, "Stack option not found. Can't remove A from pair list.");
            Assert.IsFalse(_stack.RemoveOption(_a), "the next operation drops both destroyed entries: initial value is back");
        }

        [Test]
        public void EventsAreRaisedOnlyOnChange()
        {
            _stack.AddOption(_a, false);
            Assert.AreEqual(0, _raised, "pushing the value already held changes nothing");
            _stack.AddOption(_b, true);
            Assert.AreEqual(1, _raised);
            LogAssert.Expect(LogType.Warning, "Existing pair for B found. Resetting value to True.");
            _stack.AddOption(_b, true);
            Assert.AreEqual(1, _raised, "same value again changes nothing");
            _stack.RemoveOption(_b);
            Assert.AreEqual(2, _raised);
            _stack.RemoveOption(_a);
            Assert.AreEqual(2, _raised, "popping back to the same value changes nothing");
        }

        [Test]
        public void GenericEventFiresOnChange()
        {
            int generic = 0;
            _stack.GenericEvent += () => generic++;
            _stack.AddOption(_a, true);
            Assert.AreEqual(1, generic);
        }

        [Test]
        public void RemovingAnUnknownControllerWarnsAndChangesNothing()
        {
            _stack.AddOption(_a, true);
            LogAssert.Expect(LogType.Warning, "Stack option not found. Can't remove B from pair list.");
            Assert.IsTrue(_stack.RemoveOption(_b));
            Assert.AreEqual(1, _raised);
        }

        // Bug fix: a direct write used to log an error and still change the value.
        [Test]
        public void DirectSetIsRefusedAndRaisesNothing()
        {
            _stack.AddOption(_a, true);
            _raised = 0;
            LogAssert.Expect(LogType.Error, "TestStack: an Option Stack value cannot be set directly (use AddOption/RemoveOption). The value is unchanged.");
            _stack.Value = false;
            Assert.IsTrue(_stack.Value);
            Assert.AreEqual(0, _raised);
        }

        [Test]
        public void SetFromTextIsRefusedToo()
        {
            LogAssert.Expect(LogType.Error, "TestStack: an Option Stack value cannot be set directly (use AddOption/RemoveOption). The value is unchanged.");
            _stack.ValueString = "True";
            Assert.IsFalse(_stack.Value);
        }

        // Bug fix: a null controller threw a NullReferenceException (it read controller.name).
        [Test]
        public void AddOptionWithNullControllerLogsErrorAndIsIgnored()
        {
            LogAssert.Expect(LogType.Error, "TestStack: AddOption needs a live controller object; got null or a destroyed object. Ignored.");
            Assert.IsFalse(_stack.AddOption(null!, true));
            Assert.AreEqual(0, _stack.OptionCount);
        }

        [Test]
        public void RemoveOptionWithNullControllerWarnsAndIsIgnored()
        {
            _stack.AddOption(_a, true);
            LogAssert.Expect(LogType.Warning, "TestStack: RemoveOption got null or a destroyed object. Nothing to remove; destroyed controllers are pruned.");
            Assert.IsTrue(_stack.RemoveOption(null!));
            Assert.AreEqual(1, _stack.OptionCount);
        }

        // Bug fix: the pair list lived on the asset and survived a Play start with domain reload off.
        [Test]
        public void ResetValueEmptiesTheStackWithoutRaising()
        {
            _stack.AddOption(_a, true);
            _raised = 0;
            _stack.ResetValue();
            Assert.AreEqual(0, _stack.OptionCount);
            Assert.IsFalse(_stack.Value);
            Assert.AreEqual(0, _raised);
        }

        [Test]
        public void ResetStateEmptiesTheStackLikePlayStartDoes()
        {
            _stack.AddOption(_a, true);
            GameEventRegistry.ResetAll();
            Assert.AreEqual(0, _stack.OptionCount);
            Assert.IsFalse(_stack.Value);
        }
    }
}
