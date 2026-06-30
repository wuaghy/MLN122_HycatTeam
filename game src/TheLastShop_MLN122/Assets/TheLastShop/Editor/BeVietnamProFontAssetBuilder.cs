using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TheLastShop.EditorTools
{
    /// <summary>
    /// Creates TextMesh Pro font assets for Be Vietnam Pro.
    /// </summary>
    public static class BeVietnamProFontAssetBuilder
    {
        public const string FontFolderPath = "Assets/TheLastShop/Fonts/TMP";
        public const string RegularFontPath = "Assets/Fonts/BeVietnamPro/BeVietnamPro-Regular.ttf";
        public const string BoldFontPath = "Assets/Fonts/BeVietnamPro/BeVietnamPro-Bold.ttf";
        public const string RegularFontAssetPath = FontFolderPath + "/BeVietnamPro-Regular SDF.asset";
        public const string BoldFontAssetPath = FontFolderPath + "/BeVietnamPro-Bold SDF.asset";

        [MenuItem("Tools/The Last Shop/Generate TMP Font Assets")]
        public static void GenerateFontAssetsFromMenu()
        {
            EnsureFontFolders();
            if (!EnsureTextMeshProEssentials())
            {
                return;
            }

            CreateOrReplaceFontAsset(RegularFontPath, RegularFontAssetPath);
            CreateOrReplaceFontAsset(BoldFontPath, BoldFontAssetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[BeVietnamProFontAssetBuilder] TMP font assets generated for Be Vietnam Pro.");
        }

        public static TMP_FontAsset GetRegularFontAsset()
        {
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RegularFontAssetPath);
        }

        public static TMP_FontAsset GetBoldFontAsset()
        {
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontAssetPath);
        }

        public static void EnsureFontAssetsExist()
        {
            EnsureFontFolders();
            if (!EnsureTextMeshProEssentials())
            {
                return;
            }

            if (GetRegularFontAsset() == null)
            {
                CreateOrReplaceFontAsset(RegularFontPath, RegularFontAssetPath);
            }

            if (GetBoldFontAsset() == null)
            {
                CreateOrReplaceFontAsset(BoldFontPath, BoldFontAssetPath);
            }
        }

        private static bool EnsureTextMeshProEssentials()
        {
            if (TMP_Settings.instance != null)
            {
                return true;
            }

            string packagePath = FindTmpEssentialResourcesPackage();
            if (!string.IsNullOrEmpty(packagePath))
            {
                AssetDatabase.ImportPackage(packagePath, false);
                AssetDatabase.Refresh();
            }

            if (TMP_Settings.instance != null)
            {
                return true;
            }

            Debug.LogError(
                "[BeVietnamProFontAssetBuilder] TextMesh Pro Essential Resources are missing. " +
                "Open Window > TextMeshPro > Import TMP Essential Resources, then run Tools > The Last Shop > Generate TMP Font Assets again.");
            return false;
        }

        private static string FindTmpEssentialResourcesPackage()
        {
            string[] packagePaths = Directory.GetFiles(
                "Library/PackageCache",
                "TMP Essential Resources.unitypackage",
                SearchOption.AllDirectories);

            if (packagePaths.Length > 0)
            {
                return packagePaths[0];
            }

            string projectPackagePath = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
            return File.Exists(projectPackagePath) ? projectPackagePath : string.Empty;
        }

        private static void EnsureFontFolders()
        {
            EnsureFolder("Assets/TheLastShop", "Fonts");
            EnsureFolder("Assets/TheLastShop/Fonts", "TMP");
        }

        private static void EnsureFolder(string parent, string childName)
        {
            string targetPath = $"{parent}/{childName}";
            if (!AssetDatabase.IsValidFolder(targetPath))
            {
                AssetDatabase.CreateFolder(parent, childName);
            }
        }

        private static void CreateOrReplaceFontAsset(string sourceFontPath, string assetPath)
        {
            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(sourceFontPath);
            if (sourceFont == null)
            {
                Debug.LogWarning($"[BeVietnamProFontAssetBuilder] Source font not found at '{sourceFontPath}'.");
                return;
            }

            TMP_FontAsset existingAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);

            if (fontAsset == null)
            {
                Debug.LogError($"[BeVietnamProFontAssetBuilder] Could not create TMP font asset from '{sourceFontPath}'.");
                return;
            }

            if (existingAsset != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            fontAsset.name = Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            if (fontAsset.material != null)
            {
                fontAsset.material.name = $"{fontAsset.name} Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            if (fontAsset.atlasTextures != null)
            {
                foreach (Texture2D atlasTexture in fontAsset.atlasTextures)
                {
                    if (atlasTexture == null)
                    {
                        continue;
                    }

                    atlasTexture.name = $"{fontAsset.name} Atlas";
                    AssetDatabase.AddObjectToAsset(atlasTexture, fontAsset);
                }
            }

            EditorUtility.SetDirty(fontAsset);
        }
    }
}
