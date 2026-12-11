#nullable enable
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class SerializableDictionaryTests
    {
        [Serializable]
        private class Holder
        {
            public SerializableDictionary<string, int> Map = new SerializableDictionary<string, int>();
        }

        [Test]
        public void AddAndIndexer_StoreAndReadValues()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int>();
            dict.Add("a", 1);
            dict["b"] = 2;
            dict["a"] = 10;

            Assert.AreEqual(2, dict.Count);
            Assert.AreEqual(10, dict["a"]);
            Assert.AreEqual(2, dict["b"]);
            Assert.IsTrue(dict.ContainsKey("a"));
            Assert.IsFalse(dict.ContainsKey("z"));
        }

        [Test]
        public void Add_DuplicateKey_Throws()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 } };
            Assert.Throws<ArgumentException>(() => dict.Add("a", 2));
        }

        [Test]
        public void MissingKey_ThrowsOrFallsBackToDefault()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int>();
            Assert.Throws<KeyNotFoundException>(() => { int unused = dict["missing"]; });
            Assert.AreEqual(42, dict["missing", 42]);
            Assert.IsFalse(dict.TryGetValue("missing", out int value));
            Assert.AreEqual(0, value);
        }

        [Test]
        public void NullKey_Throws()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int>();
            Assert.Throws<ArgumentNullException>(() => dict.Add(null!, 1));
            Assert.Throws<ArgumentNullException>(() => dict.ContainsKey(null!));
        }

        [Test]
        public void Remove_DeletesEntryAndKeysAndValuesSkipTheHole()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 }, { "c", 3 } };

            Assert.IsTrue(dict.Remove("a"));
            Assert.IsFalse(dict.Remove("a"));

            Assert.AreEqual(2, dict.Count);
            CollectionAssert.AreEquivalent(new[] { "b", "c" }, dict.Keys);
            CollectionAssert.AreEquivalent(new[] { 2, 3 }, dict.Values);
        }

        [Test]
        public void Remove_ThenAdd_ReusesTheFreedSlot()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 } };
            dict.Remove("a");
            dict.Add("c", 3);

            Assert.AreEqual(2, dict.Count);
            Assert.AreEqual(3, dict["c"]);
            Assert.AreEqual(2, dict["b"]);
        }

        [Test]
        public void Growth_KeepsEveryEntry()
        {
            SerializableDictionary<int, string> dict = new SerializableDictionary<int, string>();
            for (int i = 0; i < 500; i++)
            {
                dict.Add(i, "v" + i);
            }

            Assert.AreEqual(500, dict.Count);
            for (int i = 0; i < 500; i++)
            {
                Assert.AreEqual("v" + i, dict[i]);
            }
        }

        [Test]
        public void ContainsValue_FindsValuesIncludingNull()
        {
            SerializableDictionary<string, string?> dict = new SerializableDictionary<string, string?> { { "a", "x" }, { "b", null } };
            Assert.IsTrue(dict.ContainsValue("x"));
            Assert.IsTrue(dict.ContainsValue(null));
            Assert.IsFalse(dict.ContainsValue("y"));
        }

        [Test]
        public void Clear_EmptiesTheDictionary()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 } };
            dict.Clear();
            Assert.AreEqual(0, dict.Count);
            Assert.IsFalse(dict.ContainsKey("a"));
            dict.Add("a", 5);
            Assert.AreEqual(5, dict["a"]);
        }

        [Test]
        public void CopyConstructor_AndAsDictionary_CopyEntries()
        {
            Dictionary<string, int> source = new Dictionary<string, int> { { "a", 1 }, { "b", 2 } };
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int>(source);

            Assert.AreEqual(2, dict.Count);
            Dictionary<string, int> copy = dict.AsDictionary;
            Assert.AreEqual(1, copy["a"]);
            Assert.AreEqual(2, copy["b"]);
        }

        [Test]
        public void Comparer_IsUsedForKeys()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Key", 1 } };
            Assert.AreEqual(1, dict["KEY"]);
        }

        [Test]
        public void Enumeration_ReturnsLiveEntriesOnly()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 }, { "c", 3 } };
            dict.Remove("b");

            int sum = 0;
            int count = 0;
            foreach (KeyValuePair<string, int> pair in dict)
            {
                sum += pair.Value;
                count++;
            }

            Assert.AreEqual(2, count);
            Assert.AreEqual(4, sum);
        }

        [Test]
        public void Enumeration_ModifiedDuringLoop_Throws()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 } };
            Assert.Throws<InvalidOperationException>(() =>
            {
                foreach (KeyValuePair<string, int> pair in dict)
                {
                    dict[pair.Key] = 99;
                }
            });
        }

        [Test]
        public void CopyTo_WritesLiveEntries()
        {
            SerializableDictionary<string, int> dict = new SerializableDictionary<string, int> { { "a", 1 }, { "b", 2 } };
            dict.Remove("a");
            KeyValuePair<string, int>[] array = new KeyValuePair<string, int>[2];
            dict.CopyTo(array, 1);
            Assert.AreEqual("b", array[1].Key);
            Assert.Throws<ArgumentException>(() => dict.CopyTo(new KeyValuePair<string, int>[1], 1));
        }

        [Test]
        public void Serialization_RoundTripsThroughJsonUtility()
        {
            Holder original = new Holder();
            for (int i = 0; i < 20; i++)
            {
                original.Map.Add("key" + i, i * 3);
            }

            original.Map.Remove("key4");
            original.Map["key7"] = -1;

            string json = JsonUtility.ToJson(original);
            Holder loaded = JsonUtility.FromJson<Holder>(json);

            Assert.AreEqual(19, loaded.Map.Count);
            Assert.IsFalse(loaded.Map.ContainsKey("key4"));
            Assert.AreEqual(-1, loaded.Map["key7"]);
            Assert.AreEqual(57, loaded.Map["key19"]);
            CollectionAssert.AreEquivalent(original.Map.Keys, loaded.Map.Keys);

            // The loaded copy is still a working dictionary.
            loaded.Map.Add("fresh", 1);
            Assert.AreEqual(20, loaded.Map.Count);
            Assert.AreEqual(1, loaded.Map["fresh"]);
        }

        [Test]
        public void Serialization_EmptyDictionaryStaysUsable()
        {
            Holder loaded = JsonUtility.FromJson<Holder>(JsonUtility.ToJson(new Holder()));
            Assert.AreEqual(0, loaded.Map.Count);
            loaded.Map.Add("a", 1);
            Assert.AreEqual(1, loaded.Map["a"]);
        }
    }
}
