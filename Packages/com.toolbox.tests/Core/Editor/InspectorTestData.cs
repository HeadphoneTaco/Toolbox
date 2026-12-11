#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>ScriptableObject with the attribute fields and nested data the inspector tests read.</summary>
    public class InspectorTestData : InspectorTestBase
    {
        [Serializable]
        public class Item
        {
            public string Label = "";
            public int Count;
            public void Ping()
            {
                Count++;
            }
        }

        [ReadOnly] public int ReadOnlyValue = 3;
        [ToggleButton] public bool Toggled;
        [ToggleButton] public int NotABool;
        public Item Single = new Item { Label = "single" };
        public List<Item> Items = new List<Item> { new Item { Label = "a" }, new Item { Label = "b" } };
        public int[] Numbers = { 10, 20, 30 };
    }
}
