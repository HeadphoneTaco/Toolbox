#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>Creates scene objects and a temporary prefab asset under Assets/, and removes them afterwards.</summary>
    public abstract class SceneCommandTestBase
    {
        private const string PrefabPath = "Assets/ToolboxSceneCommandsTestPrefab.prefab";

        private readonly List<GameObject> _created = new List<GameObject>();

        [SetUp]
        public void BaseSetUp()
        {
            Undo.ClearAll();
        }

        [TearDown]
        public void BaseTearDown()
        {
            foreach (GameObject go in _created)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            _created.Clear();
            AssetDatabase.DeleteAsset(PrefabPath);
            Undo.ClearAll();
        }

        protected GameObject Make(string name, Vector3? position = null, Transform? parent = null)
        {
            GameObject go = new GameObject(name);
            _created.Add(go);
            go.transform.SetParent(parent, false);
            go.transform.position = position ?? Vector3.zero;
            return go;
        }

        protected GameObject MakeCube(string name, Vector3 position, Transform? parent = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _created.Add(go);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            return go;
        }

        /// <summary>
        /// Saves a prefab "Prefab" with a child "Child" at local (1,0,0), an inactive child "Hidden" at local
        /// (0,1,0) and a BoxCollider on the root, and returns a scene instance of it.
        /// </summary>
        protected GameObject MakePrefabInstance()
        {
            GameObject source = new GameObject("Prefab");
            source.AddComponent<BoxCollider>().size = Vector3.one;
            new GameObject("Child").transform.SetParent(source.transform, false);
            source.transform.Find("Child").localPosition = new Vector3(1, 0, 0);
            GameObject hidden = new GameObject("Hidden");
            hidden.transform.SetParent(source.transform, false);
            hidden.transform.localPosition = new Vector3(0, 1, 0);
            hidden.SetActive(false);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(source, PrefabPath);
            Object.DestroyImmediate(source);
            Assert.IsNotNull(asset, "temporary prefab was not created");

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            _created.Add(instance);
            return instance;
        }

        protected static GameObject LoadPrefabAsset()
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        }

        protected static void AssertNear(Vector3 expected, Vector3 actual, string message = "")
        {
            Assert.AreEqual(0f, Vector3.Distance(expected, actual), 0.001f, $"{message} expected {expected} got {actual}");
        }
    }
}
