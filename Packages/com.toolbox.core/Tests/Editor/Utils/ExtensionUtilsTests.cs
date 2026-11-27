#nullable enable
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class ExtensionUtilsTests
    {
        [Test]
        public void FloatApproximately_WithAndWithoutEpsilon()
        {
            Assert.IsTrue(1f.Approximately(1f + 1e-8f));
            Assert.IsFalse(1f.Approximately(1.01f));
            Assert.IsTrue(1f.Approximately(1.01f, 0.1f));
            Assert.IsFalse(1f.Approximately(1.2f, 0.1f));
        }

        [Test]
        public void Vector3Approximately_ComparesEveryAxis()
        {
            Assert.IsTrue(new Vector3(1, 2, 3).Approximately(new Vector3(1, 2, 3)));
            Assert.IsFalse(new Vector3(1, 2, 3).Approximately(new Vector3(1, 2, 3.5f)));
            Assert.IsTrue(new Vector3(1, 2, 3).Approximately(new Vector3(1.01f, 2, 3), 0.1f));
            Assert.IsFalse(new Vector3(1, 2, 3).Approximately(new Vector3(1.5f, 2, 3), 0.1f));
        }

        [Test]
        public void RectQuaternionBoundsMatrixApproximately()
        {
            Assert.IsTrue(new Rect(1, 2, 3, 4).Approximately(new Rect(1, 2, 3, 4)));
            Assert.IsFalse(new Rect(1, 2, 3, 4).Approximately(new Rect(1, 2, 3, 5)));
            Assert.IsTrue(new Rect(1, 2, 3, 4).Approximately(new Rect(1.01f, 2, 3, 4), 0.1f));

            Assert.IsTrue(Quaternion.identity.Approximately(Quaternion.identity));
            Assert.IsFalse(Quaternion.identity.Approximately(Quaternion.Euler(0, 90, 0)));
            Assert.IsTrue(Quaternion.identity.Approximately(new Quaternion(0.001f, 0, 0, 1), 0.01f));

            Bounds a = new Bounds(Vector3.zero, Vector3.one);
            Assert.IsTrue(a.Approximately(new Bounds(Vector3.zero, Vector3.one)));
            Assert.IsFalse(a.Approximately(new Bounds(Vector3.one, Vector3.one)));

            Assert.IsTrue(Matrix4x4.identity.Approximately(Matrix4x4.identity));
            Assert.IsFalse(Matrix4x4.identity.Approximately(Matrix4x4.Scale(Vector3.one * 2)));
            Assert.IsTrue(Matrix4x4.identity.Approximately(Matrix4x4.identity, 0.01f));
        }

        [Test]
        public void DateTimeApproximately_UsesSeconds()
        {
            DateTime now = new DateTime(2020, 1, 1, 12, 0, 0);
            Assert.IsTrue(now.Approximately(now.AddSeconds(0.5)));
            Assert.IsFalse(now.Approximately(now.AddSeconds(5)));
            Assert.IsTrue(now.Approximately(now.AddSeconds(5), 10));
        }

        [Test]
        public void ApproximateAngle_WrapsAround360()
        {
            Assert.IsTrue(359f.ApproximateAngle(1f, 3f));
            Assert.IsFalse(359f.ApproximateAngle(10f, 3f));
            Assert.IsTrue(new Vector3(359, 0, 90).ApproximateAngle(new Vector3(1, 0, 90), 3f));
        }

        [Test]
        public void BoundsContains_RequiresWholeBounds()
        {
            Bounds outer = new Bounds(Vector3.zero, Vector3.one * 10);
            Assert.IsTrue(outer.Contains(new Bounds(Vector3.zero, Vector3.one)));
            Assert.IsFalse(outer.Contains(new Bounds(new Vector3(5, 0, 0), Vector3.one * 2)));
        }

        [Test]
        public void Swizzles_PickAndPlaceComponents()
        {
            Vector3 v = new Vector3(1, 2, 3);
            Assert.AreEqual(new Vector2(1, 2), v.XY());
            Assert.AreEqual(new Vector2(1, 3), v.XZ());
            Assert.AreEqual(new Vector2(2, 3), v.YZ());
            Assert.AreEqual(new Vector3(1, 2, 9), new Vector2(1, 2).XY(9));
            Assert.AreEqual(new Vector3(1, 9, 2), new Vector2(1, 2).XZ(9));
            Assert.AreEqual(new Vector3(9, 1, 2), new Vector2(1, 2).YZ(9));
        }

        [Test]
        public void WithAndZero_ReplaceComponents()
        {
            Vector3 v = new Vector3(1, 2, 3);
            Assert.AreEqual(new Vector3(7, 2, 3), v.WithX(7));
            Assert.AreEqual(new Vector3(1, 7, 3), v.WithY(7));
            Assert.AreEqual(new Vector3(1, 2, 7), v.WithZ(7));
            Assert.AreEqual(new Vector3(0, 2, 3), v.ZeroX());
            Assert.AreEqual(new Vector3(1, 0, 3), v.ZeroY());
            Assert.AreEqual(new Vector3(1, 2, 0), v.ZeroZ());
        }

        [Test]
        public void NaNAndInfinity_Detected()
        {
            Assert.IsTrue(float.NaN.IsNaN());
            Assert.IsFalse(1f.IsNaN());
            Assert.IsTrue(new Vector3(0, float.NaN, 0).IsNaN());
            Assert.IsTrue(float.PositiveInfinity.IsInfinity());
            Assert.IsTrue(new Vector3(0, 0, float.NegativeInfinity).IsInfinity());
            Assert.IsFalse(Vector3.one.IsInfinity());
        }

        [Test]
        public void Distances()
        {
            Assert.AreEqual(5f, Vector3.zero.DistanceTo(new Vector3(3, 4, 0)), 1e-5f);
            Assert.AreEqual(25f, Vector3.zero.SqrDistanceTo(new Vector3(3, 4, 0)), 1e-5f);
        }

        [Test]
        public void ForEach_VisitsItemsWithOptionalIndex()
        {
            int sum = 0;
            new[] { 1, 2, 3 }.ForEach(i => sum += i);
            Assert.AreEqual(6, sum);

            int indexSum = 0;
            new[] { 10, 20, 30 }.ForEach((item, index) => indexSum += item * index);
            Assert.AreEqual(80, indexSum);

            ((int[]?)null).ForEach(i => Assert.Fail("should not be called"));
        }

        [Test]
        public void Except_RemovesListedItems()
        {
            CollectionAssert.AreEqual(new[] { 1, 3 }, new[] { 1, 2, 3 }.Except(2).ToArray());
        }

        [Test]
        public void IndexOf_ByValueOrPredicate()
        {
            int[] items = { 5, 6, 7 };
            Assert.AreEqual(1, items.IndexOf(6));
            Assert.AreEqual(2, items.IndexOf(i => i > 6));
            Assert.AreEqual(-1, items.IndexOf(99));
            Assert.Throws<ArgumentNullException>(() => items.IndexOf((Func<int, bool>)null!));
        }

        [Test]
        public void GetRandomItem_EmptyReturnsDefaultAndSingleReturnsIt()
        {
            Assert.AreEqual(0, new int[0].GetRandomItem());
            Assert.AreEqual(8, new[] { 8 }.GetRandomItem());
            Assert.Contains(new[] { 1, 2, 3 }.GetRandomItem(), new[] { 1, 2, 3 });
        }

        [Test]
        public void MaxBy_ReturnsItemWithHighestValue()
        {
            string[] words = { "a", "abcd", "abc" };
            Assert.AreEqual("abcd", words.MaxBy(w => w.Length));
            Assert.IsNull(new string[0].MaxBy(w => w.Length));
        }

        [Test]
        public void IsEqual_ComparesArraysElementWise()
        {
            Assert.IsTrue(new[] { 1, 2 }.IsEqual(new[] { 1, 2 }));
            Assert.IsFalse(new[] { 1, 2 }.IsEqual(new[] { 1, 3 }));
            Assert.IsFalse(new[] { 1, 2 }.IsEqual(new[] { 1 }));
            Assert.IsTrue(((int[]?)null).IsEqual(null));
            Assert.IsFalse(((int[]?)null).IsEqual(new[] { 1 }));
            Assert.IsTrue(new[] { 1.0f, 2.0f }.IsEqual(new[] { 1.001f, 2.001f }, (x, y) => x.Approximately(y, 0.01f)));
        }

        [Test]
        public void NameOrNull_HandlesNullAndDestroyed()
        {
            GameObject go = new GameObject("Named");
            Assert.AreEqual("Named", go.NameOrNull());
            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual("null", go.NameOrNull());
            Assert.AreEqual("null", ((UnityEngine.Object?)null).NameOrNull());
        }

        [Test]
        public void ForwardRay_StartsAtThePositionAndPointsForward()
        {
            GameObject go = new GameObject("Ray");
            try
            {
                go.transform.position = new Vector3(1, 2, 3);
                go.transform.rotation = Quaternion.Euler(0, 90, 0);
                Ray ray = go.transform.ForwardRay();
                Assert.AreEqual(new Vector3(1, 2, 3), ray.origin);
                Assert.IsTrue(ray.direction.Approximately(Vector3.right, 1e-5f));
                Assert.Throws<ArgumentNullException>(() => ((Transform)null!).ForwardRay());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TransformApproximately_WorldAndSelf()
        {
            GameObject a = new GameObject("A");
            GameObject b = new GameObject("B");
            try
            {
                Assert.IsTrue(a.transform.Approximately(b.transform));
                b.transform.position = new Vector3(0, 5, 0);
                Assert.IsFalse(a.transform.Approximately(b.transform));
                Assert.IsFalse(a.transform.Approximately(b.transform, Space.Self));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(a);
                UnityEngine.Object.DestroyImmediate(b);
            }
        }
    }
}
