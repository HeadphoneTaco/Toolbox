#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>Asset search, list building and filtering for [AutoFillAsset].</summary>
    internal static class AutoFillAssetFinder
    {
        internal const string NoneName = "None";

        /// <summary>
        /// Optional fast search a package can set (the Tools package sets it to its reference database). Given a component
        /// type it returns the GUIDs of the prefabs that may hold it, or null for "no answer, search normally". Only used when
        /// the field has no custom filter and no search folder.
        /// </summary>
        internal static Func<Type, IReadOnlyList<string>?>? ComponentPrefabSearch;

        private static string[]? AskComponentPrefabSearch(Type componentType)
        {
            Func<Type, IReadOnlyList<string>?>? search = ComponentPrefabSearch;
            if (search == null)
            {
                return null;
            }

            try
            {
                IReadOnlyList<string>? answer = search(componentType);
                if (answer == null)
                {
                    return null;
                }

                string[] guids = new string[answer.Count];
                for (int i = 0; i < guids.Length; i++)
                {
                    guids[i] = answer[i];
                }

                return guids;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Auto Fill: the fast prefab search failed, searching normally instead. {exception.Message}");
                return null;
            }
        }

        /// <summary>Builds the AssetDatabase filter. The type is auto-added unless the custom filter has its own 't:'.</summary>
        internal static string BuildFilter(Type assetType, string? customFilter)
        {
            if (!string.IsNullOrEmpty(customFilter) && customFilter!.Contains("t:"))
            {
                return customFilter;
            }

            string typeFilter = "t:" + (IsComponent(assetType) ? "GameObject" : assetType.Name);
            return string.IsNullOrEmpty(customFilter) ? typeFilter : typeFilter + " " + customFilter;
        }

        internal static bool IsComponent(Type assetType)
        {
            return assetType == typeof(Component) || assetType.IsSubclassOf(typeof(Component));
        }

        /// <summary>Finds the GUIDs of assets matching the type, filter and folder. Components are found on prefab roots.</summary>
        internal static List<string> FindGuids(Type assetType, string? customFilter, string? searchFolder)
        {
            string filter = BuildFilter(assetType, customFilter);
            string[] folders = string.IsNullOrEmpty(searchFolder) ? Array.Empty<string>() : new[] { searchFolder! };
            bool isComponent = IsComponent(assetType);
            string[]? guids = null;
            if (isComponent && string.IsNullOrEmpty(customFilter) && string.IsNullOrEmpty(searchFolder))
            {
                guids = AskComponentPrefabSearch(assetType);
            }

            guids ??= AssetDatabase.FindAssets(filter, folders);
            List<string> result = new List<string>(guids.Length);
            foreach (string guid in guids)
            {
                if (!isComponent || LoadAsset(guid, assetType) != null)
                {
                    result.Add(guid);
                }
            }

            return result;
        }

        /// <summary>Loads the asset for a GUID as the given type. For components, takes it from the prefab root.</summary>
        internal static Object? LoadAsset(string guid, Type assetType)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            if (IsComponent(assetType))
            {
                GameObject? prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                return prefab != null ? prefab.GetComponent(assetType) : null;
            }

            return AssetDatabase.LoadAssetAtPath(path, assetType);
        }

        internal static AssetDropdownItem ItemFromGuid(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            return new AssetDropdownItem(guid, Path.GetFileNameWithoutExtension(path), path);
        }

        /// <summary>Sorts by name (case-insensitive) and optionally puts a "None" entry first.</summary>
        internal static List<AssetDropdownItem> BuildItems(IEnumerable<AssetDropdownItem> found, bool canBeNull)
        {
            List<AssetDropdownItem> items = new List<AssetDropdownItem>(found);
            items.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            if (canBeNull)
            {
                items.Insert(0, new AssetDropdownItem(string.Empty, NoneName, string.Empty));
            }

            return items;
        }

        /// <summary>Case-insensitive name match. An empty search returns everything.</summary>
        internal static List<AssetDropdownItem> Filter(IEnumerable<AssetDropdownItem> items, string? search)
        {
            List<AssetDropdownItem> result = new List<AssetDropdownItem>();
            foreach (AssetDropdownItem item in items)
            {
                if (string.IsNullOrEmpty(search) || item.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        /// <summary>
        /// Picks the item to assign to an empty field: the one named defaultName if found, otherwise the first real asset.
        /// Returns null when nothing may or can be assigned.
        /// </summary>
        internal static AssetDropdownItem? ChooseDefault(IReadOnlyList<AssetDropdownItem> items, bool canBeNull, string? defaultName)
        {
            if (canBeNull)
            {
                return null;
            }

            AssetDropdownItem? first = null;
            foreach (AssetDropdownItem item in items)
            {
                if (item.IsNone)
                {
                    continue;
                }

                first ??= item;
                if (!string.IsNullOrEmpty(defaultName) && string.Equals(item.Name, defaultName, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return first;
        }
    }
}
