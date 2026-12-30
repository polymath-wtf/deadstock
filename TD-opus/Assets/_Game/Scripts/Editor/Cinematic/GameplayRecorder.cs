using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using TD.App;
using TD.Entities;
using TD.Features;
using TD.Presentation;
using TD.Shared;
using UnityEditor;
using UnityEngine;
using UnityEngine.LowLevel;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace TD.Editor.Cinematic
{
    /// <summary>
    /// Films real matches with the interface for S10. Bots play both sides, the screen is the one of a player.
    /// Works in Play Mode started from Boot. The match is left before its end, so the profile gets no rewards.
    /// </summary>
    public static class GameplayRecorder
    {
        const string Out = "AgentBackup/cine/live";
        const int Rate = 24;

        [Serializable]
        public sealed class Take
        {
            public string name = "take", theme = "retro", melee = "spiked_bat", ranged = "bow";
            /// <summary>A staged fight from GameplayStage. Empty: bots play from the first wave.</summary>
            public string scene = "";
            public bool horde;
            public int seed = 7, wave = 2;
            /// <summary>Second of the wave to start from, and how long to film.</summary>
            public float from = 10, length = 12;
            /// <summary>Horde: seconds after the start when the commander enters a zombie. Below zero: never.</summary>
            public float possess = -1;
            /// <summary>Horde: steps of the wheel, plus is closer. The camera looks between the hero and the horde.</summary>
            public float zoom = 2;
            /// <summary>From the hero or the possessed zombie to the camera. The game has 19.</summary>
            public float distance = 14.5f;
            /// <summary>Seconds of the glide to the point where the scene ends, see GameplayStage.Eye.</summary>
            public float glide = 2;
            public float shake = 1;
        }

        static MatchRunner runner;
        static float pace;

        public static bool Busy { get; private set; }
        public static string Report { get; private set; } = "";

        /// <summary>Json of a Take.</summary>
        public static void Film(string json)
        {
            var app = Object.FindAnyObjectByType<GameApp>();
            if (app == null || Busy) { Debug.LogError("Запись игры: нужен Play Mode из Boot и свободная камера"); return; }
            Busy = true;
            Report = "";
            app.StartCoroutine(Run(app, JsonUtility.FromJson<Take>(json)));
        }

        static IEnumerator Run(GameApp app, Take take)
        {
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Trailer");
            string theme = app.Profile.theme;
            app.Profile.theme = take.theme;
            app.Play(take.horde ? ControllerKind.Bot : ControllerKind.Human, take.horde ? ControllerKind.Human : ControllerKind.Bot, take.seed);
            app.Profile.theme = theme;
            app.Match.extraPrep = 0;
            app.Match.heroLoadout = new HeroLoadout { melee = take.melee, ranged = take.ranged, skillCaps = new[] { 3, 3, 3 } };
            app.Match.hordeLoadout = new HordeLoadout { typeCaps = string.IsNullOrEmpty(take.scene) ? new[] { 2, 2, 2, 2 } : new[] { 1, 1, 1, 1 } };
            yield return null;
            yield return null;

            runner = Object.FindAnyObjectByType<MatchRunner>();
            var rig = Object.FindAnyObjectByType<CameraRig>();
            MatchSim m = runner.Sim;
            ZombieView.BodyTint = string.IsNullOrEmpty(take.scene) ? 1 : 0.35f;
            bool staged = !string.IsNullOrEmpty(take.scene);
            if (staged) GameplayStage.Open(m);
            else if (take.horde) m.hordeController = new HordeBot(new HordeSenses(m), new CommandPort(m, Side.Zombie), take.seed * 31 + 1);
            else m.heroController = new HeroBot(new HeroSenses(m), new CommandPort(m, Side.Hero), take.seed * 31);

            var lens = new SerializedObject(rig);
            lens.FindProperty("followDistance").floatValue = take.distance;
            lens.ApplyModifiedPropertiesWithoutUndo();

            PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop(), was = loop;
            loop.subSystemList = (PlayerLoopSystem[])loop.subSystemList.Clone();
            int update = Array.FindIndex(loop.subSystemList, l => l.type == typeof(UnityEngine.PlayerLoop.PreUpdate));
            PlayerLoopSystem[] steps = loop.subSystemList[update].subSystemList;
            Array.Resize(ref steps, steps.Length + 1);
            steps[steps.Length - 1] = new PlayerLoopSystem { type = typeof(GameplayRecorder), updateDelegate = Pace };
            loop.subSystemList[update].subSystemList = steps;
            PlayerLoop.SetPlayerLoop(loop);

            Time.captureDeltaTime = 1f / Rate;
            pace = 8;
            while (!m.Ended && !(staged ? GameplayStage.Skip(take.wave, take.from) : m.waves.WaveNumber >= take.wave && m.waves.Phase == MatchPhase.Wave && m.waves.WaveTime >= take.from))
            {
                if (take.horde) Look(m, rig, take);
                yield return null;
            }
            pace = 1;
            if (staged && !m.Ended)
            {
                GameplayStage.Set(take.scene);
                // The match stands still until the banner of the wave is gone and the camera is over the hero.
                pace = 0;
                for (float until = Time.unscaledTime + 8; Time.unscaledTime < until;) yield return null;
                pace = 1;
            }
            if (m.Ended) { PlayerLoop.SetPlayerLoop(was); Finish("match ended early"); app.OpenMenu(); yield break; }

            Directory.CreateDirectory(Out);
            var shot = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
            var page = new Texture2D(Screen.width, Screen.height, TextureFormat.RGBA32, false);
            Process pipe = TrailerRenderer.Pipe($"{Out}/{take.name}.mp4", page.width, page.height, false, false);
            byte[] bytes = null;
            var port = new CommandPort(m, Side.Zombie);
            var end = new WaitForEndOfFrame();
            float start = m.Time, glide = 0;
            Vector2 eye = default;
            var path = new System.Text.StringBuilder();
            rig.FilmStep = 1f / Rate;
            rig.FilmShake = take.shake;
            for (int f = 0; f < take.length * Rate && !m.Ended; f++)
            {
                if (take.horde && !staged)
                {
                    if (take.possess < 0 && m.possession.Body != null) m.possession.Release();
                    if (take.possess >= 0 && f == Mathf.RoundToInt(take.possess * Rate)) Enter(m, port);
                    Look(m, rig, take);
                }
                if (staged && GameplayStage.Eye != null)
                {
                    // The hero runs on, the camera does not: one even glide to the last thing to see.
                    if (glide <= 0) eye = rig.Focus;
                    glide += 1f / Rate;
                    rig.FilmLook = Vector2.Lerp(eye, GameplayStage.Eye.Value, Mathf.SmoothStep(0, 1, glide / take.glide));
                }
                yield return end;
                path.AppendLine(FormattableString.Invariant($"{f} hero {m.hero.pos.x:0.00} {m.hero.pos.y:0.00} aim {m.hero.aim.x:0.00} {m.hero.aim.y:0.00} eye {rig.Focus.x:0.00} {rig.Focus.y:0.00} hp {m.hero.hp:0}"));
                ScreenCapture.CaptureScreenshotIntoRenderTexture(shot);
                RenderTexture.active = shot;
                page.ReadPixels(new Rect(0, 0, page.width, page.height), 0, 0);
                RenderTexture.active = null;
                var data = page.GetRawTextureData<byte>();
                bytes = bytes ?? new byte[data.Length];
                data.CopyTo(bytes);
                pipe.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
            }
            File.WriteAllText($"{Out}/{take.name}.path.txt", path.ToString());
            rig.FilmStep = 0;
            rig.FilmShake = 1;
            rig.FilmLook = null;
            pipe.StandardInput.Close();
            pipe.WaitForExit(60000);
            PlayerLoop.SetPlayerLoop(was);
            Object.Destroy(shot);
            Object.Destroy(page);
            Finish($"{take.name} {page.width}x{page.height}, clock {m.Time - start:0.00}, wave {m.waves.WaveNumber} t{m.waves.WaveTime:0}, zombies {m.zombies.Count}, towers {m.towers.Count}, hero {m.hero.hp:0}");
            app.OpenMenu();
        }

        /// <summary>The match counts real time. Right before its update the speed is set so that every picture is 1/24 s later.</summary>
        static void Pace()
        {
            if (runner != null) runner.Speed = pace / Rate / Mathf.Clamp(Time.unscaledDeltaTime, 0.0001f, 0.1f);
        }

        static void Finish(string report)
        {
            Time.captureDeltaTime = 0;
            ZombieView.BodyTint = 1;
            Report = report;
            Busy = false;
        }

        static void Enter(MatchSim m, CommandPort port)
        {
            ZombieState best = null;
            foreach (ZombieState z in m.zombies)
                if (z.Alive && (best == null || Rank(m, z) < Rank(m, best))) best = z;
            if (best != null) port.Send(Command.Possess(best.id));
        }

        /// <summary>A big one near the hero is the best body.</summary>
        static float Rank(MatchSim m, ZombieState z) => Vector2.Distance(z.pos, m.hero.pos) - (z.Type == ZombieType.Tank ? 8 : 0);

        static void Look(MatchSim m, CameraRig rig, Take take)
        {
            if (m.possession.Body != null) return;
            Vector2 sum = Vector2.zero;
            int count = 0;
            foreach (ZombieState z in m.zombies) if (z.Alive) { sum += z.pos; count++; }
            Vector2 want = count == 0 ? m.hero.pos : (m.hero.pos + sum / count) / 2;
            Vector2 now = rig.FloorPoint(new Vector2(Screen.width / 2f, Screen.height / 2f));
            float closer = Mathf.Sign(rig.Distance - (26 - take.zoom * 2.5f)) * Mathf.Min(1, Mathf.Abs(rig.Distance - (26 - take.zoom * 2.5f)));
            rig.Fly((want - now) * 0.0025f, closer * 0.1f);
        }
    }
}
