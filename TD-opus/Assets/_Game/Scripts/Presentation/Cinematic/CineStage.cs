using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>Everything a running shot plays with: a copy of the set, figures, flying things, effects and sounds.</summary>
    public sealed class CineStage
    {
        sealed class Flying
        {
            public Transform t;
            public Vector3 vel, axis;
            public float spin, floor;
            public Quaternion? rest;
            public bool still;
        }

        sealed class Trail { public Func<Vector3> tip; public Color color; public float width, life; public readonly List<(Vector3 p, float age)> points = new List<(Vector3, float)>(); public bool on; }

        const float Gravity = 13;

        public readonly Transform root, set;
        public readonly EffectsView fx;
        public readonly BlockFactory factory;
        public readonly ModelLibrary library;
        public readonly Atmosphere air;
        public readonly Camera camera;
        /// <summary>Strength of the camera shake, 0 to 1. Dies out by itself.</summary>
        public float trauma;
        /// <summary>Called for every sound: name, volume, pitch.</summary>
        public Action<string, float, float> onSound;
        readonly CineDirector director;
        readonly List<CineActor> actors = new List<CineActor>();
        readonly List<Flying> flying = new List<Flying>();
        readonly List<Trail> trails = new List<Trail>();

        public CineStage(CineDirector d, CineShot shot)
        {
            director = d;
            camera = d.view;
            library = d.library;
            root = new GameObject("Stage " + shot.code).transform;
            set = Object.Instantiate(d.set, root).transform;
            set.name = "Set";
            foreach (string name in shot.hidden) if (Find(name) != null) Find(name).gameObject.SetActive(false);
            set.gameObject.SetActive(true);
            factory = new BlockFactory(d.theme, library);
            fx = new EffectsView(root, factory) { camera = camera };
            air = new Atmosphere(root, d.theme, d.sun, camera);
            foreach (Transform t in set.GetComponentsInChildren<Transform>())
                if (t.name.StartsWith("lamp") && t.gameObject.activeInHierarchy)
                {
                    Light l = air.Lamp(t.position + new Vector3(0, 3.5f, 0), 9, shot.lampPower);
                    l.color = shot.lampColor;
                }
            air.Render(shot.dark, 60, 0);
            d.sun.transform.rotation = Quaternion.Euler(shot.sunAngles);
            d.sun.intensity = shot.sunPower;
            RenderSettings.ambientLight *= shot.ambient;
            RenderSettings.fogColor = camera.backgroundColor = shot.sky;
        }

        public void Dispose()
        {
            fx.Dispose();
            factory.Dispose();
            air.Dispose();
            Object.Destroy(root.gameObject);
        }

        // ---- Things

        /// <summary>A part of the set by its name, hidden ones too.</summary>
        public Transform Find(string name)
        {
            foreach (Transform t in set.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }

        /// <summary>The closest part of the set with such a name.</summary>
        public Transform Nearest(string name, Vector3 to)
        {
            Transform best = null;
            foreach (Transform t in set.GetComponentsInChildren<Transform>())
                if (t.name == name && (best == null || (t.position - to).sqrMagnitude < (best.position - to).sqrMagnitude)) best = t;
            return best;
        }

        /// <summary>Tins jump off a shelf.</summary>
        public void Tins(Vector3 at, Vector3 push, int count, float spread = 0.6f)
        {
            for (int i = 0; i < count; i++)
            {
                Transform t = Make("can", at + new Vector3((Random.value - 0.5f) * 0.3f, (Random.value - 0.5f) * spread * 2, (Random.value - 0.5f) * spread * 2));
                Toss(t, push * Random.Range(0.5f, 1.2f) + Random.insideUnitSphere * 1.6f + Vector3.up * Random.value * 2, Random.Range(200, 900), 0.06f);
            }
        }

        /// <summary>A prop of the trailer or a model of the game.</summary>
        public Transform Make(string id, Transform parent = null)
        {
            GameObject prefab = director.Prop(id);
            if (prefab == null) return library.Make(id, parent != null ? parent : root);
            Transform t = Object.Instantiate(prefab, parent != null ? parent : root).transform;
            t.name = id;
            return t;
        }

        public Transform Make(string id, Vector3 at, float yaw = 0)
        {
            Transform t = Make(id);
            t.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
            return t;
        }

        public CineActor Actor(string id, Gait gait, int seed)
        {
            Transform place = BlockFactory.Group(root, id + " " + seed);
            var a = new CineActor(place, Make(id, place), gait, seed);
            actors.Add(a);
            return a;
        }

        public CineActor Zombie(string kind, int seed) => Actor("zombie/" + kind, kind == "Runner" ? Gait.Runner : kind == "Tank" ? Gait.Tank : kind == "Special" ? Gait.Special : kind == "Boss" ? Gait.Boss : Gait.Walker, seed);

        public Light Spot(Vector3 from, Vector3 to, Color c, float power, float angle, float range, bool shadows = true)
        {
            var l = new GameObject("Spot").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
            l.type = LightType.Spot;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.5f;
            l.color = c;
            l.intensity = power;
            l.range = range;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return l;
        }

        /// <summary>The thing flies, bounces from the floor and lies down. Rest is how it lies, or it stays as it fell.</summary>
        public void Toss(Transform t, Vector3 vel, float spin = 500, float floor = 0.05f, Quaternion? rest = null)
        {
            t.SetParent(root, true);
            flying.RemoveAll(f => f.t == t);
            flying.Add(new Flying { t = t, vel = vel, axis = Random.onUnitSphere, spin = spin, floor = floor, rest = rest });
        }

        // ---- Effects over the game ones

        /// <summary>A trace behind a moving point. Turn it on for the time of the blow.</summary>
        public Action<bool> Trace(Func<Vector3> tip, Color c, float width = 0.3f, float life = 0.13f)
        {
            var t = new Trail { tip = tip, color = c, width = width, life = life };
            trails.Add(t);
            return on => t.on = on;
        }

        /// <summary>Star, sparks and shake of a good hit.</summary>
        public void Smack(Vector3 p, Vector3 way, float power = 1)
        {
            fx.Burst(p, new Color(1, 0.86f, 0.3f), 0.85f * power, 0.16f);
            fx.Spikes(p, Color.white, 9, 0.25f * power, 0.8f * power, way, 150, 0.09f, 0.2f);
            fx.Sparks(p, new Color(1, 0.72f, 0.3f), 16, 6, 0.07f, 0.4f, way * 3);
            fx.Flash(p, new Color(1, 0.8f, 0.5f), 5, 9 * power, 0.14f);
            trauma = Mathf.Max(trauma, 0.45f * power);
        }

        /// <summary>A drawn ball of fire: a white heart, orange clouds around it, dark ones over it later.</summary>
        public void Fireball(Vector3 p, float r)
        {
            fx.Glow(p, new Color(1, 0.8f, 0.5f, 1), r * 5, 0.25f);
            fx.Smoke(p, new Color(0.92f, 0.36f, 0.07f, 1), 22, r, r * 1.1f, 0.85f, r * 0.7f);
            fx.Smoke(p, new Color(1, 0.5f, 0.1f, 1), 22, r * 0.8f, r, 0.74f, r * 0.6f);
            fx.Smoke(p, new Color(1, 0.78f, 0.25f, 1), 16, r * 0.55f, r * 0.85f, 0.56f, r * 0.5f);
            fx.Smoke(p, new Color(1, 0.98f, 0.85f, 1), 9, r * 0.3f, r * 0.7f, 0.26f, r * 0.4f);
        }

        /// <summary>Dust that hangs in the light.</summary>
        public void Motes(Vector3 center, Vector3 size, int count, float life = 9)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 p = center + Vector3.Scale(size, new Vector3(Random.value - 0.5f, Random.value - 0.5f, Random.value - 0.5f));
                ref Bit b = ref fx.Add(FxShape.Dot, p, new Color(1, 0.9f, 0.7f, Random.Range(0.12f, 0.5f)), Random.Range(0.012f, 0.03f), life);
                b.vel = Random.insideUnitSphere * 0.12f;
                b.age = Random.value * life * 0.3f;
            }
        }

        public void Sound(string id, float volume = 1, float pitch = 1) => onSound?.Invoke(id, volume, pitch);

        // ---- Step

        public void Begin(float dt)
        {
            trauma = Mathf.MoveTowards(trauma, 0, dt * 1.6f);
            fx.Update(dt);
            foreach (Flying f in flying) Move(f, dt);
        }

        public void End(float dt)
        {
            foreach (CineActor a in actors) a.Apply(dt);
            foreach (Trail t in trails) Draw(t, dt);
            fx.Flush();
        }

        static void Move(Flying f, float dt)
        {
            if (f.still || f.t == null) return;
            f.vel.y -= Gravity * dt;
            Vector3 p = f.t.position + f.vel * dt;
            f.t.Rotate(f.axis, f.spin * dt, Space.World);
            if (p.y < f.floor && f.vel.y < 0)
            {
                p.y = f.floor;
                f.vel = new Vector3(f.vel.x * 0.6f, f.vel.y * -0.3f, f.vel.z * 0.6f);
                f.spin *= 0.45f;
                if (f.vel.y < 0.5f) f.vel.y = 0;
            }
            f.t.position = p;
            if (p.y > f.floor + 0.02f) return;
            float k = 1 - Mathf.Exp(-4 * dt);
            f.vel = Vector3.Lerp(f.vel, Vector3.zero, k);
            f.spin = Mathf.Lerp(f.spin, 0, k * 1.5f);
            if (f.rest.HasValue) f.t.rotation = Quaternion.Slerp(f.t.rotation, f.rest.Value, 1 - Mathf.Exp(-14 * dt));
            f.still = f.vel.sqrMagnitude < 0.0004f && f.spin < 2;
        }

        void Draw(Trail t, float dt)
        {
            for (int i = t.points.Count - 1; i >= 0; i--)
            {
                t.points[i] = (t.points[i].p, t.points[i].age + dt);
                if (t.points[i].age > t.life) t.points.RemoveAt(i);
            }
            if (t.on && (t.points.Count == 0 || (t.points[t.points.Count - 1].p - t.tip()).sqrMagnitude > 0.0009f)) t.points.Add((t.tip(), 0));
            for (int i = 1; i < t.points.Count; i++)
            {
                float k = 1 - t.points[i].age / t.life;
                Vector3 a = t.points[i - 1].p, b = t.points[i].p, over = (b - a) * 0.12f;
                Color c = t.color;
                c.a *= k;
                fx.Beam(a - over, b + over, c, t.width * k, false);
            }
        }
    }
}
