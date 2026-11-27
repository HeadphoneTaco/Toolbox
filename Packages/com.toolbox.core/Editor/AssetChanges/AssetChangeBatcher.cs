#nullable enable
using System;
using System.Collections.Generic;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Merges asset change notices and sends them as one batch. Holds no Unity state so it can be unit tested.
    /// Derived from CoreUtils (MIT, see Third Party Notices.md).
    /// </summary>
    internal sealed class AssetChangeBatcher
    {
        private readonly Action<AssetChanges> _send;
        private readonly Action _scheduleFlush;
        private readonly List<string> _imported = new List<string>();
        private readonly List<string> _deleted = new List<string>();
        private readonly List<string> _movedFrom = new List<string>();
        private readonly List<string> _movedTo = new List<string>();
        private bool _hasScript;
        private bool _hasContent;

        /// <param name="send">Called once per batch.</param>
        /// <param name="scheduleFlush">Called when a batch starts and should be flushed later. Optional.</param>
        public AssetChangeBatcher(Action<AssetChanges> send, Action? scheduleFlush = null)
        {
            _send = send;
            _scheduleFlush = scheduleFlush ?? (() => { });
        }

        /// <summary>Adds one postprocess call to the pending batch. A .cs path flushes at once.</summary>
        public void Add(string[]? imported, string[]? deleted, string[]? movedFrom, string[]? movedTo)
        {
            bool wasEmpty = !_hasContent;
            Merge(_imported, imported);
            Merge(_deleted, deleted);
            Merge(_movedFrom, movedFrom);
            Merge(_movedTo, movedTo);

            if (!_hasContent)
            {
                return;
            }

            if (_hasScript)
            {
                Flush();
            }
            else if (wasEmpty)
            {
                _scheduleFlush();
            }
        }

        /// <summary>Sends the pending batch, if any, and clears it.</summary>
        public void Flush()
        {
            if (!_hasContent)
            {
                return;
            }

            AssetChanges changes = new AssetChanges(_imported.ToArray(), _deleted.ToArray(), _movedFrom.ToArray(), _movedTo.ToArray());
            _imported.Clear();
            _deleted.Clear();
            _movedFrom.Clear();
            _movedTo.Clear();
            _hasScript = false;
            _hasContent = false;
            _send(changes);
        }

        private void Merge(List<string> target, string[]? source)
        {
            if (source == null)
            {
                return;
            }

            foreach (string path in source)
            {
                _hasContent = true;
                if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    _hasScript = true;
                }

                if (!target.Contains(path))
                {
                    target.Add(path);
                }
            }
        }
    }
}
