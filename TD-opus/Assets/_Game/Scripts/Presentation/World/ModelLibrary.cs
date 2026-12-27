using System;
using System.Collections.Generic;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>
    /// Models and icons by name: "weapon/katana", "tower/tesla/2", "zombie/tank". The simulation knows only ids of its data,
    /// so the look of a thing can change without touching the rules.
    /// </summary>
    [CreateAssetMenu(menuName = "TD/Model Library")]
    public sealed class ModelLibrary : ScriptableObject
    {
        [Serializable] public struct Model { public string id; public GameObject prefab; }
        [Serializable] public struct Icon { public string id; public Texture2D texture; }
        [Serializable] public struct Sound { public string id; public AudioClip clip; }

        public Material world, glass, fxAdd, fxBlend;
        public Material lit, glow, clear;
        public Model[] models = new Model[0];
        public Icon[] icons = new Icon[0];
        public Sound[] sounds = new Sound[0];

        [NonSerialized] Dictionary<string, GameObject> modelById;
        [NonSerialized] Dictionary<string, Texture2D> iconById;
        [NonSerialized] Dictionary<string, AudioClip> soundById;

        public GameObject Find(string id)
        {
            if (modelById == null)
            {
                modelById = new Dictionary<string, GameObject>();
                foreach (Model m in models) modelById[m.id] = m.prefab;
            }
            return modelById.TryGetValue(id, out GameObject g) ? g : null;
        }

        public Texture2D IconOf(string id)
        {
            if (iconById == null)
            {
                iconById = new Dictionary<string, Texture2D>();
                foreach (Icon i in icons) iconById[i.id] = i.texture;
            }
            return iconById.TryGetValue(id, out Texture2D t) ? t : null;
        }

        public AudioClip SoundOf(string id)
        {
            if (soundById == null)
            {
                soundById = new Dictionary<string, AudioClip>();
                foreach (Sound s in sounds) soundById[s.id] = s.clip;
            }
            return soundById.TryGetValue(id, out AudioClip c) ? c : null;
        }

        /// <summary>A copy of the model under the parent, or an empty group when there is no such model.</summary>
        public Transform Make(string id, Transform parent)
        {
            GameObject prefab = Find(id);
            Transform t = prefab != null ? Instantiate(prefab).transform : new GameObject(id).transform;
            t.name = id;
            t.SetParent(parent, false);
            return t;
        }

        void OnValidate()
        {
            modelById = null;
            iconById = null;
            soundById = null;
        }
    }
}
