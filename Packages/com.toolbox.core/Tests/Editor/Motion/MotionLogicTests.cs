#nullable enable
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Edit-mode tests for the motion components whose logic runs without a frame loop.</summary>
    public class MotionLogicTests
    {
        private GameObject? _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
            {
                Object.DestroyImmediate(_root);
            }
        }

        private static void Set(object target, string field, object value)
        {
            FieldInfo? info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.NotNull(info, $"{target.GetType().Name} has no field {field}");
            info!.SetValue(target, value);
        }

        private Transform[] MakeChildren(int count)
        {
            _root = new GameObject("root");
            Transform[] children = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                children[i] = new GameObject("c" + i).transform;
                children[i].SetParent(_root.transform, false);
            }

            return children;
        }

        [Test]
        public void DistributeChildren_SpacesChildrenAlongTheAxisCentredOnTheParent()
        {
            Transform[] c = MakeChildren(3);
            DistributeChildren d = _root!.AddComponent<DistributeChildren>();
            Set(d, "_distance", 2f);

            d.Distribute();

            Assert.AreEqual(new Vector3(-2, 0, 0), c[0].localPosition);
            Assert.AreEqual(Vector3.zero, c[1].localPosition);
            Assert.AreEqual(new Vector3(2, 0, 0), c[2].localPosition);
            Assert.IsFalse(d.HasChanged);
        }

        [Test]
        public void DistributeChildren_HasChanged_IsFalseOnceTheComponentIsDestroyed()
        {
            MakeChildren(2);
            DistributeChildren d = _root!.AddComponent<DistributeChildren>();
            Assert.IsTrue(d.HasChanged, "children were never laid out");

            Object.DestroyImmediate(d);

            // CoreUtils: "this && a || b || c" kept evaluating b and c on a destroyed component and answered true.
            Assert.IsFalse(d.HasChanged);
        }

        [Test]
        public void DistributeChildrenInGrid_CentresTheRowsActuallyUsed()
        {
            // 5 children in 4 rows fill 2 columns x 3 rows; CoreUtils centred on 4 rows, so the grid sat half a step off.
            Transform[] c = MakeChildren(5);
            DistributeChildrenInGrid grid = _root!.AddComponent<DistributeChildrenInGrid>();
            Set(grid, "_rows", 4);
            Set(grid, "_distance", 1f);

            grid.Distribute();

            Assert.AreEqual(-1f, c[0].localPosition.z, 0.0001f, "first row");
            Assert.AreEqual(0f, c[2].localPosition.z, 0.0001f, "middle row sits on the parent");
            Assert.AreEqual(1f, c[4].localPosition.z, 0.0001f, "last row");
            Assert.AreEqual(-0.5f, c[0].localPosition.x, 0.0001f);
            Assert.AreEqual(0.5f, c[1].localPosition.x, 0.0001f);
        }

        [Test]
        public void DistributeChildrenInGrid_MoreRowsThanChildren_LaysOneColumn()
        {
            Transform[] c = MakeChildren(3);
            DistributeChildrenInGrid grid = _root!.AddComponent<DistributeChildrenInGrid>();
            Set(grid, "_rows", 10);
            Set(grid, "_distance", 1f);

            grid.Distribute();

            Assert.AreEqual(new Vector3(0, 0, -1), c[0].localPosition);
            Assert.AreEqual(new Vector3(0, 0, 1), c[2].localPosition);
        }

        [Test]
        public void DistributeChildrenInGrid_NoChildren_DoesNothing()
        {
            MakeChildren(0);
            DistributeChildrenInGrid grid = _root!.AddComponent<DistributeChildrenInGrid>();
            Assert.DoesNotThrow(() => grid.Distribute());
        }

        [Test]
        public void LookAtTarget_Flip_FacesAwayAndKeepsItsOwnUp_EvenWhenTheTargetIsAbove()
        {
            _root = new GameObject("looker");
            GameObject target = new GameObject("t");
            try
            {
                target.transform.position = new Vector3(3, 5, 4);
                LookAtTarget look = _root.AddComponent<LookAtTarget>();
                Set(look, "_target", target.transform);

                look.UpdateLook();
                Vector3 facing = _root.transform.forward;
                Vector3 up = _root.transform.up;

                Set(look, "_flip", true);
                look.UpdateLook();

                // CoreUtils turned around a world-space vector applied as a local axis, which tilted the result for a raised target.
                Assert.Less(Vector3.Angle(_root.transform.forward, -facing), 0.01f);
                Assert.Less(Vector3.Angle(_root.transform.up, up), 0.01f);
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void LookAtTarget_WithoutATarget_DoesNothing_EvenWithACamera()
        {
            _root = new GameObject("looker");
            GameObject cam = new GameObject("cam");
            try
            {
                cam.AddComponent<Camera>();
                cam.transform.position = new Vector3(0, 0, 10);
                UnityUtils.SetUtilCamera(cam.GetComponent<Camera>());
                Quaternion before = Quaternion.Euler(30, 60, 0);
                _root.transform.rotation = before;
                LookAtTarget look = _root.AddComponent<LookAtTarget>();

                look.UpdateLook();

                Assert.Less(Quaternion.Angle(_root.transform.rotation, before), 0.01f, "An empty target must leave the rotation alone, as in CoreUtils.");
            }
            finally
            {
                Object.DestroyImmediate(cam);
            }
        }
    }
}
