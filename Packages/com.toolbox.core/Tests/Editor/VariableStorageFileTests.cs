#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>The Storage save file logic: path, key matching, reordering, missing entries, bad text, duplicates.</summary>
    public class VariableStorageFileTests
    {
        private readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _made)
            {
                Object.DestroyImmediate(o);
            }

            _made.Clear();
        }

        private GameVariableInt Int(string name, int value = 0)
        {
            GameVariableInt v = ScriptableObject.CreateInstance<GameVariableInt>();
            v.name = name;
            v.ResetValue();
            v.Value = value;
            _made.Add(v);
            return v;
        }

        private GameVariableString Str(string name, string value)
        {
            GameVariableString v = ScriptableObject.CreateInstance<GameVariableString>();
            v.name = name;
            v.ResetValue();
            v.Value = value;
            _made.Add(v);
            return v;
        }

        [Test]
        public void GetPath_UsesPersistentDataPath_NotDataPath()
        {
            string? path = VariableStorageFile.GetPath("Saves/Game01");
            Assert.AreEqual(Application.persistentDataPath + "/Saves/Game01.json", path);
            Assert.IsFalse(path!.StartsWith(Application.dataPath + "/"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("../escape")]
        [TestCase("a/../../escape")]
        [TestCase("C:/absolute")]
        public void GetPath_RejectsEmptyAndEscapingNames(string name)
        {
            Assert.IsNull(VariableStorageFile.GetPath(name, "/root"));
        }

        [Test]
        public void GetPath_AcceptsBackslashes()
        {
            Assert.AreEqual("/root/Saves/A.json", VariableStorageFile.GetPath("Saves\\A", "/root"));
        }

        [Test]
        public void RoundTrip_RestoresValues()
        {
            GameVariableInt a = Int("a", 5);
            GameVariableString b = Str("b", "hi");
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a, b });

            a.Value = 0;
            b.Value = "";
            Assert.IsTrue(VariableStorageFile.Apply(json, new BaseGameVariable[] { a, b }));
            Assert.AreEqual(5, a.Value);
            Assert.AreEqual("hi", b.Value);
        }

        [Test]
        public void Reordered_List_LoadsValuesIntoTheRightVariables()
        {
            GameVariableInt a = Int("a", 1);
            GameVariableInt b = Int("b", 2);
            GameVariableInt c = Int("c", 3);
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a, b, c });

            a.Value = 0;
            b.Value = 0;
            c.Value = 0;
            VariableStorageFile.Apply(json, new BaseGameVariable[] { c, a, b });

            Assert.AreEqual(1, a.Value);
            Assert.AreEqual(2, b.Value);
            Assert.AreEqual(3, c.Value);
        }

        [Test]
        public void SavedEntryWithNoVariable_IsIgnored()
        {
            GameVariableInt a = Int("a", 1);
            GameVariableInt gone = Int("gone", 9);
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a, gone });

            a.Value = 0;
            Assert.IsTrue(VariableStorageFile.Apply(json, new BaseGameVariable[] { a }));
            Assert.AreEqual(1, a.Value);
        }

        [Test]
        public void VariableWithNoSavedEntry_KeepsItsValue()
        {
            GameVariableInt a = Int("a", 1);
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a });

            GameVariableInt added = Int("added", 42);
            a.Value = 0;
            Assert.IsTrue(VariableStorageFile.Apply(json, new BaseGameVariable[] { a, added }));
            Assert.AreEqual(1, a.Value);
            Assert.AreEqual(42, added.Value);
        }

        [Test]
        public void DifferentCounts_StillLoadTheMatches()
        {
            GameVariableInt a = Int("a", 1);
            GameVariableInt b = Int("b", 2);
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a, b });

            a.Value = 0;
            b.Value = 0;
            VariableStorageFile.Apply(json, new BaseGameVariable[] { b });
            Assert.AreEqual(2, b.Value);
            Assert.AreEqual(0, a.Value);
        }

        [Test]
        public void BadText_WarnsNamingVariable_AndLoadsTheRest()
        {
            GameVariableInt bad = Int("bad", 7);
            GameVariableInt good = Int("good", 3);
            string json = "{\"variables\":[{\"name\":\"bad\",\"value\":\"not a number\"},{\"name\":\"good\",\"value\":\"10\"}]}";

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("'bad'"));
            Assert.IsTrue(VariableStorageFile.Apply(json, new BaseGameVariable[] { bad, good }));

            Assert.AreEqual(7, bad.Value);
            Assert.AreEqual(10, good.Value);
        }

        [Test]
        public void ObjectVariable_CannotBeLoaded_WarnsInsteadOfThrowing()
        {
            GameVariableGameObject go = ScriptableObject.CreateInstance<GameVariableGameObject>();
            go.name = "go";
            _made.Add(go);
            GameVariableInt good = Int("good", 3);
            string json = "{\"variables\":[{\"name\":\"go\",\"value\":\"x\"},{\"name\":\"good\",\"value\":\"4\"}]}";

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("'go'"));
            VariableStorageFile.Apply(json, new BaseGameVariable[] { go, good });
            Assert.AreEqual(4, good.Value);
        }

        [Test]
        public void DuplicateVariableNames_AreLoudlyRejected_AndNotLoaded()
        {
            GameVariableInt one = Int("same", 1);
            GameVariableInt two = Int("same", 2);
            GameVariableInt other = Int("other", 5);
            string json = "{\"variables\":[{\"name\":\"same\",\"value\":\"99\"},{\"name\":\"other\",\"value\":\"6\"}]}";

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("'same'"));
            VariableStorageFile.Apply(json, new BaseGameVariable[] { one, two, other });

            Assert.AreEqual(1, one.Value);
            Assert.AreEqual(2, two.Value);
            Assert.AreEqual(6, other.Value);
        }

        [Test]
        public void DuplicateVariableNames_AreNotSaved()
        {
            GameVariableInt one = Int("same", 1);
            GameVariableInt two = Int("same", 2);
            GameVariableInt other = Int("other", 5);

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("'same'"));
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { one, two, other });

            VariableStorageFile.StorageData data = JsonUtility.FromJson<VariableStorageFile.StorageData>(json);
            Assert.AreEqual(1, data.variables.Length);
            Assert.AreEqual("other", data.variables[0].name);
        }

        [Test]
        public void DuplicateSavedEntries_AreNotLoaded()
        {
            GameVariableInt a = Int("a", 1);
            string json = "{\"variables\":[{\"name\":\"a\",\"value\":\"8\"},{\"name\":\"a\",\"value\":\"9\"}]}";

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("'a'"));
            VariableStorageFile.Apply(json, new BaseGameVariable[] { a });
            Assert.AreEqual(1, a.Value);
        }

        [Test]
        public void NullVariableInList_IsSkipped()
        {
            GameVariableInt a = Int("a", 1);
            string json = VariableStorageFile.ToJson(new BaseGameVariable?[] { null, a });
            a.Value = 0;
            Assert.IsTrue(VariableStorageFile.Apply(json, new BaseGameVariable?[] { a, null }));
            Assert.AreEqual(1, a.Value);
        }

        [Test]
        public void MissingVariablesField_IsReportedAsNotLoaded()
        {
            GameVariableInt a = Int("a", 1);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("not loaded"));
            Assert.IsFalse(VariableStorageFile.Apply("not json at all", new BaseGameVariable[] { a }));
            Assert.AreEqual(1, a.Value);
        }

        [Test]
        public void LoadingDoesNotRaiseNothingExtra_OnlyChangedVariablesNotify()
        {
            GameVariableInt a = Int("a", 1);
            string json = VariableStorageFile.ToJson(new BaseGameVariable[] { a });
            int raised = 0;
            a.GenericEvent += () => raised++;
            VariableStorageFile.Apply(json, new BaseGameVariable[] { a });
            Assert.AreEqual(0, raised, "Loading the value the variable already has changes nothing.");
        }
    }
}
