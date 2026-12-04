#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    public class SceneCommandsTests : SceneCommandTestBase
    {
        private static List<Transform?> T(params GameObject[] gos)
        {
            List<Transform?> list = new List<Transform?>();
            foreach (GameObject go in gos)
            {
                list.Add(go.transform);
            }

            return list;
        }

        [Test]
        public void Group_KeepsWorldPositionsAndSiblingOrderAndNamesGroupAfterActive()
        {
            GameObject parent = Make("Parent", new Vector3(5, 0, 0));
            GameObject a = Make("A", new Vector3(1, 2, 3), parent.transform);
            GameObject b = Make("B", new Vector3(4, 5, 6), parent.transform);
            GameObject c = Make("C", new Vector3(7, 8, 9), parent.transform);
            GameObject d = Make("D", new Vector3(0, 0, 1), parent.transform);

            GameObject? group = SceneCommands.Group(T(c, b), c.transform);

            Assert.IsNotNull(group);
            Assert.AreEqual("C Group", group!.name);
            Assert.AreSame(parent.transform, group.transform.parent);
            Assert.AreEqual(new[] { "A", "C Group", "D" }, ChildNames(parent.transform));
            Assert.AreEqual(new[] { "B", "C" }, ChildNames(group.transform), "members keep hierarchy order");
            AssertNear(new Vector3(4, 5, 6), b.transform.position);
            AssertNear(new Vector3(7, 8, 9), c.transform.position);
            AssertNear(new Vector3(1, 2, 3), a.transform.position);
            AssertNear(new Vector3(0, 0, 1), d.transform.position);
        }

        [Test]
        public void Group_SingleTargetPutsGroupAtItsPivot()
        {
            GameObject a = Make("A", new Vector3(3, 0, 0));
            GameObject? group = SceneCommands.Group(T(a), a.transform);
            AssertNear(new Vector3(3, 0, 0), group!.transform.position);
        }

        [Test]
        public void Group_MembersWithoutRenderersUseMeanPositionNotOrigin()
        {
            GameObject a = Make("A", new Vector3(2, 0, 0));
            GameObject b = Make("B", new Vector3(4, 0, 0));
            GameObject? group = SceneCommands.Group(T(a, b), a.transform);
            AssertNear(new Vector3(3, 0, 0), group!.transform.position);
        }

        [Test]
        public void Group_MembersWithRenderersUseTheRendererCenter()
        {
            GameObject a = MakeCube("A", new Vector3(0, 0, 0));
            GameObject b = MakeCube("B", new Vector3(10, 0, 0));
            GameObject? group = SceneCommands.Group(T(a, b), a.transform);
            AssertNear(new Vector3(5, 0, 0), group!.transform.position);
        }

        [Test]
        public void Group_TargetBelowAnotherTargetStaysWithItsAncestor()
        {
            GameObject a = Make("A");
            GameObject child = Make("Child", Vector3.zero, a.transform);
            GameObject? group = SceneCommands.Group(T(a, child), a.transform);
            Assert.AreSame(group!.transform, a.transform.parent);
            Assert.AreSame(a.transform, child.transform.parent);
        }

        [Test]
        public void Group_WithNothingReturnsNull()
        {
            Assert.IsNull(SceneCommands.Group(new List<Transform?>()));
        }

        [Test]
        public void Group_IsOneUndoStep()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", new Vector3(1, 0, 0), parent.transform);
            GameObject b = Make("B", new Vector3(2, 0, 0), parent.transform);
            GameObject sentinel = Make("Sentinel");
            Undo.RecordObject(sentinel.transform, "sentinel");
            sentinel.transform.position = new Vector3(9, 9, 9);
            Undo.IncrementCurrentGroup();

            SceneCommands.Group(T(a, b), a.transform);
            Undo.PerformUndo();

            Assert.AreEqual(new[] { "A", "B" }, ChildNames(parent.transform), "one undo restores the whole hierarchy");
            AssertNear(new Vector3(1, 0, 0), a.transform.position);
            AssertNear(new Vector3(9, 9, 9), sentinel.transform.position, "the earlier step is still done");
        }

        [Test]
        public void Ungroup_MovesChildrenToTheGroupsPlaceKeepingWorldPoseAndOrder()
        {
            GameObject root = Make("Root");
            GameObject before = Make("Before", Vector3.zero, root.transform);
            GameObject group = Make("Group", new Vector3(10, 0, 0), root.transform);
            group.transform.localScale = new Vector3(2, 2, 2);
            GameObject x = Make("X", Vector3.zero, group.transform);
            x.transform.position = new Vector3(11, 0, 0);
            GameObject y = Make("Y", Vector3.zero, group.transform);
            y.transform.position = new Vector3(12, 0, 0);
            GameObject after = Make("After", Vector3.zero, root.transform);

            List<GameObject> selectables = SceneCommands.Ungroup(new List<GameObject?> { group });

            Assert.AreEqual(new[] { "Before", "X", "Y", "After" }, ChildNames(root.transform));
            AssertNear(new Vector3(11, 0, 0), x.transform.position);
            AssertNear(new Vector3(12, 0, 0), y.transform.position);
            Assert.IsTrue(group == null, "the group is deleted");
            Assert.AreEqual(2, selectables.Count);
            Assert.IsTrue(before != null && after != null);
        }

        [Test]
        public void Ungroup_LeavesAChildlessTargetAlone()
        {
            GameObject lone = Make("Lone");
            List<GameObject> selectables = SceneCommands.Ungroup(new List<GameObject?> { lone });
            Assert.IsTrue(lone != null);
            CollectionAssert.AreEqual(new[] { lone }, selectables);
        }

        [Test]
        public void GroupThenUngroup_RestoresOrderAndIsOneUndoStep()
        {
            GameObject parent = Make("Parent");
            GameObject a = Make("A", new Vector3(1, 0, 0), parent.transform);
            GameObject b = Make("B", new Vector3(2, 0, 0), parent.transform);
            GameObject c = Make("C", new Vector3(3, 0, 0), parent.transform);
            GameObject? group = SceneCommands.Group(T(b), b.transform);

            Undo.IncrementCurrentGroup();
            SceneCommands.Ungroup(new List<GameObject?> { group });
            Assert.AreEqual(new[] { "A", "B", "C" }, ChildNames(parent.transform));
            AssertNear(new Vector3(2, 0, 0), b.transform.position);

            Undo.PerformUndo();
            Assert.AreEqual(new[] { "A", "B Group", "C" }, ChildNames(parent.transform), "one undo brings the group back");
            Assert.IsTrue(c != null && a != null);
        }

        [Test]
        public void Zero_ResetsPositionRotationAndScaleAndChildrenKeepWorldPosition()
        {
            GameObject target = Make("Target", new Vector3(5, 5, 5));
            target.transform.rotation = Quaternion.Euler(0, 90, 0);
            target.transform.localScale = new Vector3(2, 2, 2);
            GameObject child = Make("Child", Vector3.zero, target.transform);
            child.transform.position = new Vector3(7, 5, 5);

            SceneCommands.Zero(T(target));

            AssertNear(Vector3.zero, target.transform.position);
            Assert.AreEqual(Quaternion.identity, target.transform.rotation);
            AssertNear(Vector3.one, target.transform.localScale);
            AssertNear(new Vector3(7, 5, 5), child.transform.position, "child keeps its world position");
            Assert.AreSame(target.transform, child.transform.parent);
        }

        [Test]
        public void Zero_KeepsChildOrder()
        {
            GameObject target = Make("Target", new Vector3(1, 1, 1));
            Make("C1", Vector3.zero, target.transform);
            Make("C2", Vector3.zero, target.transform);
            Make("C3", Vector3.zero, target.transform);
            SceneCommands.Zero(T(target));
            Assert.AreEqual(new[] { "C1", "C2", "C3" }, ChildNames(target.transform));
        }

        [Test]
        public void Zero_OnAPrefabInstanceRootKeepsItsChildrenWorldPositions()
        {
            GameObject instance = MakePrefabInstance();
            instance.transform.position = new Vector3(4, 0, 0);
            Vector3 childWorld = instance.transform.Find("Child").position;

            SceneCommands.Zero(T(instance));

            AssertNear(Vector3.zero, instance.transform.position);
            AssertNear(childWorld, instance.transform.Find("Child").position);
        }

        [Test]
        public void Zero_IsOneUndoStep()
        {
            GameObject target = Make("Target", new Vector3(5, 0, 0));
            GameObject child = Make("Child", Vector3.zero, target.transform);
            Undo.IncrementCurrentGroup();

            SceneCommands.Zero(T(target));
            Undo.PerformUndo();

            AssertNear(new Vector3(5, 0, 0), target.transform.position);
            Assert.AreSame(target.transform, child.transform.parent);
        }

        [Test]
        public void ZeroToChildrenCenter_MovesPivotToRendererCenterKeepingChildren()
        {
            GameObject target = Make("Target", new Vector3(0, 0, 0));
            target.transform.localScale = new Vector3(3, 3, 3);
            GameObject a = MakeCube("A", new Vector3(10, 0, 0), target.transform);
            GameObject b = MakeCube("B", new Vector3(14, 0, 0), target.transform);
            Vector3 aWorld = a.transform.position;
            Vector3 bWorld = b.transform.position;

            SceneCommands.ZeroToChildrenCenter(T(target));

            AssertNear(new Vector3(12, 0, 0), target.transform.position);
            AssertNear(Vector3.one, target.transform.localScale);
            AssertNear(aWorld, a.transform.position);
            AssertNear(bWorld, b.transform.position);
        }

        [Test]
        public void ZeroToChildrenCenter_WithoutRenderersKeepsPositionInsteadOfGoingToOrigin()
        {
            GameObject target = Make("Target", new Vector3(5, 6, 7));
            target.transform.localScale = new Vector3(2, 2, 2);
            Make("Child", Vector3.zero, target.transform);

            SceneCommands.ZeroToChildrenCenter(T(target));

            AssertNear(new Vector3(5, 6, 7), target.transform.position);
            AssertNear(Vector3.one, target.transform.localScale);
        }

        [Test]
        public void SortSiblings_SortsByNameAndKeepsEqualNamesInOrder()
        {
            GameObject parent = Make("Parent");
            Make("Charlie", Vector3.zero, parent.transform);
            GameObject dup1 = Make("Alpha", new Vector3(1, 0, 0), parent.transform);
            Make("Bravo", Vector3.zero, parent.transform);
            GameObject dup2 = Make("Alpha", new Vector3(2, 0, 0), parent.transform);

            SceneCommands.SortSiblings(T(dup1));

            Assert.AreEqual(new[] { "Alpha", "Alpha", "Bravo", "Charlie" }, ChildNames(parent.transform));
            Assert.AreSame(dup1.transform, parent.transform.GetChild(0));
            Assert.AreSame(dup2.transform, parent.transform.GetChild(1));
        }

        [Test]
        public void SortSiblings_SortsEachParentOnItsOwn()
        {
            GameObject p1 = Make("P1");
            Make("B", Vector3.zero, p1.transform);
            GameObject p1a = Make("A", Vector3.zero, p1.transform);
            GameObject p2 = Make("P2");
            Make("Z", Vector3.zero, p2.transform);
            GameObject p2y = Make("Y", Vector3.zero, p2.transform);

            SceneCommands.SortSiblings(T(p1a, p2y));

            Assert.AreEqual(new[] { "A", "B" }, ChildNames(p1.transform));
            Assert.AreEqual(new[] { "Y", "Z" }, ChildNames(p2.transform));
        }

        [Test]
        public void SortSiblings_BelowAParentCanBeUndone()
        {
            GameObject parent = Make("Parent");
            Make("B", Vector3.zero, parent.transform);
            GameObject a = Make("A", Vector3.zero, parent.transform);
            Undo.IncrementCurrentGroup();

            SceneCommands.SortSiblings(T(a));
            Assert.AreEqual(new[] { "A", "B" }, ChildNames(parent.transform));
            Undo.PerformUndo();

            Assert.AreEqual(new[] { "B", "A" }, ChildNames(parent.transform));
        }

        [Test]
        public void SortSiblings_SortsSceneRootsOfTheTargetsScene()
        {
            GameObject rootB = Make("ZZ_SortRootB");
            GameObject rootA = Make("ZZ_SortRootA");

            SceneCommands.SortSiblings(T(rootB));

            Assert.Less(rootA.transform.GetSiblingIndex(), rootB.transform.GetSiblingIndex());
        }

        [Test]
        public void SortSiblingsAndChildren_SortsEveryLevelBelowTheSiblings()
        {
            GameObject parent = Make("Parent");
            GameObject b = Make("B", Vector3.zero, parent.transform);
            GameObject a = Make("A", Vector3.zero, parent.transform);
            Make("Z", Vector3.zero, b.transform);
            GameObject by = Make("Y", Vector3.zero, b.transform);
            GameObject deepD = Make("D", Vector3.zero, by.transform);
            Make("C", Vector3.zero, by.transform);
            Make("Q", Vector3.zero, deepD.transform);
            Make("P", Vector3.zero, deepD.transform);
            Make("N", Vector3.zero, a.transform);
            Make("M", Vector3.zero, a.transform);

            SceneCommands.SortSiblingsAndChildren(T(b));

            Assert.AreEqual(new[] { "A", "B" }, ChildNames(parent.transform));
            Assert.AreEqual(new[] { "M", "N" }, ChildNames(a.transform));
            Assert.AreEqual(new[] { "Y", "Z" }, ChildNames(b.transform));
            Assert.AreEqual(new[] { "C", "D" }, ChildNames(by.transform));
            Assert.AreEqual(new[] { "P", "Q" }, ChildNames(deepD.transform));
        }

        [Test]
        public void SortSiblings_OneLevelCommandLeavesDeeperLevelsAlone()
        {
            GameObject parent = Make("Parent");
            GameObject b = Make("B", Vector3.zero, parent.transform);
            Make("A", Vector3.zero, parent.transform);
            Make("Z", Vector3.zero, b.transform);
            Make("Y", Vector3.zero, b.transform);

            SceneCommands.SortSiblings(T(b));

            Assert.AreEqual(new[] { "A", "B" }, ChildNames(parent.transform));
            Assert.AreEqual(new[] { "Z", "Y" }, ChildNames(b.transform));
        }

        [Test]
        public void SortSiblingsAndChildren_IncludesInactiveObjects()
        {
            GameObject parent = Make("Parent");
            GameObject child = Make("Child", Vector3.zero, parent.transform);
            child.SetActive(false);
            GameObject inactiveB = Make("B", Vector3.zero, child.transform);
            inactiveB.SetActive(false);
            Make("A", Vector3.zero, child.transform);
            Make("Grand2", Vector3.zero, inactiveB.transform);
            Make("Grand0", Vector3.zero, inactiveB.transform);

            SceneCommands.SortSiblingsAndChildren(T(child));

            Assert.AreEqual(new[] { "A", "B" }, ChildNames(child.transform));
            Assert.AreEqual(new[] { "Grand0", "Grand2" }, ChildNames(inactiveB.transform));
        }

        [Test]
        public void SortSiblingsAndChildren_EqualNamesKeepTheirOrderAtEveryLevel()
        {
            GameObject parent = Make("Parent");
            GameObject dup1 = Make("Dup", new Vector3(1, 0, 0), parent.transform);
            GameObject dup2 = Make("Dup", new Vector3(2, 0, 0), parent.transform);
            GameObject inner1 = Make("Same", new Vector3(1, 0, 0), dup2.transform);
            GameObject inner2 = Make("Same", new Vector3(2, 0, 0), dup2.transform);
            Make("Aaa", Vector3.zero, dup2.transform);

            SceneCommands.SortSiblingsAndChildren(T(dup1));

            Assert.AreSame(dup1.transform, parent.transform.GetChild(0));
            Assert.AreSame(dup2.transform, parent.transform.GetChild(1));
            Assert.AreEqual(new[] { "Aaa", "Same", "Same" }, ChildNames(dup2.transform));
            Assert.AreSame(inner1.transform, dup2.transform.GetChild(1));
            Assert.AreSame(inner2.transform, dup2.transform.GetChild(2));
        }

        [Test]
        public void SortSiblingsAndChildren_SortsSceneRootsAndTheirChildren()
        {
            GameObject rootB = Make("ZZ_DeepRootB");
            GameObject rootA = Make("ZZ_DeepRootA");
            Make("Y", Vector3.zero, rootB.transform);
            Make("X", Vector3.zero, rootB.transform);

            SceneCommands.SortSiblingsAndChildren(T(rootB));

            Assert.Less(rootA.transform.GetSiblingIndex(), rootB.transform.GetSiblingIndex());
            Assert.AreEqual(new[] { "X", "Y" }, ChildNames(rootB.transform));
        }

        [Test]
        public void SortSiblingsAndChildren_IsOneUndoStepRestoringEveryLevelAndIsNamedAfterTheCommand()
        {
            GameObject parent = Make("Parent");
            GameObject b = Make("B", Vector3.zero, parent.transform);
            Make("A", Vector3.zero, parent.transform);
            GameObject y = Make("Y", Vector3.zero, b.transform);
            Make("X", Vector3.zero, b.transform);
            Make("W", Vector3.zero, y.transform);
            Make("V", Vector3.zero, y.transform);
            Undo.IncrementCurrentGroup();

            SceneCommands.SortSiblingsAndChildren(T(b));
            Assert.AreEqual("Sort Siblings And Children By Name (All Levels)", Undo.GetCurrentGroupName());
            Assert.AreEqual(new[] { "V", "W" }, ChildNames(y.transform));
            Undo.PerformUndo();

            Assert.AreEqual(new[] { "B", "A" }, ChildNames(parent.transform));
            Assert.AreEqual(new[] { "Y", "X" }, ChildNames(b.transform));
            Assert.AreEqual(new[] { "W", "V" }, ChildNames(y.transform));
        }

        private static string[] ChildNames(Transform parent)
        {
            string[] names = new string[parent.childCount];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = parent.GetChild(i).name;
            }

            return names;
        }
    }
}
