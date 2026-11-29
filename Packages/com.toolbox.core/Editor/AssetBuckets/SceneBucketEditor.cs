#nullable enable
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for scene buckets: the scene folder, the included scenes and Update Build Scenes.</summary>
    [CustomEditor(typeof(SceneBucket))]
    public class SceneBucketEditor : Editor<SceneBucket>
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (iterator.propertyPath == "m_Script" || iterator.propertyPath == "_items")
                {
                    continue;
                }

                root.Add(new PropertyField(iterator.Copy()));
            }

            root.Bind(serializedObject);

            root.Add(new Label("Included Scenes:") { style = { unityFontStyleAndWeight = UnityEngine.FontStyle.Bold } });
            VisualElement scenes = new VisualElement { name = "IncludedScenes" };
            foreach (string item in Target.Items)
            {
                scenes.Add(new Label(item));
            }

            root.Add(scenes);

            root.Add(new Button(() =>
            {
                BucketInspectorBuilder.RunUndoable(Target, "Update Build Scenes", Target.ForceUpdateBuildScenes);
            }) { text = "Update Build Scenes", name = "UpdateBuildScenes" });

            return root;
        }

        [InitializeOnLoadMethod]
        private static void OnLoad()
        {
            AssetChangeHub.AssetsChanged -= OnAssetsChanged;
            AssetChangeHub.AssetsChanged += OnAssetsChanged;
        }

        private static void OnAssetsChanged(AssetChanges changes)
        {
            foreach (SceneBucket bucket in AssetDatabase.FindAssets("t:SceneBucket").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<SceneBucket>))
            {
                if (bucket)
                {
                    bucket.OnValidate();
                }
            }
        }
    }
}
