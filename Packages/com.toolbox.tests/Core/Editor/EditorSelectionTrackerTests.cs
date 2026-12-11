#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class EditorSelectionTrackerTests
    {
        private GameObject _a = null!;
        private GameObject _b = null!;
        private List<Object?> _active = null!;
        private List<Object[]> _all = null!;

        private void OnActive(Object? o) => _active.Add(o);

        private void OnAll(Object[] o) => _all.Add(o);

        [SetUp]
        public void SetUp()
        {
            _a = new GameObject("a");
            _b = new GameObject("b");
            _active = new List<Object?>();
            _all = new List<Object[]>();
            EditorSelectionTracker.Reset();
            EditorSelectionTracker.SelectionChanged += OnActive;
            EditorSelectionTracker.SelectedObjectsChanged += OnAll;
        }

        [TearDown]
        public void TearDown()
        {
            EditorSelectionTracker.SelectionChanged -= OnActive;
            EditorSelectionTracker.SelectedObjectsChanged -= OnAll;
            EditorSelectionTracker.Reset();
            Object.DestroyImmediate(_a);
            Object.DestroyImmediate(_b);
        }

        [Test]
        public void Poll_NewSelection_RaisesBothEvents()
        {
            Assert.IsTrue(EditorSelectionTracker.Poll(_a, new Object[] { _a }));
            Assert.AreEqual(new Object?[] { _a }, _active);
            Assert.AreEqual(1, _all.Count);
        }

        [Test]
        public void Poll_SameSelection_RaisesNothing()
        {
            EditorSelectionTracker.Poll(_a, new Object[] { _a });
            Assert.IsFalse(EditorSelectionTracker.Poll(_a, new Object[] { _a }));
            Assert.AreEqual(1, _active.Count);
        }

        [Test]
        public void Poll_DifferentActive_RaisesAgain()
        {
            EditorSelectionTracker.Poll(_a, new Object[] { _a });
            Assert.IsTrue(EditorSelectionTracker.Poll(_b, new Object[] { _b }));
            Assert.AreEqual(2, _active.Count);
        }

        [Test]
        public void Poll_SameActiveAndCountButDifferentOtherObject_RaisesAgain()
        {
            // The original compared only the active object and the count, so this swap went unnoticed.
            EditorSelectionTracker.Poll(_a, new Object[] { _a, _b });
            GameObject c = new GameObject("c");
            try
            {
                Assert.IsTrue(EditorSelectionTracker.Poll(_a, new Object[] { _a, c }));
            }
            finally
            {
                Object.DestroyImmediate(c);
            }
        }

        [Test]
        public void Poll_ClearedSelection_RaisesWithNullActive()
        {
            EditorSelectionTracker.Poll(_a, new Object[] { _a });
            Assert.IsTrue(EditorSelectionTracker.Poll(null, new Object[0]));
            Assert.IsNull(_active[1]);
            Assert.AreEqual(0, _all[1].Length);
        }
    }
}
