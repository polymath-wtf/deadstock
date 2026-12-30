using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TD.Editor
{
    /// <summary>Browser build. The output is a static folder: Tools/serve-web.mjs shows it locally, Vercel hosts it.</summary>
    public static class WebBuild
    {
        const string Output = "Builds/WebGL/Deadstock";

        [MenuItem("TD/Build Web")]
        static void Menu() => Build();

        /// <summary>Entry point for -executeMethod: the exit code tells the result.</summary>
        public static void Batch() => EditorApplication.Exit(Build() ? 0 : 1);

        static bool Build()
        {
            // The server sends Content-Encoding, so the slow JavaScript unpacker is not needed.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = false;
            // New content gets a new name, so files can be cached forever.
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.threadsSupport = false;
            // Saves need IDBFS. Emscripten loses it without an error when the web module sits behind a folder link (ours is on D:).
            PlayerSettings.WebGL.emscriptenArgs = "-sDEFAULT_LIBRARY_FUNCS_TO_INCLUDE=$IDBFS";
            // App UI comes with the AI Inference package and the game does not use it. Its native web library is made for another Emscripten and does not link.
            foreach (PluginImporter plugin in PluginImporter.GetAllImporters())
                if (plugin.assetPath.StartsWith("Packages/com.unity.dt.app-ui/")) plugin.SetIncludeInBuildDelegate(_ => false);

            // Hashed names pile up from build to build.
            if (Directory.Exists(Output)) Directory.Delete(Output, true);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = Output,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                extraScriptingDefines = new[] { "APP_UI_EDITOR_ONLY" }
            });

            bool ok = report.summary.result == BuildResult.Succeeded;
            if (ok && !HasSaves())
            {
                Debug.LogError("WEB BUILD has no IDBFS: the page will stop before the game starts");
                ok = false;
            }
            Debug.Log($"WEB BUILD {report.summary.result}, {report.summary.totalTime.TotalMinutes:0.0} min, {report.summary.totalErrors} errors");
            if (ok)
                foreach (string f in Directory.GetFiles(Output, "*", SearchOption.AllDirectories))
                    Debug.Log($"WEB FILE {new FileInfo(f).Length / 1048576f:0.00} MB {f}");
            return ok;
        }

        static bool HasSaves()
        {
            string file = Directory.GetFiles(Output + "/Build", "*.framework.js.br").Single();
            using var text = new StreamReader(new BrotliStream(File.OpenRead(file), CompressionMode.Decompress));
            return text.ReadToEnd().Contains("indexedDB");
        }
    }
}
