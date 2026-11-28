#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    public enum Direction
    {
        Top,
        Up,
        Down,
        Bottom
    }

    /// <summary>Settings and rules for one Asset Dragnet job, plus the preview state the window shows.</summary>
    public abstract class BaseDragnetConfig : ScriptableObject
    {
        public string IncludePattern = "";
        public string ExcludePattern = "";
        public bool RealtimePreview = true;
        public bool ShowValidPaths;
        public List<DragnetRule> Rules = new List<DragnetRule>();
        public bool ShowChanges = true;

        private List<string> _assetPaths = new List<string>();
        private DragnetPlan _plan = DragnetPlan.Empty;
        private string? _error;
        private bool _scanned;

        public event Action<DragnetRule>? AddRuleEvent;
        public event Action<DragnetRule>? RemoveRuleEvent;
        public event Action<DragnetRule, Direction>? MoveRuleEvent;

        /// <summary>The folder every path is relative to.</summary>
        public abstract string RootPath { get; }

        /// <summary>The problem with the settings (bad root folder, bad include or exclude regex), or null.</summary>
        public string? Error
        {
            get
            {
                EnsureScanned();
                return _error;
            }
        }

        /// <summary>The paths left after the include and exclude patterns, sorted.</summary>
        public IReadOnlyList<string> AssetPaths
        {
            get
            {
                EnsureScanned();
                return _assetPaths;
            }
        }

        public DragnetPlan Plan
        {
            get
            {
                EnsureScanned();
                return _plan;
            }
        }

        /// <summary>The files under the root, relative to it and using '/'. Sets <paramref name="error"/> when the root cannot be read.</summary>
        protected abstract List<string> ReadPaths(out string? error);

        protected abstract IDragnetFileOps CreateFileOps();

        /// <summary>Runs after the move finished, so a subclass can refresh whatever it owns.</summary>
        protected virtual void PostMove()
        {
        }

        /// <summary>Re-reads the files from disk or the AssetDatabase, then re-runs the rules.</summary>
        public void RefreshAssetPaths()
        {
            _scanned = true;
            List<string> unfiltered = ReadPaths(out _error);
            List<string> filtered = DragnetEngine.FilterPaths(unfiltered, IncludePattern, ExcludePattern, out string? filterError);
            _error ??= filterError;
            _assetPaths = filtered;
            RefreshChanges();
        }

        /// <summary>Re-runs the rules over the paths already read.</summary>
        public void RefreshChanges()
        {
            if (!_scanned)
            {
                RefreshAssetPaths();
                return;
            }

            _plan = DragnetEngine.BuildPlan(RootPath, _assetPaths, Rules);
        }

        public DragnetMoveResult MoveAll(Func<float, string, bool>? progress = null)
        {
            DragnetMoveResult result = DragnetMover.Execute(Plan, CreateFileOps(), RootPath, progress);
            PostMove();
            RefreshAssetPaths();
            return result;
        }

        public DragnetRule AddRule()
        {
            return AddRuleAt(Rules.Count);
        }

        public DragnetRule AddRuleAt(int index)
        {
            Undo.RecordObject(this, "Insert Rule");
            DragnetRule rule = new DragnetRule();
            Rules.Insert(Mathf.Clamp(index, 0, Rules.Count), rule);
            EditorUtility.SetDirty(this);
            RefreshChanges();
            AddRuleEvent?.Invoke(rule);
            return rule;
        }

        public void RemoveRule(DragnetRule rule)
        {
            Undo.RecordObject(this, "Remove Rule");
            Rules.Remove(rule);
            EditorUtility.SetDirty(this);
            RefreshChanges();
            RemoveRuleEvent?.Invoke(rule);
        }

        public void MoveRule(DragnetRule rule, Direction direction)
        {
            Undo.RecordObject(this, "Move Rule");
            ReorderRule(Rules, rule, direction);
            EditorUtility.SetDirty(this);
            RefreshChanges();
            MoveRuleEvent?.Invoke(rule, direction);
        }

        /// <summary>Moves a rule within a list. Moving past either end clamps there.</summary>
        public static void ReorderRule(List<DragnetRule> rules, DragnetRule rule, Direction direction)
        {
            int index = rules.IndexOf(rule);
            if (index < 0)
            {
                return;
            }

            rules.RemoveAt(index);
            switch (direction)
            {
                case Direction.Top:
                    rules.Insert(0, rule);
                    break;
                case Direction.Up:
                    rules.Insert(Math.Max(index - 1, 0), rule);
                    break;
                case Direction.Down:
                    rules.Insert(Math.Min(index + 1, rules.Count), rule);
                    break;
                case Direction.Bottom:
                    rules.Add(rule);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }
        }

        private void EnsureScanned()
        {
            if (!_scanned)
            {
                RefreshAssetPaths();
            }
        }
    }
}
