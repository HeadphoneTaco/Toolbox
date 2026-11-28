#nullable enable
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>One component on a source object, the component it will be copied onto, and whether it takes part.</summary>
    public class TranscribeComponentEntry
    {
        public TranscribeComponentEntry(Component source, Component? target)
        {
            Source = source;
            Target = target;
        }

        public Component Source { get; }

        /// <summary>The matching component on the target object, or null when one will be added.</summary>
        public Component? Target { get; set; }

        /// <summary>When false the component is skipped by <see cref="TranscribePlan.TranscribeAll"/>.</summary>
        public bool Enabled { get; set; } = true;
    }

    /// <summary>One source object paired with the target object it will be copied onto (null when none matched).</summary>
    public class TranscribeNode
    {
        public TranscribeNode(GameObject source, GameObject? target, TranscribeNode? parent)
        {
            Source = source;
            Target = target;
            Parent = parent;
        }

        public GameObject Source { get; }

        public GameObject? Target { get; set; }

        public TranscribeNode? Parent { get; }

        public List<TranscribeComponentEntry> Components { get; } = new List<TranscribeComponentEntry>();

        public List<TranscribeNode> Children { get; } = new List<TranscribeNode>();

        /// <summary>True when this object, or one below it, has a component to copy. Other nodes are not shown or copied.</summary>
        public bool IsImportant
        {
            get
            {
                if (Components.Count > 0)
                {
                    return true;
                }

                foreach (TranscribeNode child in Children)
                {
                    if (child.IsImportant)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }

    /// <summary>What a transcribe run did. Warnings are returned, not logged, so the caller decides how to show them.</summary>
    public class TranscribeResult
    {
        public int ComponentsCopied { get; set; }

        public int ObjectsCreated { get; set; }

        public int ReferencesRewritten { get; set; }

        public List<string> Warnings { get; } = new List<string>();
    }

    /// <summary>
    /// Pairs the children of a source hierarchy with a target hierarchy (by name, then by sibling position), copies the
    /// components across and rewrites references into the source hierarchy so they point into the target hierarchy.
    /// Plain editor code, separate from the window.
    /// </summary>
    public class TranscribePlan
    {
        private static readonly Type[] ExcludedComponents =
        {
            typeof(Transform), typeof(SkinnedMeshRenderer), typeof(MeshRenderer), typeof(MeshFilter)
        };

        private TranscribePlan(TranscribeNode root)
        {
            Root = root;
        }

        public TranscribeNode Root { get; }

        /// <summary>Checks a source and target can be transcribed. Returns null when fine, otherwise the reason.</summary>
        public static string? Validate(GameObject? source, GameObject? target)
        {
            if (source == null || target == null)
            {
                return "Choose a source and a target.";
            }

            if (source == target)
            {
                return "The source and the target are the same object.";
            }

            if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(source)) || !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(target)))
            {
                return "Assets and prefab assets can't be used. Choose objects in a scene.";
            }

            if (target.transform.IsChildOf(source.transform) || source.transform.IsChildOf(target.transform))
            {
                return "The source and the target can't be inside one another.";
            }

            return null;
        }

        /// <summary>Builds the pairing for a source and target. Both must be valid, see <see cref="Validate"/>.</summary>
        public static TranscribePlan Build(GameObject source, GameObject target)
        {
            string? problem = Validate(source, target);
            if (problem != null)
            {
                throw new ArgumentException(problem);
            }

            TranscribeNode root = new TranscribeNode(source, target, null);
            Fill(root);
            return new TranscribePlan(root);
        }

        /// <summary>Pairs the child objects: first by name (ignoring case), then by sibling position.</summary>
        public static List<KeyValuePair<Transform, Transform?>> MatchChildren(Transform source, Transform? target)
        {
            int sourceCount = source.childCount;
            int targetCount = target != null ? target.childCount : 0;
            Transform?[] matches = new Transform?[sourceCount];
            bool[] used = new bool[targetCount];
            bool[] paired = new bool[sourceCount];

            for (int i = 0; i < sourceCount; i++)
            {
                Transform sourceChild = source.GetChild(i);
                for (int j = 0; j < targetCount; j++)
                {
                    if (!used[j] && string.Equals(target!.GetChild(j).name, sourceChild.name, StringComparison.OrdinalIgnoreCase))
                    {
                        matches[i] = target.GetChild(j);
                        used[j] = true;
                        paired[i] = true;
                        break;
                    }
                }
            }

            for (int i = 0; i < sourceCount; i++)
            {
                if (!paired[i] && i < targetCount && !used[i])
                {
                    matches[i] = target!.GetChild(i);
                    used[i] = true;
                }
            }

            List<KeyValuePair<Transform, Transform?>> result = new List<KeyValuePair<Transform, Transform?>>();
            for (int i = 0; i < sourceCount; i++)
            {
                result.Add(new KeyValuePair<Transform, Transform?>(source.GetChild(i), matches[i]));
            }

            return result;
        }

        /// <summary>Re-pairs the components and children of one node, for example after its target was created.</summary>
        public static void Fill(TranscribeNode node)
        {
            node.Components.Clear();
            node.Children.Clear();

            List<Component> targetComponents = new List<Component>();
            if (node.Target != null)
            {
                targetComponents.AddRange(node.Target.GetComponents<Component>());
            }

            foreach (Component sourceComponent in node.Source.GetComponents<Component>())
            {
                if (sourceComponent == null || IsExcluded(sourceComponent))
                {
                    continue;
                }

                Component? match = null;
                for (int i = 0; i < targetComponents.Count; i++)
                {
                    Component candidate = targetComponents[i];
                    if (candidate != null && candidate.GetType() == sourceComponent.GetType())
                    {
                        match = candidate;
                        targetComponents.RemoveAt(i);
                        break;
                    }
                }

                node.Components.Add(new TranscribeComponentEntry(sourceComponent, match));
            }

            foreach (KeyValuePair<Transform, Transform?> pair in MatchChildren(node.Source.transform, node.Target != null ? node.Target.transform : null))
            {
                TranscribeNode child = new TranscribeNode(pair.Key.gameObject, pair.Value != null ? pair.Value.gameObject : null, node);
                node.Children.Add(child);
                Fill(child);
            }
        }

        private static bool IsExcluded(Component component)
        {
            foreach (Type excluded in ExcludedComponents)
            {
                if (excluded.IsInstanceOfType(component))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Copies every enabled component, then rewrites references to objects inside the source hierarchy so they point at
        /// the matching target objects. One undo step.
        /// </summary>
        public TranscribeResult TranscribeAll(bool createMissingObjects)
        {
            TranscribeResult result = new TranscribeResult();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Transcribe Components");

            List<TranscribeComponentEntry> copied = new List<TranscribeComponentEntry>();
            CopyNode(Root, createMissingObjects, result, copied);
            RewriteReferences(copied, result);

            Undo.CollapseUndoOperations(group);
            return result;
        }

        /// <summary>Copies one component (creating the target object first when allowed), then rewrites its references.</summary>
        public TranscribeResult TranscribeComponent(TranscribeNode node, TranscribeComponentEntry entry, bool createMissingObjects)
        {
            TranscribeResult result = new TranscribeResult();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Transcribe Component");

            List<TranscribeComponentEntry> copied = new List<TranscribeComponentEntry>();
            if (node.Target == null && createMissingObjects)
            {
                CreateTarget(node, result);
            }

            if (node.Target == null)
            {
                result.Warnings.Add($"Can't copy {node.Source.name} components. No matching target found.");
            }
            else
            {
                CopyEntry(node, entry, result, copied);
                RewriteReferences(copied, result);
            }

            Undo.CollapseUndoOperations(group);
            return result;
        }

        /// <summary>Creates the missing target object for a node (and any missing parents), copying its name and local transform.</summary>
        public bool CreateTarget(TranscribeNode node, TranscribeResult result)
        {
            if (node.Target != null)
            {
                return true;
            }

            if (node.Parent == null || !CreateTarget(node.Parent, result) || node.Parent.Target == null)
            {
                result.Warnings.Add($"Couldn't create a target for {node.Source.name}.");
                return false;
            }

            GameObject created = new GameObject(node.Source.name);
            Undo.RegisterCreatedObjectUndo(created, "Create target object");
            Transform createdTransform = created.transform;
            Transform sourceTransform = node.Source.transform;
            createdTransform.SetParent(node.Parent.Target.transform, false);
            createdTransform.localPosition = sourceTransform.localPosition;
            createdTransform.localRotation = sourceTransform.localRotation;
            createdTransform.localScale = sourceTransform.localScale;
            created.layer = node.Source.layer;
            created.tag = node.Source.tag;
            created.SetActive(node.Source.activeSelf);
            node.Target = created;
            result.ObjectsCreated++;
            return true;
        }

        private void CopyNode(TranscribeNode node, bool createMissingObjects, TranscribeResult result, List<TranscribeComponentEntry> copied)
        {
            if (!node.IsImportant)
            {
                return;
            }

            if (node.Target == null && node.Components.Count > 0 && createMissingObjects)
            {
                CreateTarget(node, result);
            }

            if (node.Target == null && node.Components.Count > 0)
            {
                result.Warnings.Add($"Can't copy {node.Source.name} components. No matching target found.");
            }
            else
            {
                foreach (TranscribeComponentEntry entry in node.Components)
                {
                    if (entry.Enabled)
                    {
                        CopyEntry(node, entry, result, copied);
                    }
                }
            }

            foreach (TranscribeNode child in node.Children)
            {
                CopyNode(child, createMissingObjects, result, copied);
            }
        }

        private static void CopyEntry(TranscribeNode node, TranscribeComponentEntry entry, TranscribeResult result, List<TranscribeComponentEntry> copied)
        {
            if (entry.Source == null || node.Target == null)
            {
                return;
            }

            Type type = entry.Source.GetType();
            Component? target = entry.Target;

            if (target == null)
            {
                // Adding another component can add required ones as well, so look again before adding.
                // A component another entry already uses is not reused, so two of the same type stay two.
                foreach (Component candidate in node.Target.GetComponents(type))
                {
                    if (candidate.GetType() == type && !IsClaimed(node, candidate))
                    {
                        target = candidate;
                        break;
                    }
                }
            }

            if (target == null)
            {
                target = Undo.AddComponent(node.Target, type);
            }

            if (target == null)
            {
                result.Warnings.Add($"Couldn't add a {type.Name} to {node.Target.name}.");
                return;
            }

            entry.Target = target;
            Undo.RecordObject(target, "Copy component values");
            EditorUtility.CopySerialized(entry.Source, target);
            copied.Add(entry);
            result.ComponentsCopied++;
        }

        private static bool IsClaimed(TranscribeNode node, Component candidate)
        {
            foreach (TranscribeComponentEntry entry in node.Components)
            {
                if (entry.Target == candidate)
                {
                    return true;
                }
            }

            return false;
        }

        private void RewriteReferences(List<TranscribeComponentEntry> copied, TranscribeResult result)
        {
            Dictionary<GameObject, GameObject> objects = new Dictionary<GameObject, GameObject>();
            Dictionary<Component, Component> components = new Dictionary<Component, Component>();
            Collect(Root, objects, components);

            foreach (TranscribeComponentEntry entry in copied)
            {
                if (entry.Target == null)
                {
                    continue;
                }

                SerializedObject serialized = new SerializedObject(entry.Target);
                SerializedProperty property = serialized.GetIterator();
                bool changed = false;

                while (property.Next(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && RewriteReference(property, objects, components, entry.Target, result))
                    {
                        changed = true;
                    }
                }

                if (changed)
                {
                    serialized.ApplyModifiedProperties();
                }
            }
        }

        private static void Collect(TranscribeNode node, Dictionary<GameObject, GameObject> objects, Dictionary<Component, Component> components)
        {
            if (node.Target != null)
            {
                objects[node.Source] = node.Target;
            }

            foreach (TranscribeComponentEntry entry in node.Components)
            {
                if (entry.Target != null)
                {
                    components[entry.Source] = entry.Target;
                }
            }

            foreach (TranscribeNode child in node.Children)
            {
                Collect(child, objects, components);
            }
        }

        private bool RewriteReference(SerializedProperty property, Dictionary<GameObject, GameObject> objects, Dictionary<Component, Component> components, Component owner, TranscribeResult result)
        {
            Object reference = property.objectReferenceValue;
            if (reference == null || !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(reference)))
            {
                return false;
            }

            GameObject? referenceObject = reference as GameObject;
            Component? referenceComponent = reference as Component;
            if (referenceObject == null && referenceComponent != null)
            {
                referenceObject = referenceComponent.gameObject;
            }

            // Anything that is not inside the source hierarchy is left alone.
            if (referenceObject == null || !referenceObject.transform.IsChildOf(Root.Source.transform))
            {
                return false;
            }

            if (!objects.TryGetValue(referenceObject, out GameObject? targetObject))
            {
                result.Warnings.Add($"{owner.GetType().Name} on {owner.gameObject.name} refers to {referenceObject.name}, which has no matching object in the target. Left unchanged.");
                return false;
            }

            Object? replacement;
            if (referenceComponent == null)
            {
                replacement = targetObject;
            }
            else if (components.TryGetValue(referenceComponent, out Component? mapped))
            {
                replacement = mapped;
            }
            else
            {
                replacement = targetObject.GetComponent(referenceComponent.GetType());
            }

            if (replacement == null)
            {
                result.Warnings.Add($"{owner.GetType().Name} on {owner.gameObject.name} refers to a {reference.GetType().Name} that {targetObject.name} does not have. Left unchanged.");
                return false;
            }

            property.objectReferenceValue = replacement;
            result.ReferencesRewritten++;
            return true;
        }
    }
}
