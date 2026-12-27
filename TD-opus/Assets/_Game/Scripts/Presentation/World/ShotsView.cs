using System.Collections.Generic;
using TD.Features;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>Everything that flies: arrows, records, dynamite, carts, rocks and sparks.</summary>
    public sealed class ShotsView
    {
        sealed class Shot { public Transform t; public string id; public float age; }

        readonly MatchSim m;
        readonly ModelLibrary library;
        readonly EffectsView fx;
        readonly Transform root;
        readonly Dictionary<int, Shot> shots = new Dictionary<int, Shot>();
        readonly List<int> stale = new List<int>();

        public ShotsView(MatchSim match, ModelLibrary modelLibrary, EffectsView effects, Transform parent)
        {
            m = match;
            library = modelLibrary;
            fx = effects;
            root = BlockFactory.Group(parent, "Shots");
        }

        static string IdOf(ProjectileState p) =>
            p.weapon != null ? p.weapon.id : p.kind == ProjectileKind.Cart ? "cart" : p.kind == ProjectileKind.Debris ? "debris" : "spark";

        public void Render(float alpha, float time, float dt)
        {
            stale.Clear();
            stale.AddRange(shots.Keys);
            foreach (ProjectileState p in m.projectiles)
            {
                stale.Remove(p.id);
                if (!shots.TryGetValue(p.id, out Shot s))
                {
                    string id = IdOf(p);
                    shots[p.id] = s = new Shot { id = id, t = library.Make("shot/" + id, root) };
                }
                s.age += dt;
                Draw(s, p, Vector2.Lerp(p.prevPos, p.pos, alpha), time, dt);
            }
            foreach (int id in stale)
            {
                Object.Destroy(shots[id].t.gameObject);
                shots.Remove(id);
            }
        }

        void Draw(Shot s, ProjectileState p, Vector2 at, float time, float dt)
        {
            Quaternion look = BlockFactory.Look(p.velocity);
            Vector3 pos = BlockFactory.At(at, 0.9f), back = look * Vector3.back;
            switch (s.id)
            {
                case "boomerang_axe":
                case "vinyl_launcher":
                    bool axe = s.id == "boomerang_axe";
                    look = Quaternion.Euler(axe ? 0 : Mathf.Sin(time * 9) * 12, time * 1500, 0);
                    ref Bit arc = ref fx.Add(FxShape.Dot, pos, axe ? new Color(1.2f, 0.7f, 0.3f, 0.3f) : new Color(1, 0.3f, 1.4f, 0.4f), 0.42f, 0.16f);
                    arc.grow = 0.1f;
                    break;
                case "tnt_crossbow":
                    fx.Now(FxShape.Star, pos + back * 0.3f, new Color(3, 1.8f, 0.5f, 1), 0.45f + Mathf.Sin(time * 70) * 0.12f);
                    if (Random.value < dt * 60) fx.Smoke(pos + back * 0.35f, new Color(0.6f, 0.58f, 0.55f, 0.35f), 1, 0.08f, 0.24f, 0.5f, 0.3f);
                    break;
                case "cart":
                    pos.y = Mathf.Abs(Mathf.Sin(time * 26)) * 0.07f;
                    look *= Quaternion.Euler(0, Mathf.Sin(time * 17) * 7, Mathf.Sin(time * 21) * 5);
                    if (Random.value < dt * 25) fx.Sparks(pos + back * 0.4f + Vector3.up * 0.06f, new Color(1, 0.7f, 0.3f), 2, 1.6f, 0.05f, 0.25f);
                    break;
                case "debris":
                    pos.y = 0.8f + Mathf.Abs(Mathf.Sin(s.age * 5)) * 0.35f;
                    look *= Quaternion.Euler(s.age * 540, 0, s.age * 160);
                    if (Random.value < dt * 30) fx.Smoke(pos, new Color(0.62f, 0.58f, 0.52f, 0.4f), 1, 0.15f, 0.35f, 0.5f, 0);
                    break;
                case "spark":
                    pos.y = 0.8f;
                    look = Random.rotationUniform;
                    fx.Now(FxShape.Dot, pos, new Color(0.6f, 0.8f, 2.8f, 0.9f), 0.9f);
                    fx.Lightning(pos, pos + back * 0.8f + Random.insideUnitSphere * 0.3f, new Color(0.7f, 0.85f, 2.6f), 0.07f, 0.08f);
                    break;
                default:
                    fx.Beam(pos + back * Mathf.Min(1.5f, s.age * 14), pos, new Color(1.2f, 1.05f, 0.7f, 0.35f), 0.09f);
                    break;
            }
            s.t.localPosition = pos;
            s.t.localRotation = look;
        }
    }
}
