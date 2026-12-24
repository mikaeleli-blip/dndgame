using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Adventure.Data.Editor
{
    /// <summary>
    /// The compendium lives in the repo's Compendium/ folder (outside Assets, so Codex's tools and the GitHub pages keep
    /// working). The editor reads it there. For a player build this copies its JSON into
    /// Assets/StreamingAssets/Compendium just before the build and removes the copy afterwards.
    /// </summary>
    sealed class CompendiumBuildStep : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        static string Source => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Compendium"));
        static string Target => Path.Combine(Application.streamingAssetsPath, "Compendium");

        public void OnPreprocessBuild(BuildReport report)
        {
            var c = Compendium.Load(Source);
            if (!c.Ok)
            {
                c.Log();
                throw new BuildFailedException("Compendium has " + c.Errors.Count + " errors; see the console.");
            }
            RemoveCopy();
            int files = 0;
            foreach (var path in Directory.GetFiles(Source, "*.json", SearchOption.AllDirectories))
            {
                string dest = Path.Combine(Target, Path.GetRelativePath(Source, path));
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(path, dest, true);
                files++;
            }
            Debug.Log("[Compendium] Copied " + files + " JSON files into StreamingAssets for the build.");
        }

        public void OnPostprocessBuild(BuildReport report) => RemoveCopy();

        static void RemoveCopy()
        {
            if (Directory.Exists(Target)) Directory.Delete(Target, true);
            if (File.Exists(Target + ".meta")) File.Delete(Target + ".meta");
        }

        [MenuItem("Adventure/Check Compendium")]
        static void Check() => Compendium.LoadDefault();
    }
}
