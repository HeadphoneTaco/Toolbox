#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>
    /// Regression tests for picking an entry in <see cref="AssetDropdown"/>. Unity replaces
    /// AdvancedDropdownItem.id once the window opens, which once made every pick do nothing.
    /// </summary>
    public class AssetDropdownSelectionTests
    {
        private const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static List<AssetDropdownItem> MakeItems()
        {
            List<AssetDropdownItem> items = new List<AssetDropdownItem>();
            for (int i = 0; i < 5; i++)
            {
                items.Add(new AssetDropdownItem("guid" + i, "Item" + i, "path" + i));
            }

            return items;
        }

        [Test]
        public void PickingAnEntryReportsThatEntryEvenWhenUnityChangesItsId()
        {
            List<AssetDropdownItem> items = MakeItems();
            AssetDropdownItem? picked = null;
            AssetDropdown dropdown = new AssetDropdown(items, item => picked = item);

            AdvancedDropdownItem root = InvokeBuildRoot(dropdown);
            AdvancedDropdownItem row = root.children.ElementAt(3);
            row.id = -244717749;
            InvokeItemSelected(dropdown, row);

            Assert.That(picked, Is.SameAs(items[3]), "The pick should report Item3 regardless of the row's id.");
        }

        [Test]
        public void PickingThroughTheRealDropdownWindowReportsThatEntry()
        {
            List<AssetDropdownItem> items = MakeItems();
            AssetDropdownItem? picked = null;
            AssetDropdown dropdown = new AssetDropdown(items, item => picked = item);

            try
            {
                dropdown.Show(new Rect(200f, 200f, 100f, 20f));
            }
            catch (System.Exception exception)
            {
                Assert.Ignore("The dropdown window cannot open here (" + exception.GetType().Name + "); the other test covers the selection logic.");
            }

            object? window = typeof(AdvancedDropdown).GetField("m_WindowInstance", AnyInstance)?.GetValue(dropdown);
            if (window == null)
            {
                Assert.Ignore("The dropdown window did not open here; the other test covers the selection logic.");
            }

            System.Type windowType = window!.GetType();
            object dataSource = windowType.GetProperty("dataSource", AnyInstance)!.GetValue(window);
            AdvancedDropdownItem root = (AdvancedDropdownItem)dataSource.GetType().GetProperty("mainTree", AnyInstance)!.GetValue(dataSource);
            object state = windowType.GetProperty("state", AnyInstance)!.GetValue(window);
            state.GetType().GetMethod("SetSelectionOnItem", AnyInstance)!.Invoke(state, new object[] { root, 3 });
            windowType.GetMethod("CloseWindow", AnyInstance)!.Invoke(window, null);

            Assert.That(picked, Is.SameAs(items[3]), "Closing the window on Item3 should report Item3.");
        }

        private static AdvancedDropdownItem InvokeBuildRoot(AssetDropdown dropdown)
        {
            MethodInfo method = typeof(AssetDropdown).GetMethod("BuildRoot", AnyInstance)!;
            return (AdvancedDropdownItem)method.Invoke(dropdown, null);
        }

        private static void InvokeItemSelected(AssetDropdown dropdown, AdvancedDropdownItem item)
        {
            MethodInfo method = typeof(AssetDropdown).GetMethod("ItemSelected", AnyInstance)!;
            method.Invoke(dropdown, new object[] { item });
        }
    }
}
