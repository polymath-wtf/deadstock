using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TD.Presentation
{
    /// <summary>How a body walks. Angles are in degrees.</summary>
    public struct Gait
    {
        /// <summary>Forward tilt of the back, still and at full run.</summary>
        public float lean, runLean;
        /// <summary>Raised arms (negative is forward), arms to the sides, swing of the arms.</summary>
        public float armX, armZ, swing;
        public float elbow, knee, step, bob, sway, head;
        /// <summary>One leg drags behind: 0 is healthy.</summary>
        public float limp;
        /// <summary>Random shaking of the head and the hands.</summary>
        public float twitch;

        public static Gait Hero => new Gait { lean = 3, runLean = 13, armX = -8, armZ = 9, swing = 42, elbow = -48, knee = 85, step = 46, bob = 0.03f, sway = 2 };
        public static Gait Walker => new Gait { lean = 5, runLean = 11, armX = -50, armZ = 4, swing = 14, elbow = -18, knee = 34, step = 34, bob = 0.02f, sway = 7, head = -8, limp = 0.45f, twitch = 2 };
        public static Gait Runner => new Gait { lean = 26, runLean = 40, armX = 14, armZ = 14, swing = 62, elbow = -40, knee = 100, step = 54, bob = 0.05f, sway = 3, head = -26, twitch = 3 };
        public static Gait Tank => new Gait { lean = 20, runLean = 24, armX = -14, armZ = 22, swing = 26, elbow = -24, knee = 42, step = 34, bob = 0.05f, sway = 9, head = -14 };
        public static Gait Special => new Gait { lean = 9, runLean = 14, armX = -40, armZ = 12, swing = 10, elbow = -70, knee = 40, step = 36, bob = 0.02f, sway = 4, head = 4, twitch = 9 };
        public static Gait Boss => new Gait { lean = 9, runLean = 13, armX = -10, armZ = 18, swing = 24, elbow = -32, knee = 46, step = 34, bob = 0.06f, sway = 6, head = -4 };
    }

    /// <summary>How a figure looks through a wall or a shelf.</summary>
    public enum Behind : byte { Hidden, Hero, Horde }

    /// <summary>
    /// Moves the skeleton of 15 bones without any clips. Every frame the owner asks for a walk, puts actions over it,
    /// and the bones run after these goals. Feet are always put on the floor.
    /// </summary>
    public sealed class Puppet
    {
        public const int Hips = 0, Spine = 1, Head = 2, ArmL = 3, ForeL = 4, HandL = 5, ArmR = 6, ForeR = 7, HandR = 8, LegL = 9, ShinL = 10, FootL = 11, LegR = 12, ShinR = 13, FootR = 14;
        static readonly string[] names = { "Hips", "Spine", "Head", "ArmL", "ForeL", "HandL", "ArmR", "ForeR", "HandR", "LegL", "ShinL", "FootL", "LegR", "ShinR", "FootR" };
        static readonly int flashId = Shader.PropertyToID("_Flash"), dissolveId = Shader.PropertyToID("_Dissolve"), tintId = Shader.PropertyToID("_Tint");

        static readonly Material[] figures = new Material[3];

        public readonly Transform root;
        public readonly Transform[] bones = new Transform[names.Length];
        readonly Quaternion[] goal = new Quaternion[names.Length];
        readonly List<Renderer> renderers = new List<Renderer>();
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        readonly float ankle, leg;
        readonly Gait gait;
        float phase, moving, hipYaw, seed;
        readonly Behind behind;
        bool painted;

        /// <summary>How fast the bones follow their goals. An action sets it higher for one frame.</summary>
        public float rate;
        /// <summary>Added to the height of the hips.</summary>
        public float lift;
        /// <summary>Legs are placed by the owner, not by the floor.</summary>
        public bool floating;
        /// <summary>Wheels under the boots: how much lower than the boot they reach.</summary>
        public float sole;
        /// <summary>How far worn things stick out behind the back.</summary>
        public float pack;

        public Puppet(Transform model, Gait gait, int seed, Behind behind = Behind.Hidden)
        {
            this.behind = behind;
            root = model;
            this.gait = gait;
            this.seed = seed * 1.37f;
            phase = seed;
            foreach (Transform t in model.GetComponentsInChildren<Transform>())
            {
                int i = System.Array.IndexOf(names, t.name);
                if (i >= 0 && bones[i] == null) bones[i] = t;
            }
            leg = bones[ShinL].localPosition.magnitude + bones[FootL].localPosition.magnitude;
            ankle = bones[Hips].localPosition.y - leg;
            Refresh();
        }

        /// <summary>Call after the clothes change.</summary>
        public void Refresh()
        {
            renderers.Clear();
            root.GetComponentsInChildren(true, renderers);
            foreach (Renderer r in renderers) if (r.sharedMaterial != null && r.sharedMaterial.shader.name == "TD/World") r.sharedMaterial = Figure(r.sharedMaterial, behind);
        }

        /// <summary>The world material with the light for characters. One for each kind, so they are still drawn in batches.</summary>
        static Material Figure(Material world, Behind behind)
        {
            int i = (int)behind;
            if (figures[i] == null)
            {
                figures[i] = new Material(world) { name = "Figure", renderQueue = (int)RenderQueue.Geometry + 400 };
                figures[i].SetFloat("_Figure", 1);
                figures[i].SetFloat("_Mask", 1);
                figures[i].SetColor("_Behind", behind == Behind.Hero ? new Color(0.1f, 0.55f, 0.95f, 0.8f) : new Color(0.95f, 0.22f, 0.16f, 0.45f));
                figures[i].SetShaderPassEnabled("SRPDefaultUnlit", behind != Behind.Hidden);
            }
            return figures[i];
        }

        /// <summary>Puts on clothes: every part goes to the bone of the same name.</summary>
        public List<GameObject> Wear(ModelLibrary library, string id)
        {
            var worn = new List<GameObject>();
            GameObject prefab = library.Find(id);
            if (prefab == null) return worn;
            Transform suit = Object.Instantiate(prefab).transform;
            while (suit.childCount > 0)
            {
                Transform part = suit.GetChild(0);
                int bone = System.Array.IndexOf(names, part.name);
                part.SetParent(bones[Mathf.Max(0, bone)], false);
                part.name = id;
                if (bone == FootL) sole = Mathf.Max(0, Reach(part, Vector3.down) - ankle);
                if (bone <= Spine) pack = Mathf.Max(pack, Reach(part, Vector3.back));
                worn.Add(part.gameObject);
            }
            Object.Destroy(suit.gameObject);
            Refresh();
            return worn;
        }

        /// <summary>How far a worn thing reaches from its bone.</summary>
        static float Reach(Transform part, Vector3 way)
        {
            float far = 0;
            foreach (MeshFilter f in part.GetComponentsInChildren<MeshFilter>())
            {
                Bounds b = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
                    far = Mathf.Max(far, Vector3.Dot(way, part.parent.InverseTransformPoint(f.transform.TransformPoint(b.center + corner))));
                }
            }
            return far;
        }

        /// <summary>Puts a thing into a hand or on the back.</summary>
        public void Hold(Transform thing, int bone, Vector3 at, Quaternion turn)
        {
            thing.SetParent(bones[bone], false);
            thing.localPosition = at;
            thing.localRotation = turn;
        }

        // ---- Goals

        public void Set(int bone, float x, float y = 0, float z = 0, float weight = 1)
        {
            Quaternion q = Quaternion.Euler(x, y, z);
            goal[bone] = weight >= 1 ? q : Quaternion.Slerp(goal[bone], q, weight);
        }

        public void Turn(int bone, float x, float y = 0, float z = 0) => goal[bone] = Quaternion.Euler(x, y, z) * goal[bone];

        /// <summary>Both arms, mirrored. Out moves them to the sides, yaw closes them in front.</summary>
        public void Arms(float x, float yaw, float outside, float elbow, float weight = 1)
        {
            Set(ArmL, x, yaw, -outside, weight);
            Set(ArmR, x, -yaw, outside, weight);
            Set(ForeL, elbow, 0, 0, weight);
            Set(ForeR, elbow, 0, 0, weight);
        }

        /// <summary>
        /// Stand or walk. Velocity is relative to the direction of the look: y is forward, x is to the right.
        /// The hips turn to the way of the legs, the back turns the chest to the target again.
        /// </summary>
        public void Walk(Vector2 velocity, float dt, float time)
        {
            rate = 16;
            lift = 0;
            floating = false;
            float speed = velocity.magnitude;
            moving = Mathf.MoveTowards(moving, Mathf.Clamp01(speed / 1.1f), dt * 7);
            float run = Mathf.Clamp01(speed / 4.5f), way = 1, yaw = 0;
            if (speed > 0.2f)
            {
                yaw = Mathf.Atan2(velocity.x, velocity.y) * Mathf.Rad2Deg;
                if (Mathf.Abs(yaw) > 100) { yaw -= Mathf.Sign(yaw) * 180; way = -1; }
            }
            hipYaw = Mathf.LerpAngle(hipYaw, yaw, 1 - Mathf.Exp(-12 * dt));

            float a = gait.step * Mathf.Lerp(0.6f, 1.1f, run);
            phase += dt * way * speed * Mathf.PI * 0.5f / Mathf.Max(0.05f, a * Mathf.Deg2Rad * leg);
            float s = Mathf.Sin(phase), c = Mathf.Cos(phase), k = moving;
            float breath = Mathf.Sin(time * 2.2f + seed);
            float shake = gait.twitch > 0 ? (Mathf.PerlinNoise(time * 7, seed) - 0.5f) * 2 * gait.twitch : 0;
            float jerk = gait.twitch > 5 && Mathf.PerlinNoise(time * 2.3f, seed + 9) > 0.66f ? 14 : 0;

            float lean = Mathf.Lerp(gait.lean, gait.runLean, run * k) * (way < 0 ? 0.3f : 1);
            Set(Hips, 0, hipYaw + s * 5 * k, s * gait.sway * 0.4f * k);
            Set(Spine, lean + breath * 1.5f, -hipYaw - s * 9 * k, -s * gait.sway * k + shake * 0.4f);
            Set(Head, gait.head - lean * 0.55f + breath + shake, shake * 1.4f + jerk, gait.limp * 14 + shake);

            float healthy = 1 - gait.limp;
            Leg(LegL, -a * s * k, gait.knee * Mathf.Max(0, c) * k * Mathf.Lerp(0.6f, 1, run) + 4);
            Leg(LegR, a * s * k * healthy, gait.knee * Mathf.Max(0, -c) * k * healthy * Mathf.Lerp(0.6f, 1, run) + 4);
            lift += Mathf.Abs(c) * gait.bob * k * (0.5f + run);

            float swing = gait.swing * k * Mathf.Lerp(0.55f, 1, run);
            Set(ArmL, gait.armX + swing * s + breath * 2, 0, -gait.armZ - shake);
            Set(ArmR, gait.armX - swing * s - breath * 2 + jerk, 0, gait.armZ + shake);
            Set(ForeL, gait.elbow * Mathf.Lerp(0.6f, 1.2f, run * k) - Mathf.Max(0, -s) * swing * 0.3f + shake);
            Set(ForeR, gait.elbow * Mathf.Lerp(0.6f, 1.2f, run * k) - Mathf.Max(0, s) * swing * 0.3f - shake);
            Set(HandL, 0);
            Set(HandR, 0);
        }

        /// <summary>A leg by its hip angle and the bend of the knee. The foot stays level.</summary>
        public void Leg(int bone, float x, float knee, float side = 0)
        {
            Set(bone, x, 0, side);
            Set(bone + 1, knee);
            Set(bone + 2, Mathf.Clamp(-(x + knee) * 0.75f, -35, 35));
        }

        /// <summary>Knees bent by the same angle. Deep is about 70.</summary>
        public void Crouch(float deep, float wide = 6)
        {
            Leg(LegL, -deep, deep * 1.8f, -wide);
            Leg(LegR, -deep, deep * 1.8f, wide);
        }

        /// <summary>One foot in front, the other behind: the stance of a blow.</summary>
        public void Lunge(float deep, float weight = 1)
        {
            Quaternion[] old = { goal[LegL], goal[ShinL], goal[LegR], goal[ShinR] };
            Leg(LegL, -deep, deep * 1.3f, -5);
            Leg(LegR, deep * 0.7f, deep * 0.5f, 5);
            if (weight >= 1) return;
            goal[LegL] = Quaternion.Slerp(old[0], goal[LegL], weight);
            goal[ShinL] = Quaternion.Slerp(old[1], goal[ShinL], weight);
            goal[LegR] = Quaternion.Slerp(old[2], goal[LegR], weight);
            goal[ShinR] = Quaternion.Slerp(old[3], goal[ShinR], weight);
        }

        // ---- Frame

        public void Apply(float dt)
        {
            float k = dt <= 0 ? 0 : 1 - Mathf.Exp(-rate * dt);
            for (int i = 0; i < bones.Length; i++) bones[i].localRotation = Quaternion.Slerp(bones[i].localRotation, goal[i], k);
            Vector3 p = bones[Hips].localPosition;
            float y = floating ? ankle + leg + lift : ankle + sole - Mathf.Min(FootHeight(LegL), FootHeight(LegR)) + lift;
            p.y = floating ? Mathf.Lerp(p.y, y, k) : y;
            bones[Hips].localPosition = p;
        }

        /// <summary>The lowest point of the sole, toes and heel included. Equals the ankle when the foot is level.</summary>
        float FootHeight(int l)
        {
            Quaternion q = bones[Hips].localRotation;
            float y = 0;
            for (int i = l; i < l + 3; i++) { y += (q * bones[i].localPosition).y; q *= bones[i].localRotation; }
            float tilt = (q * Vector3.forward).y;
            return y + (ankle + sole) * (1 - (q * Vector3.up).y) + ankle * Mathf.Min(tilt * 2.6f, -tilt * 1.2f);
        }

        public Vector3 Point(int bone, Vector3 local = default) => bones[bone].TransformPoint(local);

        // ---- Paint

        /// <summary>Alpha of the flash is its strength. Costs nothing while there is no flash.</summary>
        public void Paint(Color flash, float dissolve = 0, float dark = 1)
        {
            bool on = flash.a > 0.01f || dissolve > 0 || dark < 1;
            if (!on && !painted) return;
            painted = on;
            if (on)
            {
                block.SetColor(flashId, flash);
                block.SetFloat(dissolveId, dissolve);
                block.SetColor(tintId, new Color(dark, dark, dark, 1));
            }
            foreach (Renderer r in renderers) if (r != null) r.SetPropertyBlock(on ? block : null);
        }
    }
}
