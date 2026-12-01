#nullable enable
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Core.Editor
{
    /// <summary>Inspector for <see cref="TriggerSound"/>: the default fields plus a Test button that plays the sound in Play mode. Rebuilt in UI Toolkit from CoreUtils TriggerSoundEditor.</summary>
    [CustomEditor(typeof(TriggerSound))]
    public class TriggerSoundEditor : UnityEditor.Editor
    {
        internal const string TestButtonName = "test-button";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            Button test = new Button(PlayTest) { name = TestButtonName, text = "Test" };
            test.style.display = Application.isPlaying ? DisplayStyle.Flex : DisplayStyle.None;
            root.Add(test);

            // The button only means something in Play mode, so follow mode changes while the inspector is open.
            void OnModeChanged(PlayModeStateChange _) => test.style.display = Application.isPlaying ? DisplayStyle.Flex : DisplayStyle.None;
            root.RegisterCallback<AttachToPanelEvent>(_ => EditorApplication.playModeStateChanged += OnModeChanged);
            root.RegisterCallback<DetachFromPanelEvent>(_ => EditorApplication.playModeStateChanged -= OnModeChanged);
            return root;
        }

        private void PlayTest()
        {
            foreach (Object t in targets)
            {
                if (t is TriggerSound sound)
                {
                    sound.PlaySound();
                }
            }
        }
    }
}
