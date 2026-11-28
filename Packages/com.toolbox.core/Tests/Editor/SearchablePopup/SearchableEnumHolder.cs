using System;
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public enum PlainTestEnum
    {
        Alpha,
        Beta,
        Gamma
    }

    [Flags]
    public enum FlagsTestEnum
    {
        None = 0,
        One = 1,
        Two = 2,
        Four = 4
    }

    [Serializable]
    public class SearchableEnumNested
    {
        public FlagsTestEnum Flags;
    }

    /// <summary>Test object holding enum fields in the shapes the detector must walk.</summary>
    public class SearchableEnumHolder : ScriptableObject
    {
        [SearchableEnum]
        public PlainTestEnum Plain;

        [SearchableEnum]
        public FlagsTestEnum Flags;

        public SearchableEnumNested Nested = new SearchableEnumNested();

        public List<FlagsTestEnum> FlagsList = new List<FlagsTestEnum> { FlagsTestEnum.One };

        public PlainTestEnum[] PlainArray = { PlainTestEnum.Beta };
    }
}
