#nullable enable
using System;
using System.Collections.Generic;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>Builds the editor title text. Pure functions so tests need no window.</summary>
    internal static class TitleText
    {
        public const string NoVersionControl = "[no version control]";

        /// <summary>
        /// The wanted parts in Unity's own order, joined with " - ": project folder, scene name, build target,
        /// "Unity version", then version control info. A part that is switched off or empty adds nothing, so
        /// there is never a doubled " - ". Returns an empty string when every part is off or empty, which
        /// gives a blank title bar.
        /// </summary>
        public static string Build(
            string projectFolderName,
            string unityVersion,
            bool includeVersionControl,
            string versionControlInfo,
            bool includeSceneName = false,
            string sceneName = "",
            bool includeBuildTarget = false,
            string targetName = "",
            bool includeProjectName = true,
            bool includeUnityVersion = true)
        {
            var parts = new List<string>();
            AddIfWanted(parts, includeProjectName, projectFolderName);
            AddIfWanted(parts, includeSceneName, sceneName);
            AddIfWanted(parts, includeBuildTarget, targetName);
            AddIfWanted(parts, includeUnityVersion && !string.IsNullOrEmpty(unityVersion), $"Unity {unityVersion}");
            AddIfWanted(parts, includeVersionControl, versionControlInfo);
            return string.Join(" - ", parts);
        }

        private static void AddIfWanted(List<string> parts, bool isWanted, string text)
        {
            if (isWanted && !string.IsNullOrEmpty(text))
            {
                parts.Add(text);
            }
        }

        /// <summary>
        /// The project folder name from the project root path. A folder whose name contains "client" (a Perforce
        /// workspace layout) is kept together with the folder above it: "MyProject/client".
        /// </summary>
        public static string ProjectFolderName(string projectRoot)
        {
            string[] pieces = projectRoot.Replace('\\', '/').TrimEnd('/').Split('/');
            int lastNonClient = -1;
            for (int i = pieces.Length - 1; i >= 0; i--)
            {
                if (pieces[i].IndexOf("client", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    lastNonClient = i;
                    break;
                }
            }

            // CoreUtils used IndexOf here, which finds the FIRST piece with that name, so /proj/proj gave "proj/proj".
            return lastNonClient >= 0 ? string.Join("/", pieces, lastNonClient, pieces.Length - lastNonClient) : string.Join("/", pieces);
        }

        /// <summary>The project root from Application.dataPath (the folder that holds Assets).</summary>
        public static string ProjectRootFromDataPath(string dataPath)
        {
            string path = dataPath.Replace('\\', '/').TrimEnd('/');
            int slash = path.LastIndexOf('/');
            // CoreUtils removed the first "/Assets" anywhere in the path; only the last piece is the Assets folder.
            return slash >= 0 && path.Substring(slash + 1) == "Assets" ? path.Substring(0, slash) : path;
        }
    }
}
