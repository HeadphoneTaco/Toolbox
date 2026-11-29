#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>Adds the Asset Resaver values to the Project Settings "Toolbox" page.</summary>
    internal static class ResaveSettingsSection
    {
        [InitializeOnLoadMethod]
        private static void Register()
        {
            ToolboxSettingsProvider.RegisterSharedSection(Build);
        }

        private static void Build(VisualElement parent)
        {
            ResaveSettings settings = ResaveSettings.instance;
            parent.Add(new Label("Asset Resaver") { style = { unityFontStyleAndWeight = UnityEngine.FontStyle.Bold } });

            TextField extensions = new TextField("Skipped extensions") { value = string.Join(", ", settings.SkippedExtensions) };
            extensions.tooltip = "File extensions the resaver leaves alone, separated by commas.";
            extensions.RegisterValueChangedCallback(evt => Edit(settings, () => Replace(settings.SkippedExtensions, evt.newValue)));
            parent.Add(extensions);

            TextField namespaces = new TextField("Ignored namespaces") { value = string.Join(", ", settings.IgnoredNamespaces) };
            namespaces.tooltip = "Types in these namespaces are not shown in the Inspector before saving.";
            namespaces.RegisterValueChangedCallback(evt => Edit(settings, () => Replace(settings.IgnoredNamespaces, evt.newValue)));
            parent.Add(namespaces);

            IntegerField group = new IntegerField("Assets per save") { value = settings.GroupSize };
            group.tooltip = "How many files are resaved before an intermediate save and memory clean-up.";
            group.RegisterValueChangedCallback(evt => Edit(settings, () => settings.GroupSize = evt.newValue));
            parent.Add(group);
        }

        private static void Edit(ResaveSettings settings, Action change)
        {
            change();
            settings.SaveSettings();
        }

        private static void Replace(List<string> target, string commaSeparated)
        {
            target.Clear();
            target.AddRange(commaSeparated.Split(',').Select(part => part.Trim()).Where(part => part.Length > 0));
        }
    }
}
