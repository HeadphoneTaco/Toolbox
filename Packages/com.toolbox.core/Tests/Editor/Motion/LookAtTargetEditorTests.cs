#nullable enable
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Tests.Editor
{
    public class LookAtTargetEditorTests
    {
        private GameObject? _a;
        private GameObject? _b;
        private GameObject? _target;

        [SetUp]
        public void SetUp()
        {
            _target = new GameObject("lookTarget");
            _target.transform.position = new Vector3(10, 0, 0);
            _a = MakeLooker("lookA");
            _b = MakeLooker("lookB");
            Undo.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject? go in new[] { _a, _b, _target })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        private GameObject MakeLooker(string name)
        {
            GameObject go = new GameObject(name);
            LookAtTarget look = go.AddComponent<LookAtTarget>();
            SerializedObject so = new SerializedObject(look);
            so.FindProperty("_target").objectReferenceValue = _target!.transform;
            so.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        [Test]
        public void Inspector_HasTheUpdateButton()
        {
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(_a!.GetComponent<LookAtTarget>());
            try
            {
                Assert.IsInstanceOf<LookAtTargetEditor>(editor);
                VisualElement root = editor.CreateInspectorGUI();
                Button? button = root.Q<Button>(LookAtTargetEditor.ButtonName);
                Assert.NotNull(button);
                Assert.AreEqual("Update Look At Target", button!.text);
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }
        }

        [Test]
        public void UpdateLook_TurnsEveryTargetAsOneNamedUndoStep_AndUndoRestoresAll()
        {
            Quaternion beforeA = _a!.transform.rotation;
            Quaternion beforeB = _b!.transform.rotation;
            int groupBefore = Undo.GetCurrentGroup();

            LookAtTargetEditor.UpdateLook(new[] { _a.GetComponent<LookAtTarget>(), _b.GetComponent<LookAtTarget>() });

            Assert.AreEqual(groupBefore + 1, Undo.GetCurrentGroup(), "exactly one undo step for both objects");
            Assert.AreEqual(LookAtTargetEditor.UndoName, Undo.GetCurrentGroupName());
            Assert.Less(Vector3.Angle(_a.transform.forward, Vector3.right), 0.01f);
            Assert.Less(Vector3.Angle(_b.transform.forward, Vector3.right), 0.01f);

            Undo.PerformUndo();

            Assert.AreEqual(0f, Quaternion.Angle(beforeA, _a.transform.rotation), 0.001f);
            Assert.AreEqual(0f, Quaternion.Angle(beforeB, _b.transform.rotation), 0.001f);
        }
    }
}
