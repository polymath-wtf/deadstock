using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TD.Presentation;
using UnityEditor;
using UnityEngine;

namespace TD.Editor
{
    public static partial class ArtBuilder
    {
        const string Audio = Root + "/Audio";

        /// <summary>Registers every wav made by Tools/build_sounds.mjs and build_music.mjs. "hero/step_2" is the second variant of "hero/step".</summary>
        [MenuItem("TD/Rebuild Art/Sounds")]
        public static int BuildSounds()
        {
            AssetDatabase.Refresh();
            var sounds = new List<ModelLibrary.Sound>();
            foreach (string file in Directory.GetFiles(Audio, "*.wav", SearchOption.AllDirectories))
            {
                string path = file.Replace(Path.DirectorySeparatorChar, '/'), id = path.Substring(Audio.Length + 1, path.Length - Audio.Length - 5);
                bool music = id.StartsWith("music/");
                var i = (AudioImporter)AssetImporter.GetAtPath(path);
                AudioImporterSampleSettings s = i.defaultSampleSettings;
                s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
                s.quality = 0.6f;
                s.preloadAudioData = true;
                i.defaultSampleSettings = s;
                i.forceToMono = false;
                i.loadInBackground = music;
                i.SaveAndReimport();
                sounds.Add(new ModelLibrary.Sound { id = Regex.Replace(id, @"_(\d)$", "#$1"), clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path) });
            }
            ModelLibrary lib = Library();
            lib.sounds = sounds.ToArray();
            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            return sounds.Count;
        }
    }
}
