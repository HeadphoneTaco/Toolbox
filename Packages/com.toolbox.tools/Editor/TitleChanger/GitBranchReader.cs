#nullable enable
using System;
using System.IO;

namespace Toolbox.Tools.Editor.TitleChanger
{
    /// <summary>Reads the current git branch from the .git/HEAD file. No git process is started.</summary>
    internal static class GitBranchReader
    {
        private const string RefPrefix = "ref:";
        private const string HeadsPrefix = "refs/heads/";
        private const string GitDirPrefix = "gitdir:";
        private const int ShortIdLength = 7;

        /// <summary>The branch name, the short commit id for a detached HEAD, or null when the folder holds no readable repository.</summary>
        public static string? Read(string projectRoot)
        {
            try
            {
                string? gitDir = FindGitDir(projectRoot);
                if (gitDir == null)
                {
                    return null;
                }

                string headPath = Path.Combine(gitDir, "HEAD");
                return File.Exists(headPath) ? ParseHead(File.ReadAllText(headPath)) : null;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                UnityEngine.Debug.LogWarning($"Title changer could not read the git HEAD file: {e.Message}");
                return null;
            }
        }

        /// <summary>The git directory: ".git" itself, or the target of a worktree's ".git" file.</summary>
        public static string? FindGitDir(string projectRoot)
        {
            string dotGit = Path.Combine(projectRoot, ".git");
            if (Directory.Exists(dotGit))
            {
                return dotGit;
            }

            if (!File.Exists(dotGit))
            {
                return null;
            }

            string content = File.ReadAllText(dotGit).Trim();
            if (!content.StartsWith(GitDirPrefix, StringComparison.Ordinal))
            {
                return null;
            }

            string target = content.Substring(GitDirPrefix.Length).Trim();
            string full = Path.GetFullPath(Path.IsPathRooted(target) ? target : Path.Combine(projectRoot, target));
            return Directory.Exists(full) ? full : null;
        }

        public static string? ParseHead(string headText)
        {
            string head = headText.Trim();
            if (head.Length == 0)
            {
                return null;
            }

            if (head.StartsWith(RefPrefix, StringComparison.Ordinal))
            {
                string reference = head.Substring(RefPrefix.Length).Trim();
                return reference.StartsWith(HeadsPrefix, StringComparison.Ordinal) ? reference.Substring(HeadsPrefix.Length) : reference;
            }

            return head.Length > ShortIdLength ? head.Substring(0, ShortIdLength) : head;
        }
    }
}
