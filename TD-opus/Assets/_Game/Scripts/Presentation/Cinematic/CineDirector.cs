using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>Plays the shots of the trailer one after another, or films one of them frame by frame.</summary>
    public sealed class CineDirector : MonoBehaviour
    {
        const int Fps = 24;

        public LevelThemeDef theme;
        public ModelLibrary library;
        public Camera view;
        public Light sun;
        [Tooltip("The store and the street. Every shot plays in its own copy.")] public GameObject set;
        [Tooltip("Props that exist only in the trailer.")] public GameObject[] props = new GameObject[0];
        [Tooltip("Play the whole trailer in Play Mode.")] public bool playOnStart = true;

        CineStage stage;
        AudioSource voice;

        public CineShot[] Shots => GetComponentsInChildren<CineShot>();
        public CineShot Shot(string code) => Array.Find(Shots, x => x.code == code);
        public GameObject Prop(string id) => Array.Find(props, x => x != null && x.name == id);

        void Awake()
        {
            Application.runInBackground = true;
            set.SetActive(false);
            voice = gameObject.AddComponent<AudioSource>();
        }

        void Start()
        {
            if (playOnStart) StartCoroutine(PlayAll());
        }

        void OnDisable() => End();

        IEnumerator PlayAll()
        {
            foreach (CineShot shot in Shots)
            {
                Begin(shot, 0);
                stage.onSound = (id, volume, pitch) => { if (library.SoundOf(id) is AudioClip c && c != null) voice.PlayOneShot(c, volume); };
                yield return null;
                for (float t = 0; t < shot.length;)
                {
                    float step = Mathf.Min(Time.deltaTime, 0.05f);
                    int n = Mathf.Max(1, Mathf.CeilToInt(step * 120));
                    for (int i = 0; i < n; i++) shot.Step(step / n);
                    t += step;
                    yield return null;
                }
                End();
            }
        }

        // Half a second is played before the first frame, so nobody starts from a stiff pose.
        void Begin(CineShot shot, float from)
        {
            End();
            Random.InitState(shot.code.GetHashCode() & 0xFFFF);
            stage = new CineStage(this, shot);
            shot.Begin(stage, from - CineShot.Handle);
            for (int i = 0; i < 60; i++) shot.Step(CineShot.Handle / 60);
        }

        void End()
        {
            stage?.Dispose();
            stage = null;
        }

        /// <summary>
        /// Films a shot with half a second more on both sides. Steps are moments per frame, the shutter is open for half of them.
        /// The frame number is counted from the edited piece, so the first ones are negative.
        /// </summary>
        public IEnumerator Film(CineShot shot, int width, int height, int steps, int lens, Action<int, Texture2D> onFrame, Action<int, Texture2D> onStill, Action<float, string, float, float> onSound, Action done)
        {
            var film = new CineFilm(width, height);
            // A soft background out of a few pictures would only double the lines.
            float aperture = steps * lens < 12 ? 0 : shot.aperture;
            float clock = 0;
            Begin(shot, -CineShot.Handle);
            stage.onSound = (id, volume, pitch) => onSound(clock, id, volume, pitch);
            // Things of the last stage are gone only after this frame.
            yield return null;
            int extra = Mathf.RoundToInt(CineShot.Handle * Fps), count = Mathf.RoundToInt(shot.length * Fps), open = Mathf.Max(1, steps / 2);
            for (int f = -extra; f < count + extra; f++)
            {
                if (Array.IndexOf(shot.stills, f) >= 0)
                {
                    film.Open(24);
                    film.Expose(view, shot.Aim(view), shot.aperture, 24);
                    onStill(f, film.Close());
                }
                film.Open(open * lens);
                for (int i = 0; i < steps; i++)
                {
                    if (i < open) film.Expose(view, shot.Aim(view), aperture, lens);
                    clock = (f + (float)i / steps) / Fps;
                    shot.Step(1f / Fps / steps);
                }
                onFrame(f, film.Close());
                yield return null;
            }
            film.Dispose();
            End();
            done();
        }
    }
}
