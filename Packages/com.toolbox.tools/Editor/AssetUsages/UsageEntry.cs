#nullable enable
using System;
using SQLite4Unity3d;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>One "user file uses resource file" row in the reference database.</summary>
    public class UsageEntry
    {
        [PrimaryKey]
        public string ComboGuid { get; set; } = string.Empty;

        public Guid UserGuid { get; set; }

        public Guid ResourceGuid { get; set; }

        /// <summary>Needed by the database when it builds rows.</summary>
        public UsageEntry()
        {
        }

        public UsageEntry(Guid user, Guid resource)
        {
            ComboGuid = user.ToString() + resource;
            UserGuid = user;
            ResourceGuid = resource;
        }
    }
}
