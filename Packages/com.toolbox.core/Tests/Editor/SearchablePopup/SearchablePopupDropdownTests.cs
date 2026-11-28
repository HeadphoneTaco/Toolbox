#nullable enable
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    public class SearchablePopupDropdownTests
    {
        private const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly GUIContent[] Labels =
        {
            new GUIContent("Weapons/Sword"),
            new GUIContent("Weapons/Bow"),
            new GUIContent("Shield"),
        };

        private static AdvancedDropdownItem BuildRoot(SearchablePopupDropdown dropdown)
        {
            return (AdvancedDropdownItem)typeof(SearchablePopupDropdown).GetMethod("BuildRoot", AnyInstance)!.Invoke(dropdown, null);
        }

        private static void Select(SearchablePopupDropdown dropdown, AdvancedDropdownItem item)
        {
            typeof(SearchablePopupDropdown).GetMethod("ItemSelected", AnyInstance)!.Invoke(dropdown, new object[] { item });
        }

        [Test]
        public void Root_HoldsGroupsAndLeavesInOrder()
        {
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, _ => { }, null, 0f);

            AdvancedDropdownItem root = BuildRoot(dropdown);

            Assert.That(root.children.Select(c => c.name), Is.EqualTo(new[] { "Weapons", "Shield" }));
            Assert.That(root.children.First().children.Select(c => c.name), Is.EqualTo(new[] { "Sword", "Bow" }));
        }

        [Test]
        public void PickingANestedLeaf_ReportsItsLabelIndexEvenWhenUnityChangesTheId()
        {
            int picked = -1;
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, i => picked = i, null, 0f);
            AdvancedDropdownItem bow = BuildRoot(dropdown).children.First().children.ElementAt(1);
            bow.id = -123456;

            Select(dropdown, bow);

            Assert.That(picked, Is.EqualTo(1));
        }

        [Test]
        public void PickingAGroup_ReportsNothing()
        {
            int picked = -1;
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, i => picked = i, null, 0f);

            Select(dropdown, BuildRoot(dropdown).children.First());

            Assert.That(picked, Is.EqualTo(-1));
        }

        [Test]
        public void WithoutACreateCallback_NoCreateEntryIsShown()
        {
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, _ => { }, null, 0f);

            Assert.That(BuildRoot(dropdown).children.Any(c => c.name == SearchablePopupDropdown.CreateEntryName), Is.False);
        }

        [Test]
        public void WithACreateCallback_TheCreateEntryIsFirstAndRunsTheCallbackNotASelection()
        {
            int picked = -1;
            int created = 0;
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, i => picked = i, () => created++, 0f);

            AdvancedDropdownItem first = BuildRoot(dropdown).children.First();
            Select(dropdown, first);

            Assert.That(first.name, Is.EqualTo(SearchablePopupDropdown.CreateEntryName));
            Assert.That(created, Is.EqualTo(1));
            Assert.That(picked, Is.EqualTo(-1));
        }

        [Test]
        public void ExistingPaths_ListEveryLeafForTheDuplicateCheck()
        {
            SearchablePopupDropdown dropdown = new SearchablePopupDropdown(Labels, _ => { }, null, 0f);

            Assert.That(dropdown.ExistingPaths, Is.EqualTo(new[] { "Weapons/Sword", "Weapons/Bow", "Shield" }));
        }
    }
}
