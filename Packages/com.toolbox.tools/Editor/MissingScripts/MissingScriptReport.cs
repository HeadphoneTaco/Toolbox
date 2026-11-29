#nullable enable
using System.Collections.Generic;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>The result of a search: roots that have missing scripts, and the totals.</summary>
    public sealed class MissingScriptReport
    {
        /// <summary>Only roots with at least one missing script.</summary>
        public List<MissingScriptRoot> Roots { get; } = new List<MissingScriptRoot>();

        /// <summary>GameObjects searched, roots and all their descendants.</summary>
        public int SearchTotal { get; set; }

        public int MissingTotal { get; set; }

        /// <summary>True when the progress callback asked to stop; the totals then cover only what was searched.</summary>
        public bool Cancelled { get; set; }
    }
}
