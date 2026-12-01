#nullable enable
using System;
using System.IO;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetUsages;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>
    /// Gives each test its own temporary reference database (never the project's) and a folder of test assets:
    /// a texture, and a material whose path holds an apostrophe and brackets and which uses the texture.
    /// </summary>
    public abstract class AssetUsagesTestBase
    {
        protected const string Folder = "Assets/_AssetUsagesTest";
        protected const string TexturePath = Folder + "/Tex.png";
        protected const string QuotedMaterialPath = Folder + "/It's a [quoted] Mat.mat";

        private string _databaseFile = string.Empty;
        private IDisposable? _scope;

        protected string TextureGuid => AssetDatabase.AssetPathToGUID(TexturePath);

        [SetUp]
        public void BaseSetUp()
        {
            _databaseFile = Path.Combine(Path.GetTempPath(), "toolbox-guidrefs-" + Guid.NewGuid().ToString("N") + ".db");
            _scope = GuidDataService.UseTestDatabase(_databaseFile);

            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.CreateFolder("Assets", "_AssetUsagesTest");

            Texture2D texture = new Texture2D(2, 2);
            File.WriteAllBytes(TexturePath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(TexturePath);

            Material material = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(material, QuotedMaterialPath);
            material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
        }

        [TearDown]
        public void BaseTearDown()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.Refresh();
            _scope?.Dispose();
            _scope = null;
            TryDelete(_databaseFile);
        }

        /// <summary>Tells the service the test assets were imported, as the asset change hub would.</summary>
        protected static void ImportedChange(params string[] paths)
        {
            GuidDataService.OnAssetsChanged(new AssetChanges(paths, null, null, null));
        }

        private static void TryDelete(string file)
        {
            try
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            catch (IOException)
            {
                // A temporary file in the temp folder; the operating system cleans it up later.
            }
        }
    }
}
