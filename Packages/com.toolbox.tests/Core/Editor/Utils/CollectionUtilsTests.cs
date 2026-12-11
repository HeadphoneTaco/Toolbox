#nullable enable
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class CollectionUtilsTests
    {
        [Test]
        public void DictionaryFromLists_PairsKeysWithValues()
        {
            Dictionary<string, int> dict = CollectionUtils.DictionaryFromLists(new[] { "a", "b" }, new[] { 1, 2 });
            Assert.AreEqual(2, dict.Count);
            Assert.AreEqual(1, dict["a"]);
            Assert.AreEqual(2, dict["b"]);
        }

        [Test]
        public void DictionaryFromLists_NullInput_GivesEmptyDictionary()
        {
            Assert.AreEqual(0, CollectionUtils.DictionaryFromLists<string, int>(null, new[] { 1 }).Count);
            Assert.AreEqual(0, CollectionUtils.DictionaryFromLists<string, int>(new[] { "a" }, null).Count);
        }

        [Test]
        public void RandomItemFromCollection_EmptyOrNull_ReturnsDefault()
        {
            Assert.AreEqual(0, CollectionUtils.RandomItemFromCollection(new List<int>()));
            Assert.IsNull(CollectionUtils.RandomItemFromCollection<string>(null));
            Assert.AreEqual("only", CollectionUtils.RandomItemFromCollection(new[] { "only" }));
        }

        [Test]
        public void ProduceListForKey_CreatesOnceAndReuses()
        {
            Dictionary<string, List<int>> dict = new Dictionary<string, List<int>>();
            List<int> first = CollectionUtils.ProduceListForKey(dict, "k");
            first.Add(7);
            List<int> second = CollectionUtils.ProduceListForKey(dict, "k");
            Assert.AreSame(first, second);
            Assert.AreEqual(1, dict.Count);
            Assert.AreEqual(0, CollectionUtils.ProduceListForKey<string, int>(null, "k").Count);
        }

        [Test]
        public void ShuffleToNewList_KeepsEveryItem()
        {
            int[] source = { 1, 2, 3, 4, 5, 6, 7, 8 };
            IList<int> shuffled = CollectionUtils.ShuffleToNewList(source);
            Assert.AreEqual(source.Length, shuffled.Count);
            List<int> sorted = new List<int>(shuffled);
            sorted.Sort();
            CollectionAssert.AreEqual(source, sorted);
            Assert.AreEqual(0, CollectionUtils.ShuffleToNewList<int>(null).Count);
        }

        [Test]
        public void ShuffleInto_NullItem_IsIgnored()
        {
            List<string?> destination = new List<string?> { "a" };
            string? item = null;
            CollectionUtils.ShuffleInto(item, destination);
            Assert.AreEqual(1, destination.Count);
        }

        [Test]
        public void ShuffleInto_NullDestination_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => CollectionUtils.ShuffleInto(new[] { 1 }, null!));
            Assert.Throws<ArgumentNullException>(() => CollectionUtils.ShuffleInto(1, null!));
        }

        [Test]
        public void PruneDestroyed_RemovesDestroyedObjectsFromCollection()
        {
            GameObject alive = new GameObject("alive");
            GameObject dead = new GameObject("dead");
            try
            {
                List<GameObject> list = new List<GameObject> { alive, dead };
                UnityEngine.Object.DestroyImmediate(dead);
                CollectionUtils.PruneDestroyed(list);
                Assert.AreEqual(1, list.Count);
                Assert.AreSame(alive, list[0]);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(alive);
            }
        }

        [Test]
        public void PruneDestroyed_RemovesDestroyedKeysFromDictionary()
        {
            GameObject alive = new GameObject("alive");
            GameObject dead = new GameObject("dead");
            try
            {
                Dictionary<GameObject, int> dict = new Dictionary<GameObject, int> { { alive, 1 }, { dead, 2 } };
                UnityEngine.Object.DestroyImmediate(dead);
                CollectionUtils.PruneDestroyed(dict);
                Assert.AreEqual(1, dict.Count);
                Assert.IsTrue(dict.ContainsKey(alive));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(alive);
            }
        }

        [Test]
        public void FindHighestScore_ReturnsBestOrNull()
        {
            string[] words = { "a", "abc", "ab" };
            Assert.AreEqual("abc", CollectionUtils.FindHighestScore(words, w => w.Length));
            Assert.IsNull(CollectionUtils.FindHighestScore(new string[0], w => w.Length));
        }

        [Test]
        public void FirstAndLast_UseDefaultsForEmptyOrNull()
        {
            int[] items = { 4, 5, 6 };
            Assert.AreEqual(4, items.GetFirst());
            Assert.AreEqual(6, items.GetLast());
            Assert.AreEqual(9, new int[0].GetFirstOrDefault(9));
            Assert.AreEqual(9, ((IList<int>?)null).GetLastOrDefault(9));
            Assert.AreEqual(0, new List<int>().GetFirst());
        }

        [Test]
        public void ContainsWithComparison_FindsStringsIgnoringCase()
        {
            string[] list = { "Alpha", "Beta" };
            Assert.IsTrue(list.Contains("beta", StringComparison.OrdinalIgnoreCase));
            Assert.IsFalse(list.Contains("beta", StringComparison.Ordinal));
        }

        [Test]
        public void ContainsAny_ReportsAnyOverlap()
        {
            int[] list = { 1, 2, 3 };
            Assert.IsTrue(list.ContainsAny(new[] { 9, 3 }));
            Assert.IsFalse(list.ContainsAny(new[] { 8, 9 }));
            Assert.IsFalse(list.ContainsAny(new int[0]));
        }

        [Test]
        public void MoveUpAndDown_SwapNeighbours()
        {
            List<string> list = new List<string> { "a", "b", "c" };
            list.MoveUp("b");
            CollectionAssert.AreEqual(new[] { "b", "a", "c" }, list);
            list.MoveDown("b");
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, list);
        }

        [Test]
        public void MoveUp_AtTop_WarnsAndLeavesListAlone()
        {
            List<string> list = new List<string> { "a", "b" };
            LogAssert.Expect(LogType.Warning, "Can't move above index '0'.");
            list.MoveUp("a");
            CollectionAssert.AreEqual(new[] { "a", "b" }, list);
        }

        [Test]
        public void MoveDown_AtEnd_WarnsAndLeavesListAlone()
        {
            List<string> list = new List<string> { "a", "b" };
            LogAssert.Expect(LogType.Warning, "Can't move past end of list.");
            list.MoveDown("b");
            CollectionAssert.AreEqual(new[] { "a", "b" }, list);
        }

        [Test]
        public void Move_RelocatesAnItem()
        {
            List<int> list = new List<int> { 1, 2, 3, 4 };
            list.Move(0, 2);
            CollectionAssert.AreEqual(new[] { 2, 3, 1, 4 }, list);
        }
    }
}
