using NUnit.Framework;
using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

public class ZZScratchShortcuts
{
    [Test]
    public void Dump()
    {
        string[] wanted = { "Ctrl+G", "Ctrl+Shift+G", "Ctrl+Shift+Z", "Ctrl+Shift+A", "Ctrl+Alt+Shift+S" };
        foreach (string id in ShortcutManager.instance.GetAvailableShortcutIds())
        {
            foreach (ShortcutBinding b in ShortcutManager.instance.GetShortcutBinding(id).keyCombinationSequence is var s ? new[] { ShortcutManager.instance.GetShortcutBinding(id) } : new ShortcutBinding[0])
            {
                string text = b.ToString();
                foreach (string w in wanted)
                {
                    if (text.Replace("Ctrl", "Ctrl").Contains(w.Replace("Ctrl", "Ctrl")) || text == w) Debug.Log("CLASH-CANDIDATE " + w + " :: " + id + " :: " + text);
                }
            }
        }
        Debug.Log("SCRATCH-DONE " + new System.Collections.Generic.List<string>(ShortcutManager.instance.GetAvailableShortcutIds()).Count);
    }
}
