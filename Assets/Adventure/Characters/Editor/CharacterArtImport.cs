using System;
using UnityEditor;
using UnityEngine;

namespace Adventure.Characters.EditorTools
{
    /// <summary>
    /// Import settings for the pictures of the character screen, because the repository has no .meta files.
    /// Large pictures are compressed (BC7 on PC), small ones keep their exact pixels. All have mipmaps for windows smaller
    /// than the pictures were made for; the bias keeps them sharp at 2560x1440.
    /// </summary>
    sealed class CharacterArtImport : AssetPostprocessor
    {
        const string Folder = "Assets/Adventure/Characters/Resources/CharacterBuilder/Art";
        const int LargestSize = 4096, SmallSide = 256;
        const float Bias = -0.6f;

        // Unity imports the folder again when this number goes up.
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder + "/", StringComparison.Ordinal)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default; // Resources.Load<Texture2D>
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true; // no dark or white line around transparent parts
            importer.isReadable = false;
            importer.mipmapEnabled = true;
            importer.ignoreMipmapLimit = true; // the quality level must not blur the interface
            importer.filterMode = FilterMode.Trilinear;
            importer.mipMapBias = Bias;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = LargestSize;
            importer.textureCompression = Compression(importer);
        }

        /// <summary>BC7 needs sides in multiples of 4.</summary>
        static TextureImporterCompression Compression(TextureImporter importer)
        {
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            return Mathf.Max(width, height) > SmallSide && width % 4 == 0 && height % 4 == 0
                ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }

        /// <summary>
        /// On a fresh clone the pictures can be imported before this code has compiled, with Unity's own settings. Import
        /// those again, once per session.
        /// </summary>
        [InitializeOnLoadMethod]
        static void CheckOnLoad()
        {
            const string key = "Adventure.CharacterArtChecked";
            if (SessionState.GetBool(key, false)) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                SessionState.SetBool(key, true);
                if (!AssetDatabase.IsValidFolder(Folder)) return;
                int again = 0;
                try
                {
                    AssetDatabase.StartAssetEditing();
                    foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Folder }))
                    {
                        if (!(AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) is TextureImporter importer) || IsRight(importer)) continue;
                        importer.SaveAndReimport(); // OnPreprocessTexture sets them
                        again++;
                    }
                }
                finally { AssetDatabase.StopAssetEditing(); }
                if (again > 0) Debug.Log("[Characters] Imported " + again + " pictures again with the character screen's settings.");
            };
        }

        static bool IsRight(TextureImporter importer) =>
            importer.npotScale == TextureImporterNPOTScale.None && importer.alphaIsTransparency && importer.mipmapEnabled
            && importer.filterMode == FilterMode.Trilinear && importer.maxTextureSize == LargestSize && importer.textureCompression == Compression(importer);
    }
}
