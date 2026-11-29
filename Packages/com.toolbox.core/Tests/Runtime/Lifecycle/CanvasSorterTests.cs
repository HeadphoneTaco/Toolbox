using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.PlayMode
{
    public class CanvasSorterTests
    {
        private GameObject _camera;
        private GameObject[] _canvases;

        [SetUp]
        public void SetUp()
        {
            SingletonRegistry.ResetAll();
            _camera = new GameObject("sorter-target");
            _camera.transform.position = Vector3.zero;
            _canvases = new GameObject[3];
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject c in _canvases)
            {
                if (c)
                {
                    Object.DestroyImmediate(c);
                }
            }

            Object.DestroyImmediate(_camera);
            foreach (CanvasSorterManager m in Object.FindObjectsByType<CanvasSorterManager>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(m.gameObject);
            }

            foreach (AppTracker t in Object.FindObjectsByType<AppTracker>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(t.gameObject);
            }

            SingletonRegistry.ResetAll();
        }

        private CanvasSorter MakeCanvas(int index, float distance)
        {
            GameObject go = new GameObject("canvas-" + index);
            go.transform.position = new Vector3(0, 0, distance);
            go.AddComponent<Canvas>();
            _canvases[index] = go;
            return go.AddComponent<CanvasSorter>();
        }

        [Test]
        public void Sort_FarthestGetsLowestOrder_NearestGetsHighest()
        {
            // Created out of distance order on purpose.
            CanvasSorter mid = MakeCanvas(0, 5);
            CanvasSorter far = MakeCanvas(1, 20);
            CanvasSorter near = MakeCanvas(2, 1);

            CanvasSorterManager manager = CanvasSorterManager.Instance;
            manager.Target = _camera.transform;
            manager.Sort();

            Assert.AreEqual(0, far.Order);
            Assert.AreEqual(1, mid.Order);
            Assert.AreEqual(2, near.Order);
            Assert.AreEqual(2, _canvases[2].GetComponent<Canvas>().sortingOrder, "order is written to the Canvas");
        }

        [Test]
        public void Disabling_RemovesFromTheManager_AndOrdersCloseUp()
        {
            CanvasSorter a = MakeCanvas(0, 5);
            CanvasSorter b = MakeCanvas(1, 10);
            CanvasSorter c = MakeCanvas(2, 15);
            CanvasSorterManager manager = CanvasSorterManager.Instance;
            manager.Target = _camera.transform;
            Assert.AreEqual(3, manager.Count);

            b.enabled = false;
            Assert.AreEqual(2, manager.Count);

            manager.Sort();
            Assert.AreEqual(0, c.Order);
            Assert.AreEqual(1, a.Order);
        }

        [Test]
        public void Sort_WithDestroyedSorter_DoesNotThrow()
        {
            MakeCanvas(0, 5);
            MakeCanvas(1, 9);
            CanvasSorterManager manager = CanvasSorterManager.Instance;
            manager.Target = _camera.transform;

            Object.DestroyImmediate(_canvases[0]);
            Assert.DoesNotThrow(() => manager.Sort());
        }
    }
}
