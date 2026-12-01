#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// The answer for one selection: which files use the selected assets and which files they use. The lists are read from
    /// the database the first time they are asked for. Derived from CoreUtils (MIT, see Third Party Notices.md).
    /// </summary>
    public sealed class UsageInfo
    {
        private List<FileEntry>? _using;
        private List<FileEntry>? _usedBy;

        public UsageInfo(Object[] targets)
        {
            Targets = targets;
            Guids = GetGuids(targets).ToArray();
        }

        public Object[] Targets { get; }

        public Guid[] Guids { get; }

        /// <summary>The files the selection uses.</summary>
        public List<FileEntry> Using => _using ??= GuidDataService.LoadUsing(Guids);

        /// <summary>The files that use the selection.</summary>
        public List<FileEntry> UsedBy => _usedBy ??= GuidDataService.LoadUsedBy(Guids);

        /// <summary>The GUIDs of the targets. A folder stands for every asset inside it.</summary>
        internal static IEnumerable<Guid> GetGuids(IEnumerable<Object> targets)
        {
            HashSet<Guid> guids = new HashSet<Guid>();

            foreach (Object target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                if (target is DefaultAsset folder)
                {
                    string folderPath = AssetDatabase.GetAssetPath(folder);
                    if (Directory.Exists(folderPath))
                    {
                        foreach (string found in AssetDatabase.FindAssets("t:object", new[] { folderPath }))
                        {
                            if (Guid.TryParse(found, out Guid inside))
                            {
                                guids.Add(inside);
                            }
                        }

                        continue;
                    }
                }

                if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(target, out string guid, out long _) && Guid.TryParse(guid, out Guid parsed))
                {
                    guids.Add(parsed);
                }
            }

            return guids;
        }
    }
}
