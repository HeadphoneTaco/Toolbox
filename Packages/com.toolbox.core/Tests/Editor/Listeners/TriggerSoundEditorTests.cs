#nullable enable
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class TriggerSoundEditorTests
    {
        [Test]
        public void Inspector_HasATestButton_HiddenOutsidePlayMode()
        {
            GameObject go = new GameObject("triggerSound");
            go.AddComponent<AudioSource>();
            UnityEditor.Editor? editor = null;
            try
            {
                TriggerSound sound = go.AddComponent<TriggerSound>();
                editor = UnityEditor.Editor.CreateEditor(sound);
                Assert.IsInstanceOf<TriggerSoundEditor>(editor);

                VisualElement root = editor.CreateInspectorGUI();
                Button? button = root.Q<Button>(TriggerSoundEditor.TestButtonName);
                Assert.NotNull(button);
                Assert.AreEqual("Test", button!.text);
                Assert.AreEqual(DisplayStyle.None, button.style.display.value, "edit mode: nothing to test yet");
            }
            finally
            {
                if (editor != null)
                {
                    Object.DestroyImmediate(editor);
                }

                Object.DestroyImmediate(go);
            }
        }
    }
}
