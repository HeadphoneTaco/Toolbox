#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>What a move run did.</summary>
    public class DragnetMoveResult
    {
        public int Moved { get; internal set; }
        public int Skipped { get; internal set; }
        public int Failed { get; internal set; }
        public bool Cancelled { get; internal set; }
        public List<string> Warnings { get; } = new List<string>();
        public List<string> Errors { get; } = new List<string>();
        public List<string> DeletedFolders { get; } = new List<string>();
    }

    /// <summary>Carries out a plan: creates folders, moves files, removes folders that were left empty.</summary>
    public static class DragnetMover
    {
        /// <param name="plan">The plan to apply. Changes with a conflict are skipped.</param>
        /// <param name="ops">How files are created, moved and deleted.</param>
        /// <param name="rootPath">Folders at or above this path are never deleted.</param>
        /// <param name="progress">Called with a 0..1 fraction and a message; return true to cancel.</param>
        public static DragnetMoveResult Execute(DragnetPlan plan, IDragnetFileOps ops, string rootPath, Func<float, string, bool>? progress = null)
        {
            DragnetMoveResult result = new DragnetMoveResult();
            List<DragnetChange> movable = new List<DragnetChange>();
            foreach (DragnetChange change in plan.Changes)
            {
                if (change.HasConflict)
                {
                    result.Skipped++;
                    result.Warnings.Add("Cannot move " + change.SourcePath + ": " + change.ConflictReason);
                }
                else
                {
                    movable.Add(change);
                }
            }

            for (int i = 0; i < movable.Count; i++)
            {
                DragnetChange change = movable[i];
                if (progress != null && progress(i * 1f / Math.Max(1, movable.Count), "Moving " + Path.GetFileName(change.DestinationPath)))
                {
                    result.Cancelled = true;
                    result.Warnings.Add("Move cancelled. Only " + result.Moved + "/" + movable.Count + " files were moved.");
                    break;
                }

                MoveOne(change, ops, result);
            }

            RemoveEmptyFolders(movable, ops, rootPath, result);
            return result;
        }

        private static void MoveOne(DragnetChange change, IDragnetFileOps ops, DragnetMoveResult result)
        {
            if (ops.FileExists(change.FullDestinationPath))
            {
                result.Skipped++;
                result.Warnings.Add("Cannot move " + change.SourcePath + " since " + change.DestinationPath + " already exists.");
                return;
            }

            if (!ops.FileExists(change.FullSourcePath))
            {
                result.Skipped++;
                result.Warnings.Add("Cannot move " + change.SourcePath + " since it no longer exists.");
                return;
            }

            string? folder = Path.GetDirectoryName(change.FullDestinationPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(folder) && !ops.FolderExists(folder))
            {
                string? folderError = ops.CreateFolder(folder);
                if (folderError != null)
                {
                    result.Failed++;
                    result.Errors.Add("Cannot create the folder for " + change.DestinationPath + ": " + folderError);
                    return;
                }
            }

            string? error = ops.Move(change.FullSourcePath, change.FullDestinationPath);
            if (error != null)
            {
                result.Failed++;
                result.Errors.Add("Cannot move " + change.SourcePath + ": " + error);
                return;
            }

            result.Moved++;
        }

        // Removes the source folders (and any parents that become empty), deepest first, never the root itself.
        private static void RemoveEmptyFolders(List<DragnetChange> moved, IDragnetFileOps ops, string rootPath, DragnetMoveResult result)
        {
            string root = DragnetEngine.NormalizeRoot(rootPath);
            HashSet<string> candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DragnetChange change in moved)
            {
                string? folder = Path.GetDirectoryName(change.FullSourcePath)?.Replace('\\', '/');
                while (!string.IsNullOrEmpty(folder) && folder.Length > root.Length && folder.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase))
                {
                    candidates.Add(folder);
                    folder = Path.GetDirectoryName(folder)?.Replace('\\', '/');
                }
            }

            foreach (string folder in candidates.OrderByDescending(f => f.Length))
            {
                if (ops.FolderIsEmpty(folder) && ops.DeleteFolder(folder))
                {
                    result.DeletedFolders.Add(folder);
                }
            }
        }
    }
}
