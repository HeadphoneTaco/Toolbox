#nullable enable
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    public static class DeleteEmptyFoldersMenu
    {
        private const string Title = "Deleting Empty Folders";

        [MenuItem("Tools/Toolbox/Delete Empty Folders")]
        public static void Go()
        {
            try
            {
                EmptyFolderResult result = EmptyFolderScanner.DeleteEmptyFolders("Assets", Delete, Progress);
                foreach (string failed in result.Failed)
                {
                    Debug.LogWarning($"Delete Empty Folders: could not delete {failed}");
                }

                string cancelled = result.Cancelled ? " (cancelled)" : string.Empty;
                Debug.Log($"Delete Empty Folders: deleted {result.Deleted.Count}, failed {result.Failed.Count}{cancelled}");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static bool Delete(string folder)
        {
            Debug.Log($"Deleting {folder}");
            return AssetDatabase.DeleteAsset(folder);
        }

        private static bool Progress(int index, int count, string folder)
        {
            return EditorUtility.DisplayCancelableProgressBar(Title, $"Checking {folder}", index / (float)count);
        }
    }
}
