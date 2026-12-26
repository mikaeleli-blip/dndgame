using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

namespace Adventure.CombatLab
{
    public static class CombatLabEditor
    {
        const string ScenePath = "Assets/Adventure/CombatLab/CombatSandbox.unity";

        [MenuItem("Adventure/Open Combat Sandbox")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var cam = new GameObject("Arena Camera",typeof(Camera)).GetComponent<Camera>();
                cam.tag = "MainCamera";
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color32(11,15,21,255);
                cam.orthographic = true;
                cam.orthographicSize = 6;
                cam.transform.position = new Vector3(0,0,-10);
                new GameObject("Combat Sandbox",typeof(CombatBoard));
                if (!EditorSceneManager.SaveScene(scene,ScenePath))
                    throw new IOException("Could not save combat sandbox.");
            }
            else EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("[CombatLab] Opened " + ScenePath);
        }

        // Explicit Unity -executeMethod entry point. Normal project startup remains unchanged.
        public static void Launch()
        {
            EditorApplication.delayCall += () => EditorApplication.delayCall += Play;
        }
        static void Play()
        {
            Open();
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != ScenePath) return;
            EditorApplication.ExecuteMenuItem("Window/General/Game");
            EditorApplication.isPlaying = true;
        }
    }

    sealed class ArenaTextureImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Adventure/CombatLab/Resources/CombatLab/")) return;
            var t = (TextureImporter) assetImporter;
            t.npotScale = TextureImporterNPOTScale.None;
            t.mipmapEnabled = false;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.alphaIsTransparency = true;
        }
    }
}
