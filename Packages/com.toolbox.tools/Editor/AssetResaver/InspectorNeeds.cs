#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>
    /// Decides whether an asset only changes its saved form when it is shown in the Inspector (a custom editor or an
    /// OnValidate method can rewrite it). Such assets are selected for a frame before they are saved.
    /// </summary>
    public sealed class InspectorNeeds
    {
        private readonly ResaveOptions _options;
        private readonly Dictionary<Type, bool> _customInspectorCache = new Dictionary<Type, bool>();
        private readonly Dictionary<Type, bool> _onValidateCache = new Dictionary<Type, bool>();

        public InspectorNeeds(ResaveOptions options)
        {
            _options = options;
        }

        public bool NeedsInspector(Object asset)
        {
            if (asset is Material)
            {
                return true;
            }

            if (asset is GameObject gameObject)
            {
                foreach (Component component in gameObject.GetComponents(typeof(Component)))
                {
                    if (HasInspectorOrOnValidate(component))
                    {
                        return true;
                    }
                }

                return false;
            }

            return asset is ScriptableObject && HasInspectorOrOnValidate(asset);
        }

        private bool HasInspectorOrOnValidate(Object o)
        {
            return HasCustomInspector(o) || HasOnValidateMethod(o);
        }

        private bool HasCustomInspector(Object o)
        {
            if (o == null)
            {
                return false;
            }

            Type type = o.GetType();
            if (!_customInspectorCache.TryGetValue(type, out bool result))
            {
                result = !_options.IgnoredNamespaces.Contains(type.Namespace ?? "") && ActiveEditorTracker.HasCustomEditor(o);
                _customInspectorCache.Add(type, result);
            }

            return result;
        }

        private bool HasOnValidateMethod(Object o)
        {
            if (o == null)
            {
                return false;
            }

            Type type = o.GetType();
            if (!_onValidateCache.TryGetValue(type, out bool result))
            {
                result = type.GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null;
                _onValidateCache.Add(type, result);
            }

            return result;
        }
    }
}
