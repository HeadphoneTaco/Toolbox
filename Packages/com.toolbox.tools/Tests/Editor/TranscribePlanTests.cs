#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using Toolbox.Tools.Tests.PlayMode;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    public class TranscribePlanTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _created)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
        }

        private GameObject Make(string name, GameObject? parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent.transform, false);
            }
            else
            {
                _created.Add(go);
            }

            return go;
        }

        private static TranscribeTestBehaviour Behaviour(GameObject go)
        {
            return go.AddComponent<TranscribeTestBehaviour>();
        }

        // Matching

        [Test]
        public void MatchChildren_PairsByNameIgnoringCaseBeforePosition()
        {
            GameObject source = Make("S");
            Make("Arm", source);
            Make("Leg", source);
            GameObject target = Make("T");
            Make("leg", target);
            Make("ARM", target);

            List<KeyValuePair<Transform, Transform?>> pairs = TranscribePlan.MatchChildren(source.transform, target.transform);

            Assert.AreEqual("ARM", pairs[0].Value!.name);
            Assert.AreEqual("leg", pairs[1].Value!.name);
        }

        [Test]
        public void MatchChildren_FallsBackToSiblingPosition()
        {
            GameObject source = Make("S");
            Make("Arm", source);
            Make("Leg", source);
            GameObject target = Make("T");
            Make("Foo", target);
            Make("Bar", target);

            List<KeyValuePair<Transform, Transform?>> pairs = TranscribePlan.MatchChildren(source.transform, target.transform);

            Assert.AreEqual("Foo", pairs[0].Value!.name);
            Assert.AreEqual("Bar", pairs[1].Value!.name);
        }

        [Test]
        public void MatchChildren_NameMatchWinsOverPositionAndAPositionIsUsedOnce()
        {
            GameObject source = Make("S");
            Make("Arm", source);
            Make("Leg", source);
            GameObject target = Make("T");
            Make("Leg", target);
            Make("Other", target);

            List<KeyValuePair<Transform, Transform?>> pairs = TranscribePlan.MatchChildren(source.transform, target.transform);

            // Arm has no name match; position 0 is already taken by Leg, so Arm gets nothing.
            Assert.IsNull(pairs[0].Value);
            Assert.AreEqual("Leg", pairs[1].Value!.name);
            Assert.AreEqual(0, pairs[1].Value!.GetSiblingIndex());
        }

        [Test]
        public void MatchChildren_DuplicateNamesPairInOrder()
        {
            GameObject source = Make("S");
            Make("Wheel", source);
            Make("Wheel", source);
            Make("Wheel", source);
            GameObject target = Make("T");
            Make("Wheel", target);
            Make("Wheel", target);

            List<KeyValuePair<Transform, Transform?>> pairs = TranscribePlan.MatchChildren(source.transform, target.transform);

            Assert.AreSame(target.transform.GetChild(0), pairs[0].Value);
            Assert.AreSame(target.transform.GetChild(1), pairs[1].Value);
            Assert.IsNull(pairs[2].Value);
        }

        [Test]
        public void MatchChildren_MissingTargetChildrenGiveNull()
        {
            GameObject source = Make("S");
            Make("Arm", source);

            List<KeyValuePair<Transform, Transform?>> pairs = TranscribePlan.MatchChildren(source.transform, null);

            Assert.AreEqual(1, pairs.Count);
            Assert.IsNull(pairs[0].Value);
        }

        [Test]
        public void Build_MatchesExistingComponentOfTheSameTypeOnce()
        {
            GameObject source = Make("S");
            Behaviour(source);
            Behaviour(source);
            GameObject target = Make("T");
            TranscribeTestBehaviour existing = Behaviour(target);

            TranscribePlan plan = TranscribePlan.Build(source, target);

            Assert.AreEqual(2, plan.Root.Components.Count);
            Assert.AreSame(existing, plan.Root.Components[0].Target);
            Assert.IsNull(plan.Root.Components[1].Target);
        }

        [Test]
        public void Build_LeavesOutTransformAndRendererComponents()
        {
            GameObject source = Make("S");
            source.AddComponent<MeshFilter>();
            source.AddComponent<MeshRenderer>();
            GameObject target = Make("T");

            TranscribePlan plan = TranscribePlan.Build(source, target);

            Assert.AreEqual(0, plan.Root.Components.Count);
            Assert.IsFalse(plan.Root.IsImportant);
        }

        // Validation

        [Test]
        public void Validate_RejectsMissingSameNestedAndAssetObjects()
        {
            GameObject a = Make("A");
            GameObject child = Make("Child", a);

            Assert.IsNotNull(TranscribePlan.Validate(null, a));
            Assert.IsNotNull(TranscribePlan.Validate(a, null));
            Assert.IsNotNull(TranscribePlan.Validate(a, a));
            Assert.IsNotNull(TranscribePlan.Validate(a, child));
            Assert.IsNotNull(TranscribePlan.Validate(child, a));
            Assert.IsNull(TranscribePlan.Validate(a, Make("B")));
        }

        [Test]
        public void Build_ThrowsForInvalidPair()
        {
            GameObject a = Make("A");
            Assert.Throws<System.ArgumentException>(() => TranscribePlan.Build(a, a));
        }

        // Copying

        [Test]
        public void TranscribeAll_CopiesValuesToExistingComponentWithoutAddingAnother()
        {
            GameObject source = Make("S");
            Behaviour(source).Value = 42;
            GameObject target = Make("T");
            TranscribeTestBehaviour existing = Behaviour(target);

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreEqual(42, existing.Value);
            Assert.AreEqual(1, target.GetComponents<TranscribeTestBehaviour>().Length);
            Assert.AreEqual(1, result.ComponentsCopied);
        }

        [Test]
        public void TranscribeAll_AddsMissingComponent()
        {
            GameObject source = Make("S");
            Behaviour(source).Value = 7;
            GameObject target = Make("T");

            TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreEqual(7, target.GetComponent<TranscribeTestBehaviour>().Value);
        }

        [Test]
        public void TranscribeAll_CopiesIntoMatchedChildren()
        {
            GameObject source = Make("S");
            Behaviour(Make("Arm", source)).Value = 3;
            GameObject target = Make("T");
            GameObject targetArm = Make("arm", target);

            TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreEqual(3, targetArm.GetComponent<TranscribeTestBehaviour>().Value);
        }

        [Test]
        public void TranscribeAll_MissingChildWithoutCreateWarnsAndCreatesNothing()
        {
            GameObject source = Make("S");
            Behaviour(Make("Arm", source));
            GameObject target = Make("T");

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreEqual(0, target.transform.childCount);
            Assert.AreEqual(0, result.ComponentsCopied);
            Assert.AreEqual(1, result.Warnings.Count);
        }

        [Test]
        public void TranscribeAll_MissingChildWithCreateMakesItWithNameTransformAndLayer()
        {
            GameObject source = Make("S");
            GameObject arm = Make("Arm", source);
            arm.transform.localPosition = new Vector3(1, 2, 3);
            arm.transform.localScale = new Vector3(2, 2, 2);
            arm.layer = 5;
            Behaviour(arm).Value = 9;
            GameObject target = Make("T");

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(true);

            Assert.AreEqual(1, result.ObjectsCreated);
            Transform created = target.transform.Find("Arm");
            Assert.IsNotNull(created);
            Assert.AreEqual(new Vector3(1, 2, 3), created.localPosition);
            Assert.AreEqual(new Vector3(2, 2, 2), created.localScale);
            Assert.AreEqual(5, created.gameObject.layer);
            Assert.AreEqual(9, created.GetComponent<TranscribeTestBehaviour>().Value);
        }

        [Test]
        public void TranscribeAll_CreatesMissingParentsOfADeepObject()
        {
            GameObject source = Make("S");
            GameObject deep = Make("Deep", Make("Mid", source));
            Behaviour(deep);
            GameObject target = Make("T");

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(true);

            Assert.AreEqual(2, result.ObjectsCreated);
            Assert.IsNotNull(target.transform.Find("Mid/Deep"));
        }

        [Test]
        public void TranscribeAll_SkipsComponentsThatAreSwitchedOff()
        {
            GameObject source = Make("S");
            Behaviour(source).Value = 5;
            GameObject target = Make("T");
            TranscribePlan plan = TranscribePlan.Build(source, target);
            plan.Root.Components[0].Enabled = false;

            TranscribeResult result = plan.TranscribeAll(false);

            Assert.AreEqual(0, result.ComponentsCopied);
            Assert.IsNull(target.GetComponent<TranscribeTestBehaviour>());
        }

        [Test]
        public void TranscribeAll_ComponentThatBringsInARequiredOneDoesNotAddItTwice()
        {
            GameObject source = Make("S");
            source.AddComponent<TranscribeNeedsRigidbody>();
            source.GetComponent<Rigidbody>().mass = 4;
            GameObject target = Make("T");
            TranscribePlan plan = TranscribePlan.Build(source, target);
            // Put the component that needs a Rigidbody ahead of the Rigidbody, so adding it creates the Rigidbody first.
            plan.Root.Components.Sort((x, y) => x.Source is Rigidbody ? 1 : -1);

            TranscribeResult result = plan.TranscribeAll(false);

            Assert.AreEqual(1, target.GetComponents<Rigidbody>().Length);
            Assert.AreEqual(4f, target.GetComponent<Rigidbody>().mass);
            Assert.AreEqual(0, result.Warnings.Count);
        }

        // References

        [Test]
        public void TranscribeAll_RewritesReferencesToObjectsInsideTheSource()
        {
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            TranscribeTestBehaviour behaviour = Behaviour(source);
            behaviour.ObjectRef = sourceArm;
            behaviour.TransformRef = sourceArm.transform;
            behaviour.ObjectList = new[] { sourceArm, source };
            GameObject target = Make("T");
            GameObject targetArm = Make("Arm", target);

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(false);

            TranscribeTestBehaviour copy = target.GetComponent<TranscribeTestBehaviour>();
            Assert.AreSame(targetArm, copy.ObjectRef);
            Assert.AreSame(targetArm.transform, copy.TransformRef);
            Assert.AreSame(targetArm, copy.ObjectList[0]);
            Assert.AreSame(target, copy.ObjectList[1]);
            Assert.AreEqual(4, result.ReferencesRewritten);
        }

        [Test]
        public void TranscribeAll_LeavesReferencesOutsideTheSourceAlone()
        {
            GameObject outside = Make("Outside");
            GameObject source = Make("S");
            TranscribeTestBehaviour behaviour = Behaviour(source);
            behaviour.ObjectRef = outside;
            behaviour.BehaviourRef = Behaviour(outside);
            GameObject target = Make("T");

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(false);

            TranscribeTestBehaviour copy = target.GetComponent<TranscribeTestBehaviour>();
            Assert.AreSame(outside, copy.ObjectRef);
            Assert.AreSame(outside.GetComponent<TranscribeTestBehaviour>(), copy.BehaviourRef);
            Assert.AreEqual(0, result.ReferencesRewritten);
        }

        [Test]
        public void TranscribeAll_RewritesReferenceToInactiveTargetObject()
        {
            // CoreUtils looked the target up with GameObject.Find, which never finds inactive objects.
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            Behaviour(source).ObjectRef = sourceArm;
            GameObject target = Make("T");
            GameObject targetArm = Make("Arm", target);
            targetArm.SetActive(false);

            TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreSame(targetArm, target.GetComponent<TranscribeTestBehaviour>().ObjectRef);
        }

        [Test]
        public void TranscribeAll_RewritesToTheMatchedObjectWhenNamesAreDuplicated()
        {
            // CoreUtils looked the target up by scene path, so a duplicate name always found the first one.
            GameObject source = Make("S");
            Make("Wheel", source);
            GameObject secondWheel = Make("Wheel", source);
            Behaviour(source).ObjectRef = secondWheel;
            GameObject target = Make("T");
            Make("Wheel", target);
            GameObject targetSecond = Make("Wheel", target);

            TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreSame(targetSecond, target.GetComponent<TranscribeTestBehaviour>().ObjectRef);
        }

        [Test]
        public void TranscribeAll_ComponentReferencePointsAtTheMatchingComponentWhenThereAreTwo()
        {
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            TranscribeTestBehaviour first = Behaviour(sourceArm);
            TranscribeTestBehaviour second = Behaviour(sourceArm);
            Behaviour(source).BehaviourRef = second;
            GameObject target = Make("T");
            GameObject targetArm = Make("Arm", target);

            TranscribePlan.Build(source, target).TranscribeAll(false);

            TranscribeTestBehaviour[] copies = targetArm.GetComponents<TranscribeTestBehaviour>();
            Assert.AreSame(copies[1], target.GetComponent<TranscribeTestBehaviour>().BehaviourRef);
            Assert.AreNotSame(first, copies[0]);
        }

        [Test]
        public void TranscribeAll_KeepsAReferenceWhoseTargetObjectIsMissing()
        {
            // CoreUtils set the reference to null when the target object had no matching component.
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            Behaviour(source).ObjectRef = sourceArm;
            GameObject target = Make("T");

            TranscribeResult result = TranscribePlan.Build(source, target).TranscribeAll(false);

            Assert.AreSame(sourceArm, target.GetComponent<TranscribeTestBehaviour>().ObjectRef);
            Assert.AreEqual(0, result.ReferencesRewritten);
            Assert.AreEqual(1, result.Warnings.Count);
        }

        [Test]
        public void TranscribeAll_KeepsAComponentReferenceWhenTheTargetObjectLacksThatComponent()
        {
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            TranscribeTestBehaviour armBehaviour = Behaviour(sourceArm);
            armBehaviour.Value = 1;
            Behaviour(source).BehaviourRef = armBehaviour;
            GameObject target = Make("T");
            Make("Arm", target);
            TranscribePlan plan = TranscribePlan.Build(source, target);
            plan.Root.Children[0].Components[0].Enabled = false;

            TranscribeResult result = plan.TranscribeAll(false);

            Assert.AreSame(armBehaviour, target.GetComponent<TranscribeTestBehaviour>().BehaviourRef);
            Assert.AreEqual(1, result.Warnings.Count);
        }

        [Test]
        public void TranscribeAll_DoesNotRewriteComponentsThatWereSwitchedOff()
        {
            GameObject source = Make("S");
            GameObject sourceArm = Make("Arm", source);
            Behaviour(source).ObjectRef = sourceArm;
            GameObject target = Make("T");
            GameObject targetArm = Make("Arm", target);
            TranscribeTestBehaviour existing = Behaviour(target);
            existing.ObjectRef = sourceArm;
            TranscribePlan plan = TranscribePlan.Build(source, target);
            plan.Root.Components[0].Enabled = false;

            plan.TranscribeAll(false);

            Assert.AreSame(sourceArm, existing.ObjectRef);
            Assert.IsNotNull(targetArm);
        }

        // Single component and undo

        [Test]
        public void TranscribeComponent_CopiesOnlyThatComponent()
        {
            GameObject source = Make("S");
            Behaviour(source).Value = 11;
            source.AddComponent<TranscribeNeedsRigidbody>();
            GameObject target = Make("T");
            TranscribePlan plan = TranscribePlan.Build(source, target);
            TranscribeComponentEntry entry = plan.Root.Components.Find(e => e.Source is TranscribeTestBehaviour)!;

            plan.TranscribeComponent(plan.Root, entry, false);

            Assert.AreEqual(11, target.GetComponent<TranscribeTestBehaviour>().Value);
            Assert.IsNull(target.GetComponent<TranscribeNeedsRigidbody>());
        }

        [Test]
        public void TranscribeAll_IsOneUndoStep()
        {
            GameObject source = Make("S");
            Behaviour(Make("Arm", source)).Value = 2;
            Behaviour(source).Value = 1;
            GameObject target = Make("T");
            Undo.IncrementCurrentGroup();
            Undo.FlushUndoRecordObjects();

            TranscribePlan.Build(source, target).TranscribeAll(true);
            Assert.AreEqual(1, target.transform.childCount);

            Undo.PerformUndo();

            Assert.AreEqual(0, target.transform.childCount);
            Assert.IsNull(target.GetComponent<TranscribeTestBehaviour>());
        }
    }
}
