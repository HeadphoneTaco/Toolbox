#nullable enable
namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Every menu path and shortcut of the scene editing commands, in one place. Moving the commands is a
    /// one line change of <see cref="Root"/>.
    /// </summary>
    internal static class ToolsMenuPaths
    {
        /// <summary>Folder all the commands live in. CoreUtils used Tools/CoreUtils.</summary>
        public const string Root = "Tools/Toolbox";

        /// <summary>Menu priority of the scene commands. Equal priorities keep them in one block.</summary>
        public const int Priority = 100;

        // Shortcut characters: % is Ctrl, # is Shift, & is Alt.
        // Group and Ungroup moved off CoreUtils' Ctrl+G and Ctrl+Shift+G, which clash with Unity's Create Empty
        // Parent, Shader Graph and the AI Assistant's Generate (owner's decision, 2026-11-28).
        public const string Group = Root + "/Group Selected Objects %#&g";
        public const string Ungroup = Root + "/Ungroup Selected Objects #&g";
        public const string Zero = Root + "/Reset Transform, Keep Children In Place %#z";
        public const string ZeroToCenter = Root + "/Move Pivot To Children Center, Keep Children In Place";
        public const string SortSiblings = Root + "/Sort Siblings";
        public const string Apply = Root + "/Apply Selected Overrides %#a";
        public const string Revert = Root + "/Revert Selected Overrides";
        public const string ResetChildTransformOverrides = Root + "/Reset Child Transform Overrides";
    }
}
