#nullable enable
using System.Collections.Generic;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>The result of running the rules over a set of paths: the changes, the conflicts and the per-rule counts.</summary>
    public class DragnetPlan
    {
        public DragnetPlan(IReadOnlyList<DragnetChange> changes, IReadOnlyList<IReadOnlyList<DragnetChange>> changesByRule, IReadOnlyList<string?> ruleErrors)
        {
            Changes = changes;
            ChangesByRule = changesByRule;
            RuleErrors = ruleErrors;
        }

        public static DragnetPlan Empty { get; } = new DragnetPlan(new DragnetChange[0], new IReadOnlyList<DragnetChange>[0], new string?[0]);

        /// <summary>Every file that moves, in the order of the source paths given.</summary>
        public IReadOnlyList<DragnetChange> Changes { get; }

        /// <summary>For each rule (same order as the rule list), the changes the rule altered.</summary>
        public IReadOnlyList<IReadOnlyList<DragnetChange>> ChangesByRule { get; }

        /// <summary>For each rule, the reason it was ignored (invalid regex), or null.</summary>
        public IReadOnlyList<string?> RuleErrors { get; }

        public int ConflictCount
        {
            get
            {
                int count = 0;
                foreach (DragnetChange change in Changes)
                {
                    if (change.HasConflict)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
    }
}
