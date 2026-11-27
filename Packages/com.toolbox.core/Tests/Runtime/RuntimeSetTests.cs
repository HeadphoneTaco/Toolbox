#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.PlayMode
{
    public class RuntimeSetTests
    {
        private TestRuntimeSet _set = null!;
        private GameObject _go = null!;
        private TestRuntimeItem _item = null!;

        [SetUp]
        public void SetUp()
        {
            _set = ScriptableObject.CreateInstance<TestRuntimeSet>();

            // Build the item disabled so its set can be assigned before OnEnable runs.
            _go = new GameObject("Item");
            _go.SetActive(false);
            _item = _go.AddComponent<TestRuntimeItem>();
            _item.Set = _set;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_go);
            Object.Destroy(_set);
        }

        [Test]
        public void Add_StoresOnceAndRaisesOnAddOnce()
        {
            int added = 0;
            _set.OnAdd += _ => added++;

            _set.Add(_item);
            _set.Add(_item);

            Assert.AreEqual(1, _set.Items.Count);
            Assert.AreEqual(1, added);
        }

        [Test]
        public void Remove_DeletesOnceAndRaisesOnRemoveOnce()
        {
            int removed = 0;
            _set.OnRemove += _ => removed++;
            _set.Add(_item);

            _set.Remove(_item);
            _set.Remove(_item);

            Assert.AreEqual(0, _set.Items.Count);
            Assert.AreEqual(1, removed);
        }

        [Test]
        public void EnablingAndDisablingAnItem_AddsAndRemovesIt()
        {
            _go.SetActive(true);
            Assert.AreEqual(1, _set.Items.Count);
            Assert.AreSame(_item, _set.Items[0]);

            _go.SetActive(false);
            Assert.AreEqual(0, _set.Items.Count);
        }
    }
}
