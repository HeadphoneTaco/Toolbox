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

        /// <summary>Menu priority of the project wide command, far enough away to get its own separator.</summary>
        public const int CommandPriority = 200;

        // Shortcut characters: % is Ctrl, # is Shift, & is Alt.
        // Group and Ungroup moved off CoreUtils' Ctrl+G and Ctrl+Shift+G, which clash with Unity's Create Empty
        // Parent, Shader Graph and the AI Assistant's Generate (owner's decision, 2026-11-28).
        public const string Group = Root + "/Group Selected %#&g";
        public const string Ungroup = Root + "/Ungroup Selected #&g";
        public const string Zero = Root + "/Zero Selected %#z";
        public const string ZeroToCenter = Root + "/Zero Selected To Children Center";
        public const string SortSiblings = Root + "/Sort Siblings";
        public const string Apply = Root + "/Apply Selected %#a";
        public const string Revert = Root + "/Revert Selected";
        public const string BreakPrefab = Root + "/Really Break Prefab Instance";
        public const string SelectSourcePrefab = Root + "/Select Source Prefab";
        public const string ResetChildTransformOverrides = Root + "/Reset Child Transform Overrides";
        public const string SaveProject = Root + "/Save Project Shortcut %&#s";
    }
}
