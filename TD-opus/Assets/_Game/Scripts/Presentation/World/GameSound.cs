using System.Collections.Generic;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>
    /// All sounds of the game. Clips are flat, so loudness and side come from the distance to the point the camera looks at.
    /// Lives through scenes, volumes are remembered on this computer.
    /// </summary>
    public static class GameSound
    {
        const int Voices = 28;
        const float Repeat = 0.045f, Hearing = 11, MusicFade = 0.9f;

        static readonly List<AudioSource> voices = new List<AudioSource>();
        static readonly Dictionary<string, float> playedAt = new Dictionary<string, float>();
        static readonly Dictionary<string, (AudioClip[] clips, int last)> variants = new Dictionary<string, (AudioClip[], int)>();
        static ModelLibrary library;
        static AudioSource music, oldMusic;
        static string track;
        static float master, musicVolume, musicDuck = 1;
        static int next;

        /// <summary>The point that hears the store.</summary>
        public static Vector2 Ear;

        public static float Master
        {
            get => master;
            set { master = Mathf.Clamp01(value); PlayerPrefs.SetFloat("sound", master); }
        }

        public static float Music
        {
            get => musicVolume;
            set { musicVolume = Mathf.Clamp01(value); PlayerPrefs.SetFloat("music", musicVolume); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            voices.Clear();
            playedAt.Clear();
            variants.Clear();
            library = null;
            music = oldMusic = null;
            track = null;
        }

        public static void Init(ModelLibrary source)
        {
            if (library != null) return;
            library = source;
            master = PlayerPrefs.GetFloat("sound", 0.8f);
            musicVolume = PlayerPrefs.GetFloat("music", 0.5f);
            var root = new GameObject("Sound");
            Object.DontDestroyOnLoad(root);
            for (int i = 0; i < Voices; i++) voices.Add(Source(root));
            music = Source(root);
            oldMusic = Source(root);
            music.loop = oldMusic.loop = true;
            Ui.Sound = id => Play(id, 0.6f, 0.03f);
        }

        static AudioSource Source(GameObject root)
        {
            var s = root.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0;
            return s;
        }

        /// <summary>A sound without a place: buttons, signals.</summary>
        public static void Play(string id, float volume = 1, float spread = 0.06f) => Start(id, volume, 0, spread);

        /// <summary>A sound at a point of the store.</summary>
        public static void PlayAt(string id, Vector2 at, float volume = 1, float spread = 0.08f)
        {
            Vector2 d = at - Ear;
            float far = d.magnitude / Hearing;
            float loud = volume / (1 + far * far);
            if (loud > 0.03f) Start(id, loud, Mathf.Clamp(d.x / 16, -0.8f, 0.8f), spread);
        }

        static void Start(string id, float volume, float pan, float spread)
        {
            if (library == null) return;
            float now = Time.unscaledTime;
            // Ten equal hits in one frame are one loud noise, not ten voices.
            if (playedAt.TryGetValue(id, out float last) && now - last < Repeat) return;
            AudioClip clip = PickClip(id);
            if (clip == null) return;
            playedAt[id] = now;
            AudioSource s = null;
            for (int i = 0; i < voices.Count && s == null; i++)
            {
                AudioSource v = voices[(next + i) % voices.Count];
                if (!v.isPlaying) s = v;
            }
            next++;
            if (s == null) s = voices[next % voices.Count];
            s.clip = clip;
            s.volume = volume * master;
            s.panStereo = pan;
            s.pitch = 1 + Random.Range(-spread, spread);
            s.Play();
        }

        static AudioClip PickClip(string id)
        {
            if (!variants.TryGetValue(id, out var bank))
            {
                var clips = new List<AudioClip>();
                AudioClip clip = library.SoundOf(id);
                while (clip != null)
                {
                    clips.Add(clip);
                    clip = library.SoundOf($"{id}#{clips.Count + 1}");
                }
                bank = (clips.ToArray(), -1);
                variants[id] = bank;
            }

            int count = bank.clips.Length;
            if (count < 2) return count == 0 ? null : bank.clips[0];

            int index = Random.Range(0, bank.last < 0 ? count : count - 1);
            if (bank.last >= 0 && index >= bank.last) index++;
            variants[id] = (bank.clips, index);
            return bank.clips[index];
        }

        /// <summary>Changes the music with a short fade. Null is silence.</summary>
        public static void PlayMusic(string id, float startSeconds = 0)
        {
            if (library == null || track == id) return;
            track = id;
            (music, oldMusic) = (oldMusic, music);
            music.clip = id != null ? library.SoundOf(id) : null;
            music.volume = 0;
            if (music.clip == null) return;
            music.time = startSeconds < music.clip.length ? startSeconds : 0;
            music.Play();
        }

        /// <summary>Every frame. Quiet makes the music step back, for the pause and the blackout.</summary>
        public static void Frame(float dt, bool quiet = false)
        {
            if (library == null) return;
            musicDuck = Mathf.MoveTowards(musicDuck, quiet ? 0.3f : 1, dt * 2);
            float full = master * musicVolume * 0.7f * musicDuck;
            music.volume = Mathf.MoveTowards(music.volume, full, dt * MusicFade);
            oldMusic.volume = Mathf.MoveTowards(oldMusic.volume, 0, dt * MusicFade);
            if (oldMusic.isPlaying && oldMusic.volume <= 0) oldMusic.Stop();
        }
    }
}
