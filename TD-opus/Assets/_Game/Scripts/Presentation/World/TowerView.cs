using TD.Entities;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>A tower: the model of its level, a head that turns, light that dies with the power.</summary>
    public sealed class TowerView
    {
        static readonly int tintId = Shader.PropertyToID("_Tint"), glowId = Shader.PropertyToID("_Glow"), flashId = Shader.PropertyToID("_Flash");

        readonly ModelLibrary library;
        readonly EffectsView fx;
        readonly Transform root;
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        Transform model, head;
        Renderer[] renderers;
        Vector3 headAt;
        int shownLevel;
        float builtAt = -10, firedAt = -10, hurtAt = -10, learnedAt = -10, lastHp, lastXp;
        bool painted;
        public readonly TowerState t;
        /// <summary>Height of the floor under the tower.</summary>
        public float Ground { get; }
        public Vector3 Muzzle => head != null ? head.TransformPoint(new Vector3(0, 0.05f, 0.5f)) : root.position + Vector3.up * 0.6f;
        public Vector3 Top => root.position + Vector3.up * 1.15f;

        public static Color ColorOf(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Nailgun: return new Color(0.95f, 0.45f, 0.25f);
                case TowerKind.Tesla: return new Color(0.5f, 0.6f, 1);
                case TowerKind.Spikes: return new Color(0.95f, 0.7f, 0.3f);
                default: return new Color(0.55f, 0.9f, 1);
            }
        }

        public TowerView(TowerState state, ModelLibrary modelLibrary, EffectsView effects, Transform parent)
        {
            t = state;
            library = modelLibrary;
            fx = effects;
            lastHp = t.hp;
            Ground = t.onPillar ? StoreView.PillarHeight : t.OnShelf ? StoreView.ShelfHeight : 0;
            root = BlockFactory.Group(parent, "Tower " + t.def.kind);
            root.localPosition = BlockFactory.At(t.pos, Ground);
        }

        public void Fire(float time) => firedAt = time;

        void Build(float time)
        {
            if (model != null) Object.Destroy(model.gameObject);
            shownLevel = t.level;
            builtAt = time;
            model = library.Make($"tower/{t.def.kind}/{t.level}", root);
            head = model.Find("Head");
            if (head != null) headAt = head.localPosition;
            renderers = model.GetComponentsInChildren<Renderer>();
            painted = false;
        }

        public void Render(float time, float dt, Vector3? hijacker)
        {
            if (shownLevel != t.level) Build(time);
            if (t.hp < lastHp - 0.01f && !t.Flat)
            {
                if (time - hurtAt > 0.12f) Struck(Mathf.Clamp01((lastHp - t.hp) / 25));
                hurtAt = time;
            }
            lastHp = t.hp;
            if (t.xp > lastXp + 0.01f) learnedAt = time;
            lastXp = t.xp;

            // A new tower pops out of the floor.
            float age = Mathf.Clamp01((time - builtAt) / 0.35f), pop = 1 + Mathf.Sin(age * Mathf.PI) * 0.18f;
            model.localScale = new Vector3(2 - pop, pop, 2 - pop) * Mathf.Lerp(0.4f, 1, age);
            float shake = Mathf.Clamp01(1 - (time - hurtAt) / 0.18f);
            model.localPosition = new Vector3(Mathf.Sin(time * 80), 0, Mathf.Cos(time * 71)) * (shake * 0.05f);
            Head(time, dt);

            bool broken = !t.powered;
            bool special = broken || t.Hijacked || shake > 0;
            if (special || painted)
            {
                block.SetColor(tintId, broken ? new Color(0.42f, 0.44f, 0.5f, 1) : Color.white);
                block.SetFloat(glowId, broken ? 0 : 2.6f);
                block.SetColor(flashId, t.Hijacked ? new Color(1.5f, 0.1f, 0.08f, 0.25f + Mathf.Sin(time * 14) * 0.12f) : new Color(1.3f, 1.2f, 1.1f, shake > 0.7f ? 1 : 0));
                foreach (Renderer r in renderers) r.SetPropertyBlock(special ? block : null);
                painted = special;
            }

            if (t.Flat)
            {
                if (t.hp < t.maxHp * 0.999f) fx.Bar(root.position + new Vector3(0, 0.25f, -0.4f), 0.7f, t.hp / t.maxHp, new Color(0.4f, 0.75f, 1), 0.07f);
                return;
            }
            Vector3 lamp = root.position + new Vector3(0.34f, 0.3f, -0.42f);
            if (broken)
            {
                if (Random.value < dt * 3) fx.Sparks(root.position + Vector3.up * 0.7f, new Color(0.6f, 0.75f, 1.5f), 3, 1.6f, 0.05f);
                if (Mathf.Repeat(time, 0.8f) < 0.4f) fx.Now(FxShape.Star, Top, new Color(1.5f, 0.35f, 0.2f, 0.9f), 0.4f);
            }
            else fx.Now(FxShape.Dot, lamp, t.Hijacked ? new Color(2, 0.2f, 0.15f, 1) : new Color(0.3f, 1.6f, 0.5f, 0.9f), 0.24f);
            if (t.hp < t.maxHp * 0.45f && Random.value < dt * 5) fx.Smoke(root.position + Vector3.up * 0.8f, new Color(0.12f, 0.12f, 0.14f, 0.55f), 1, 0.2f, 0.5f, 1.1f, 1.3f);
            if (t.hp < t.maxHp * 0.999f) fx.Bar(root.position + new Vector3(0, 1.5f, 0), 0.85f, t.hp / t.maxHp, new Color(0.4f, 0.75f, 1));
            if (time - learnedAt < 1.5f && !t.MaxLevel) fx.Bar(root.position + new Vector3(0, 1.35f, 0), 0.85f, t.xp / t.XpNeeded, new Color(1, 0.8f, 0.25f), 0.06f);
            if (hijacker.HasValue) Cable(hijacker.Value, root.position + Vector3.up * 0.5f, time);
        }

        // Red says at once that it is ours that suffers.
        void Struck(float power)
        {
            Vector3 p = root.position + new Vector3(Random.Range(-0.25f, 0.25f), 0.75f, -0.2f);
            fx.Burst(p, new Color(1.4f, 0.16f, 0.12f), 0.9f + power * 0.7f, 0.17f);
            fx.Spikes(p, new Color(1.5f, 0.5f, 0.2f), 3 + Mathf.RoundToInt(power * 3), 0.35f, 1.1f + power * 0.6f, default, 180, 0.08f);
            fx.Shards(p, new Color(0.6f, 0.62f, 0.7f), 3, 3.5f);
        }

        void Head(float time, float dt)
        {
            if (head == null) return;
            float kick = Mathf.Clamp01(1 - (time - firedAt) / 0.14f);
            Quaternion look = BlockFactory.Look(t.lookDir);
            switch (t.def.kind)
            {
                case TowerKind.Nailgun:
                    if (!t.powered) look *= Quaternion.Euler(22, 0, 0);
                    else if (time - firedAt > 1.6f) look *= Quaternion.Euler(0, Mathf.Sin(time * 0.8f + t.id) * 32, 0);
                    head.localRotation = Quaternion.Slerp(head.localRotation, look, 1 - Mathf.Exp(-(kick > 0.9f ? 60 : 9) * dt));
                    head.localPosition = headAt - head.localRotation * Vector3.forward * (kick * 0.13f);
                    break;
                case TowerKind.Tesla:
                    head.localRotation = Quaternion.Slerp(head.localRotation, look, 1 - Mathf.Exp(-5 * dt));
                    head.localScale = Vector3.one * (1 + kick * 0.12f);
                    if (t.powered && Random.value < dt * 2.5f)
                        fx.Lightning(root.position + Vector3.up * 1, root.position + new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.3f, 1.3f), Random.Range(-0.4f, 0.4f)), new Color(0.6f, 0.75f, 2.2f, 0.8f), 0.05f, 0.1f);
                    break;
                case TowerKind.Spikes:
                    // Low blades that jump out when somebody steps on them.
                    float bite = Mathf.Clamp01(1 - (time - firedAt) / 0.35f);
                    head.localPosition = headAt + Vector3.up * (Mathf.Sqrt(bite) * 0.26f);
                    break;
                default:
                    head.localScale = Vector3.one * (1 + kick * 0.1f);
                    if (t.powered && Random.value < dt * 5)
                    {
                        ref Bit b = ref fx.Add(FxShape.Smoke, root.position + new Vector3(Random.Range(-0.3f, 0.3f), 0.75f, Random.Range(-0.3f, 0.3f)), new Color(0.75f, 0.95f, 1, 0.3f), 0.35f, 1.1f, false);
                        b.vel = new Vector3(Random.Range(-0.5f, 0.5f), 0.1f, Random.Range(-0.5f, 0.5f));
                        b.gravity = 0.35f;
                        b.grow = 0.9f;
                        b.fadeIn = 0.25f;
                    }
                    break;
            }
        }

        void Cable(Vector3 a, Vector3 b, float time)
        {
            const int n = 9;
            Vector3 side = Vector3.Cross(b - a, Vector3.up).normalized, last = a;
            for (int i = 1; i <= n; i++)
            {
                float k = (float)i / n, slack = Mathf.Sin(k * Mathf.PI);
                Vector3 p = Vector3.Lerp(a, b, k) - Vector3.up * (slack * 0.3f) + side * (Mathf.Sin(k * 14 - time * 18) * 0.07f * slack);
                fx.Beam(last, p, new Color(2.2f, 0.25f, 0.2f, 0.9f), 0.13f);
                last = p;
            }
            float run = Mathf.Repeat(time * 1.8f, 1);
            fx.Now(FxShape.Dot, Vector3.Lerp(a, b, run) - Vector3.up * (Mathf.Sin(run * Mathf.PI) * 0.3f), new Color(2.5f, 1.2f, 0.8f, 1), 0.3f);
        }

        public void Destroy() => Object.Destroy(root.gameObject);
    }
}
