using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using TD.Presentation.Cinematic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace TD.Editor.Cinematic
{
    /// <summary>
    /// Films the shots of Trailer.unity to trailer/3d-footage. Works in Play Mode of that scene:
    /// S0X.mp4 has half a second more on both sides, S0X_cut.mp4 is the edited piece, frames/S0X_F.png are sharp stills.
    /// </summary>
    public static class TrailerRenderer
    {
        const string Out = "../trailer/3d-footage", DraftOut = "AgentBackup/cine/draft";
        static readonly string[] names = { "F", "M", "M2", "M3" };
        static readonly Queue<(string code, bool draft)> queue = new Queue<(string, bool)>();
        static readonly List<Process> pipes = new List<Process>();
        static byte[] page;

        public static bool Busy { get; private set; }

        [MenuItem("TD/Trailer/Film All Shots (Play Mode)", priority = 40)]
        static void FilmAll()
        {
            foreach (CineShot s in Director().Shots) queue.Enqueue((s.code, false));
            Next();
        }

        [MenuItem("TD/Trailer/Film Selected Shot (Play Mode)", priority = 41)]
        static void FilmSelected()
        {
            CineShot s = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponent<CineShot>() : null;
            if (s != null) Film(s.code, false);
            else Debug.LogWarning("Выбери объект кадра S01…S09 на сцене Trailer");
        }

        [MenuItem("TD/Trailer/Film All Shots (Play Mode)", true)]
        [MenuItem("TD/Trailer/Film Selected Shot (Play Mode)", true)]
        static bool CanFilm() => Application.isPlaying && Director() != null;

        static CineDirector Director() => Object.FindAnyObjectByType<CineDirector>();

        /// <summary>Codes may be several, with spaces between.</summary>
        public static void Film(string codes, bool draft)
        {
            foreach (string c in codes.Split(' ')) if (c != "") queue.Enqueue((c, draft));
            if (!Busy) Next();
        }

        static void Next()
        {
            Busy = false;
            if (queue.Count == 0) return;
            (string code, bool draft) = queue.Dequeue();
            CineDirector d = Director();
            CineShot shot = d != null ? d.Shot(code) : null;
            if (shot == null) { Debug.LogError("Нет кадра " + code); Next(); return; }
            Busy = true;
            string folder = draft ? DraftOut : Out;
            Directory.CreateDirectory(folder + "/frames");
            int w = draft ? 960 : 1920, h = draft ? 540 : 1080, count = Mathf.RoundToInt(shot.length * 24);
            Process full = Pipe($"{folder}/{code}.mp4", w, h, draft), cut = Pipe($"{folder}/{code}_cut.mp4", w, h, draft);
            var sounds = new List<string>();
            d.StopAllCoroutines();
            d.StartCoroutine(d.Film(shot, w, h, draft ? 4 : 16, draft ? 1 : 3,
                (f, t) =>
                {
                    page = page ?? new byte[0];
                    var data = t.GetRawTextureData<byte>();
                    if (page.Length != data.Length) page = new byte[data.Length];
                    data.CopyTo(page);
                    full.StandardInput.BaseStream.Write(page, 0, page.Length);
                    if (f >= 0 && f < count) cut.StandardInput.BaseStream.Write(page, 0, page.Length);
                },
                (f, t) => File.WriteAllBytes($"{folder}/frames/{code}_{Name(shot, f)}.png", t.EncodeToPNG()),
                (time, id, volume, pitch) => sounds.Add(string.Format(CultureInfo.InvariantCulture, "{0:0.000} {1} {2:0.00} {3:0.00}", time, id, volume, pitch)),
                () =>
                {
                    ClosePipes();
                    File.WriteAllLines($"{folder}/{code}.sounds.txt", sounds);
                    Next();
                }));
        }

        static string Name(CineShot shot, int frame)
        {
            int i = System.Array.IndexOf(shot.stills, frame);
            return i == shot.stills.Length - 1 ? "L" : names[i];
        }

        internal static Process Pipe(string file, int w, int h, bool draft, bool flip = true)
        {
            string tool = File.Exists("C:/ffmpeg/ffmpeg.exe") ? "C:/ffmpeg/ffmpeg.exe" : "ffmpeg";
            var p = Process.Start(new ProcessStartInfo(tool, $"-y -loglevel error -f rawvideo -pix_fmt rgba -s {w}x{h} -r 24 -i - -vf {(flip ? "vflip," : "")}scale=out_color_matrix=bt709:out_range=tv -colorspace bt709 -color_primaries bt709 -color_trc bt709 -c:v libx264 -preset {(draft ? "veryfast" : "slow")} -crf {(draft ? 20 : 12)} -pix_fmt yuv420p \"{Path.GetFullPath(file)}\"")
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = true,
            });
            pipes.Add(p);
            return p;
        }

        static void ClosePipes()
        {
            foreach (Process p in pipes)
            {
                try { p.StandardInput.Close(); p.WaitForExit(60000); }
                catch (IOException e) { Debug.LogException(e); }
            }
            pipes.Clear();
        }

        [InitializeOnLoadMethod]
        static void Watch() => EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.ExitingPlayMode) return;
            queue.Clear();
            ClosePipes();
            Busy = false;
        };

        [MenuItem("TD/Trailer/Open Scene", priority = 1)]
        public static void Open()
        {
            if (!Application.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(TrailerSet.ScenePath);
        }
    }
}
