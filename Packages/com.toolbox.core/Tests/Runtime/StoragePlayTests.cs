#nullable enable
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Storage over several frames: load on Start, dirty then save on the next frame, file under persistentDataPath.</summary>
    public class StoragePlayTests
    {
        private GameObject? _go;
        private GameVariableInt? _score;
        private GameVariableString? _label;
        private string _fileName = "";

        private string FullPath => Application.persistentDataPath + "/" + _fileName + ".json";

        [SetUp]
        public void SetUp()
        {
            _fileName = "ToolboxTests/StoragePlay_" + Guid.NewGuid().ToString("N");
            _score = MakeVariable<GameVariableInt>("storagePlayScore");
            _label = MakeVariable<GameVariableString>("storagePlayLabel");
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
            {
                UnityEngine.Object.Destroy(_go);
            }

            if (_score != null)
            {
                UnityEngine.Object.DestroyImmediate(_score);
            }

            if (_label != null)
            {
                UnityEngine.Object.DestroyImmediate(_label);
            }

            if (File.Exists(FullPath))
            {
                File.Delete(FullPath);
            }

            string folder = Application.persistentDataPath + "/ToolboxTests";
            if (Directory.Exists(folder) && Directory.GetFileSystemEntries(folder).Length == 0)
            {
                Directory.Delete(folder);
            }
        }

        private static T MakeVariable<T>(string name) where T : BaseGameVariable
        {
            T v = ScriptableObject.CreateInstance<T>();
            v.name = name;
            v.ResetValue();
            return v;
        }

        private Storage MakeStorage(params BaseGameVariable[] variables)
        {
            _go = new GameObject("StorageTest");
            _go.SetActive(false);
            Storage storage = _go.AddComponent<Storage>();
            typeof(Storage).GetField("_fileName", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(storage, _fileName);
            typeof(Storage).GetField("_savedVariables", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(storage, variables);
            _go.SetActive(true);
            return storage;
        }

        [UnityTest]
        public IEnumerator Change_IsSavedOnTheNextFrame_NotImmediately()
        {
            MakeStorage(_score!, _label!);
            yield return null; // Start runs: load (no file yet) then subscribe.
            yield return null;

            _score!.Value = 12;
            Assert.IsFalse(File.Exists(FullPath), "The write waits for the next Update.");

            yield return null;
            Assert.IsTrue(File.Exists(FullPath));
            StringAssert.Contains("\"name\": \"storagePlayScore\"", File.ReadAllText(FullPath));
            StringAssert.Contains("\"value\": \"12\"", File.ReadAllText(FullPath));
        }

        [UnityTest]
        public IEnumerator SeveralChangesInOneFrame_WriteOnce_AndLaterChangesWriteAgain()
        {
            MakeStorage(_score!, _label!);
            yield return null;
            yield return null;

            _score!.Value = 1;
            _score.Value = 2;
            _label!.Value = "x";
            yield return null;
            DateTime first = File.GetLastWriteTimeUtc(FullPath);
            StringAssert.Contains("\"value\": \"2\"", File.ReadAllText(FullPath));

            yield return null;
            yield return null;
            Assert.AreEqual(first, File.GetLastWriteTimeUtc(FullPath), "No change, no new write.");

            _score.Value = 3;
            yield return null;
            StringAssert.Contains("\"value\": \"3\"", File.ReadAllText(FullPath));
        }

        [UnityTest]
        public IEnumerator Start_LoadsSavedValues_ByName_EvenWhenListOrderDiffers()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FullPath)!);
            File.WriteAllText(FullPath, "{\"variables\":[{\"name\":\"storagePlayScore\",\"value\":\"77\"},{\"name\":\"storagePlayLabel\",\"value\":\"loaded\"}]}");

            MakeStorage(_label!, _score!);
            yield return null;

            Assert.AreEqual(77, _score!.Value);
            Assert.AreEqual("loaded", _label!.Value);

            // Loading happened before subscribing, so it must not trigger a rewrite.
            DateTime written = File.GetLastWriteTimeUtc(FullPath);
            yield return null;
            yield return null;
            Assert.AreEqual(written, File.GetLastWriteTimeUtc(FullPath));
        }

        [UnityTest]
        public IEnumerator Destroyed_StopsListening()
        {
            MakeStorage(_score!);
            yield return null;
            yield return null;

            UnityEngine.Object.Destroy(_go);
            yield return null;

            _score!.Value = 5;
            yield return null;
            yield return null;
            Assert.IsFalse(File.Exists(FullPath), "A destroyed Storage no longer saves.");
        }

        [UnityTest]
        public IEnumerator BadSavedText_WarnsAndStillLoadsTheOthers()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FullPath)!);
            File.WriteAllText(FullPath, "{\"variables\":[{\"name\":\"storagePlayScore\",\"value\":\"oops\"},{\"name\":\"storagePlayLabel\",\"value\":\"fine\"}]}");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("'storagePlayScore'"));
            MakeStorage(_score!, _label!);
            yield return null;

            Assert.AreEqual(0, _score!.Value);
            Assert.AreEqual("fine", _label!.Value);
        }
    }
}
