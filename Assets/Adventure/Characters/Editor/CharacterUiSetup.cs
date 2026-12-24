using System;
using System.IO;
using Adventure.Characters.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.UIElements;

namespace Adventure.Characters.EditorTools
{
    /// <summary>
    /// Makes Resources/CharacterBuilder/BuilderPanel.asset when it is missing: with that asset in the project, player
    /// builds include the UI Toolkit shaders. Runs when the editor loads, before Play and before a build, and never
    /// touches an asset that is already there.
    /// </summary>
    [InitializeOnLoad]
    sealed class CharacterUiSetup : IPreprocessBuildWithReport
    {
        const string Folder = "Assets/Adventure/Characters/Resources/CharacterBuilder";
        const string PanelPath = Folder + "/BuilderPanel.asset", ThemePath = Folder + "/BuilderTheme.tss";

        static CharacterUiSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode) TrySetUp();
            };
            EditorApplication.playModeStateChanged += change =>
            {
                if (change == PlayModeStateChange.ExitingEditMode) TrySetUp();
            };
        }

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!SetUp()) throw new BuildFailedException("The character screen's theme is missing or not imported: " + ThemePath);
        }

        static void TrySetUp()
        {
            try { SetUp(); }
            catch (Exception e) { Debug.LogException(e); }
        }

        /// <summary>True when the asset is there afterwards.</summary>
        static bool SetUp()
        {
            if (File.Exists(PanelPath)) return true;
            var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            if (theme == null) return false; // not imported yet: the game makes its own settings, and the next load tries again
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            CharacterScreen.Configure(settings, theme);
            AssetDatabase.CreateAsset(settings, PanelPath);
            AssetDatabase.SaveAssetIfDirty(settings);
            Debug.Log("[Characters] Created " + PanelPath + ".");
            return true;
        }

        [MenuItem("Adventure/Set Up Character UI")]
        static void Menu() =>
            Debug.Log(SetUp() ? "[Characters] " + PanelPath + " is in place." : "[Characters] " + ThemePath + " is missing or not imported.");
    }
}
