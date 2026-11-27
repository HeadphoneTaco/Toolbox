#nullable enable
using System;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>
    /// Extension method for UnityEngine.Object that gives a more descriptive name, path and type for debug logging.
    /// </summary>
    public static class FullNameExtensions
    {
        /// <summary>Builds a descriptive name for the object from the requested <paramref name="parts"/>.</summary>
        /// <param name="o">The object to describe.</param>
        /// <param name="parts">Which parts of the name to include.</param>
        /// <param name="maxLength">When above zero, longer names are shortened to this length with "..." in the middle.</param>
        public static string FullName(this Object? o, Toolbox.Core.FullName.Parts parts = Toolbox.Core.FullName.Parts.Default, int maxLength = 0)
        {
            if (o == null)
            {
                return "null";
            }

            bool contentBeforeType = false;
            bool contentBeforeName = false;

            StringBuilder builder = new StringBuilder();

#if UNITY_EDITOR
            // AssetDatabase only exists in the editor, so the asset path part is editor-only (as in CoreUtils).
            if (FlagSet(parts, Toolbox.Core.FullName.Parts.AssetPath))
            {
                string assetPath = AssetDatabase.GetAssetPath(o);
                if (!string.IsNullOrEmpty(assetPath))
                {
                    builder.Append(assetPath);
                }
                else
                {
                    builder.Append(SceneManager.GetActiveScene().name);
                }

                contentBeforeType = true;
                contentBeforeName = true;
            }
#endif

            Transform? t = GetTransform(o);

            if (FlagSet(parts, Toolbox.Core.FullName.Parts.Name))
            {
                if (contentBeforeName)
                {
                    builder.Append(" ");
                }

                if (FlagSet(parts, Toolbox.Core.FullName.Parts.FullScenePath) && t != null)
                {
                    BuildScenePath(t, builder, parts);
                }
                else
                {
                    builder.Append(o.name);
                }

                contentBeforeType = true;
            }

            if (FlagSet(parts, Toolbox.Core.FullName.Parts.SiblingIndex) && t)
            {
                builder.AppendFormat("[{0}]", t!.GetSiblingIndex());
            }

            if (FlagSet(parts, Toolbox.Core.FullName.Parts.TypeName))
            {
                if (contentBeforeType)
                {
                    builder.Append(":");
                }

                Type type = o.GetType();
                builder.Append(FlagSet(parts, Toolbox.Core.FullName.Parts.FullTypeName) ? type.FullName : type.Name);
            }

            string fullName = builder.ToString();

            if (maxLength > 0 && fullName.Length > maxLength)
            {
                const string insert = "...";
                int prefixLength = (maxLength - insert.Length) / 3;
                int suffixLength = maxLength - (insert.Length + prefixLength);
                string prefix = fullName.Substring(0, prefixLength);
                string suffix = fullName.Substring(fullName.Length - suffixLength, suffixLength);
                return prefix + insert + suffix;
            }

            return fullName;
        }

        private static bool FlagSet(Toolbox.Core.FullName.Parts parts, Toolbox.Core.FullName.Parts mask)
        {
            // CoreUtils tested "any bit" here. Composite flags such as FullScenePath contain the Name bit, so asking for just
            // Name (or TypeName) printed the full scene path (or full type name), and UnityUtils.GetPath repeated parents.
            return (parts & mask) == mask;
        }

        private static void BuildScenePath(Transform t, StringBuilder builder, Toolbox.Core.FullName.Parts parts)
        {
            if (t.parent != null)
            {
                BuildScenePath(t.parent, builder, parts);
                if (FlagSet(parts, Toolbox.Core.FullName.Parts.SiblingIndex))
                {
                    builder.AppendFormat("[{0}]", t.parent.GetSiblingIndex());
                }

                builder.Append("/");
            }

            builder.Append(t.name);
        }

        private static Transform? GetTransform(Object o)
        {
            Component? c = o as Component;
            if (c != null)
            {
                return c.transform;
            }

            GameObject? go = o as GameObject;
            if (go != null)
            {
                return go.transform;
            }

            return null;
        }
    }
}
