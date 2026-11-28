#nullable enable
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>Project wide commands.</summary>
    public static class ProjectCommands
    {
        /// <summary>The folder that holds the Assets folder.</summary>
        public static string ProjectRoot()
        {
            return Path.GetDirectoryName(Application.dataPath) ?? Application.dataPath;
        }

        /// <summary>Saves modified assets (not open scenes) and logs the project folder.</summary>
        /// <returns>The project folder.</returns>
        public static string SaveProject()
        {
            AssetDatabase.SaveAssets();
            string root = ProjectRoot();
            Debug.Log($"{root}: Project saved.");
            return root;
        }
    }
}
