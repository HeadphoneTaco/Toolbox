#nullable enable
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>SaveLoadVariables over several frames: PlayerPrefs save on change, load on Awake, reset, no leaks.</summary>
    public class SaveLoadVariablesPlayTests
    {
        private const string ScoreName = "slvPlayScore";
        private const string LabelName = "slvPlayLabel";
        private const string ForeignKey = "slvPlayForeignKey";

        private GameVariableInt _score = null!;
        private GameVariableString _label = null!;
        private GameVariableBucket _bucket = null!;
        private GameEvent _reset = null!;
        private GameObject? _go;

        [SetUp]
        public void SetUp()
        {
            SingletonRegistry.ResetAll();
            ClearKeys();
            _score = Make<GameVariableInt>(ScoreName);
            _label = Make<GameVariableString>(LabelName);
            _reset = Make<GameEvent>("slvPlayReset");
            _bucket = ScriptableObject.CreateInstance<GameVariableBucket>();
            _bucket.AssetRefs.Add(new AssetReference(_score, ScoreName, "g1"));
            _bucket.AssetRefs.Add(new AssetReference(_label, LabelName, "g2"));
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
            {
                Object.DestroyImmediate(_go);
            }

            Object.DestroyImmediate(_score);
            Object.DestroyImmediate(_label);
            Object.DestroyImmediate(_reset);
            Object.DestroyImmediate(_bucket);
            ClearKeys();
            SingletonRegistry.ResetAll();
        }

        private static void ClearKeys()
        {
            PlayerPrefs.DeleteKey(SaveLoadVariables.KeyPrefix + ScoreName);
            PlayerPrefs.DeleteKey(SaveLoadVariables.KeyPrefix + LabelName);
            PlayerPrefs.DeleteKey(ScoreName);
            PlayerPrefs.DeleteKey(ForeignKey);
            PlayerPrefs.Save();
        }

        private static T Make<T>(string name) where T : ScriptableObject
        {
            T v = ScriptableObject.CreateInstance<T>();
            v.name = name;
            (v as BaseGameVariable)?.ResetValue();
            return v;
        }

        private SaveLoadVariables Create(bool withReset = true)
        {
            _go = new GameObject("SaveLoadTest");
            _go.SetActive(false);
            SaveLoadVariables slv = _go.AddComponent<SaveLoadVariables>();
            typeof(SaveLoadVariables).GetField("_gameVariablesToSave", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(slv, _bucket);
            if (withReset)
            {
                typeof(SaveLoadVariables).GetField("_resetProgressEvent", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(slv, _reset);
            }

            _go.SetActive(true);
            return slv;
        }

        private static string Key(string name) => SaveLoadVariables.KeyPrefix + name;

        [UnityTest]
        public IEnumerator Change_IsWrittenToPlayerPrefs_UnderThePrefixedKey()
        {
            Create();
            yield return null;

            _score.Value = 33;
            yield return null;

            Assert.AreEqual("33", PlayerPrefs.GetString(Key(ScoreName)));
            Assert.IsFalse(PlayerPrefs.HasKey(ScoreName), "The bare asset name is not used as a key.");
        }

        [UnityTest]
        public IEnumerator Awake_LoadsSavedValues()
        {
            PlayerPrefs.SetString(Key(ScoreName), "81");
            PlayerPrefs.SetString(Key(LabelName), "back");
            Create();
            yield return null;

            Assert.AreEqual(81, _score.Value);
            Assert.AreEqual("back", _label.Value);
        }

        [UnityTest]
        public IEnumerator BadSavedText_WarnsAndLoadsTheOthers()
        {
            PlayerPrefs.SetString(Key(ScoreName), "junk");
            PlayerPrefs.SetString(Key(LabelName), "ok");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("'" + ScoreName + "'"));
            Create();
            yield return null;

            Assert.AreEqual(0, _score.Value);
            Assert.AreEqual("ok", _label.Value);
        }

        [UnityTest]
        public IEnumerator Reset_DeletesOnlyItsOwnKeys_AndRestoresInitialValues()
        {
            PlayerPrefs.SetString(ForeignKey, "keep me");
            Create();
            yield return null;
            _score.Value = 9;
            _label.Value = "changed";
            yield return null;
            Assert.IsTrue(PlayerPrefs.HasKey(Key(ScoreName)));

            _reset.Raise();
            yield return null;

            Assert.IsFalse(PlayerPrefs.HasKey(Key(ScoreName)));
            Assert.IsFalse(PlayerPrefs.HasKey(Key(LabelName)));
            Assert.AreEqual("keep me", PlayerPrefs.GetString(ForeignKey), "Reset must not wipe keys it does not own.");
            Assert.AreEqual(0, _score.Value);
            Assert.AreEqual("", _label.Value ?? "");

            _score.Value = 4;
            yield return null;
            Assert.AreEqual("4", PlayerPrefs.GetString(Key(ScoreName)), "Saving works again after a reset.");
        }

        [UnityTest]
        public IEnumerator Reset_NotifiesListenersOfTheResetValue()
        {
            Create();
            yield return null;
            _score.Value = 9;
            yield return null;

            int last = -1;
            _score.Changed += v => last = v;
            _reset.Raise();
            Assert.AreEqual(0, last);
        }

        [UnityTest]
        public IEnumerator Destroyed_StopsListeningToVariablesAndResetEvent()
        {
            Create();
            yield return null;
            Object.Destroy(_go);
            yield return null;

            _score.Value = 50;
            yield return null;
            Assert.IsFalse(PlayerPrefs.HasKey(Key(ScoreName)), "A destroyed component no longer saves.");
        }

        [UnityTest]
        public IEnumerator SubscribeAll_CalledAgain_DoesNotDoubleSave()
        {
            SaveLoadVariables slv = Create();
            yield return null;
            SaveLoadVariables.SubscribeAll();
            SaveLoadVariables.SubscribeAll();

            int writes = 0;
            // One handler per variable: changing the value writes the same key; count raises instead via the field.
            FieldInfo handlers = typeof(SaveLoadVariables).GetField("_handlers", BindingFlags.Instance | BindingFlags.NonPublic)!;
            writes = ((System.Collections.IDictionary)handlers.GetValue(slv)!).Count;
            Assert.AreEqual(2, writes);
        }

        [UnityTest]
        public IEnumerator DuplicateNames_AreLoudlyRejected_AndNotSaved()
        {
            GameVariableInt twin = Make<GameVariableInt>(ScoreName);
            _bucket.AssetRefs.Add(new AssetReference(twin, ScoreName, "g3"));
            try
            {
                LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("'" + ScoreName + "'"));
                Create();
                yield return null;

                _score.Value = 5;
                yield return null;
                Assert.IsFalse(PlayerPrefs.HasKey(Key(ScoreName)));
            }
            finally
            {
                Object.DestroyImmediate(twin);
            }
        }
    }
}
