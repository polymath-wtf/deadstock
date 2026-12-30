using System.Collections.Generic;
using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S05. Over the shoulder of the turret: the doors fall, walkers pour in and the turret takes them one by one, but there are more and more.</summary>
    public sealed class ShotBreach : CineShot
    {
        const float Burst = 0.46f, First = 0.7f, Pause = 0.14f, Rate = 0.08f;
        const int All = 19;

        sealed class Guest { public CineActor a; public float start, dies; public Vector4[] way; }

        CineTurret turret;
        Transform left, right;
        readonly List<Guest> guests = new List<Guest>();

        public override void Defaults()
        {
            code = "S05";
            length = 3;
            stills = new[] { 0, 14, 71 };
            hand = 0.55f;
            aperture = 0.008f;
            keys = new[]
            {
                Cam(0, V(1.95f, 1.75f, 11.7f), V(1.4f, 1.42f, 5), 38, 7),
                Cam(1.6f, V(1.92f, 1.73f, 11.6f), V(1.38f, 1.4f, 5), 38, 6),
                Cam(3, V(1.88f, 1.66f, 11.5f), V(1.15f, 1.32f, 5), 40, 5),
            };
            sunAngles = V(24, 12, 0);
            sunPower = 3.2f;
            ambient = 0.62f;
            lampPower = 0.35f;
            hidden = new[] { "Alley", "Long", "Bench", "Middle", "Fight", "Back" };
        }

        protected override void Setup()
        {
            turret = new CineTurret(s);
            Transform shelf = s.Find("gondola");
            shelf.SetParent(s.root, true);
            Transform book = s.Make("diploma");
            book.SetPositionAndRotation(ShotDiploma.Under, ShotDiploma.UnderTurn);
            book.localScale = V(1, 1.7f, 1);
            left = s.Find("door_l");
            right = s.Find("door_r");
            guests.Clear();
            // Rows at the glass, three in each. The last of them still climb over the heap when the shot ends.
            float[] lanes = { -0.55f, 0.6f, 0, -0.85f, 0.5f, -0.2f, 0.9f, -0.5f, 0.3f };
            for (int i = 0; i < All; i++)
            {
                int row = Mathf.Min(i / 3, 4);
                float dies = First + Pause * i;
                Add(20 + i, row, Mathf.Max(0.2f + 0.1f * row + 0.04f * (i % 3), dies - 0.6f - 0.17f * row - 0.02f * i), dies, lanes[i % lanes.Length]);
            }
            s.Spot(V(2.6f, 3.7f, 9), V(0.2f, 0.9f, 2.5f), new Color(1, 0.86f, 0.68f), 40, 62, 13, false);
            s.Motes(V(0.5f, 1.8f, 5), V(6, 3, 8), 260, 14);
        }

        void Add(int seed, int row, float start, float dies, float lane)
        {
            float wait = -0.42f - 0.62f * row, end = start + (8 - wait) / (row == 0 ? 4 : 5.2f);
            guests.Add(new Guest { a = s.Zombie("Walking", seed), start = start, dies = dies, way = new[] { K(start, lane, wait), K(start + 0.28f, lane * 0.92f, wait + 0.85f), K(end, lane * 1.7f, 8) } });
        }

        protected override void Act()
        {
            Doors();
            foreach (Guest g in guests) Walker(g);
            Turret();
            // Beams of the sun over the heads.
            for (int i = 0; i < 4; i++)
            {
                Vector3 top = V(-1.2f + i * 0.8f, 2.6f, 0.1f);
                float open = Ease(t, Burst, Burst + 0.2f);
                s.fx.Beam(top, top + V(0.9f, -2.3f, 5), new Color(1, 0.88f, 0.62f, 0.035f + 0.03f * open), 0.7f, true);
            }
        }

        void Doors()
        {
            foreach (float knock in new[] { -0.3f, 0.02f, 0.26f })
            {
                if (!At(knock)) continue;
                s.trauma = 0.3f;
                s.Sound("slam", 0.8f);
                s.fx.Shards(V(Random.Range(-0.8f, 0.8f), 1.5f, 0.05f), new Color(0.8f, 0.95f, 1, 0.8f), 5, 1.5f, V(0, 0, 2), 0.05f);
            }
            if (t < Burst)
            {
                float push = Mathf.Max(Wobble(t + 0.3f, 34, 9), Wobble(t - 0.02f, 34, 9), Wobble(t - 0.26f, 34, 7)) * 9 + 6 * Ease(t, 0.3f, Burst);
                left.localRotation = Quaternion.Euler(0, -push, 0);
                right.localRotation = Quaternion.Euler(0, 180 + push, 0);
            }
            if (!At(Burst)) return;
            s.trauma = 0.8f;
            s.Sound("crash");
            s.Sound("zombie/roar", 0.8f);
            s.Toss(left, V(-0.7f, 2.6f, 6.4f), 330, 0.05f, Quaternion.Euler(88, 24, 0));
            s.Toss(right, V(0.9f, 3.1f, 5.6f), 290, 0.05f, Quaternion.Euler(88, 150, 0));
            for (int i = 0; i < 5; i++) s.fx.Shards(V(-1.1f + i * 0.55f, 1.5f, 0.2f), new Color(0.82f, 0.96f, 1, 0.95f), 14, 4.5f, V(0, 1.4f, 5.5f), 0.12f);
            s.fx.Smoke(V(0, 0.5f, 0.6f), new Color(0.95f, 0.85f, 0.7f, 0.5f), 16, 1.3f, 0.9f, 1.1f, 0.6f);
            s.fx.Glow(V(0, 1.5f, 0), new Color(1, 0.9f, 0.7f, 0.8f), 5, 0.2f);
        }

        void Walker(Guest g)
        {
            Vector3 at = Path(Mathf.Max(t, g.start), g.way);
            if (t < Burst + 0.05f) at.z = Mathf.Min(at.z, -0.32f);
            if (At(g.dies))
            {
                Vector3 chest = g.a.Bone(Puppet.Spine, V(0, 0.2f, 0.15f));
                s.Smack(chest, V(0, 0.3f, -1), 0.7f);
                s.Sound("hit/flesh", 0.8f);
                s.Sound("zombie/die", 0.6f);
                g.a.Hit();
                g.a.Throw(V(Random.Range(-1.2f, 1.2f), 2.2f, -1.1f), true, 620);
            }
            g.a.Walk(at, 0, dt);
            if (g.a.Thrown) return;
            Puppet p = g.a.puppet;
            float knock = t < Burst ? Mathf.Sin(t * 15 + g.way[0].x * 9) : 0;
            // Palms on the glass, then a crowd in the doorway.
            p.Arms(t < Burst ? -112 + knock * 16 : -92 + 9 * Mathf.Sin(t * 7 + g.start * 9), 4, 9, -20);
            p.Set(Puppet.Spine, t < Burst ? 8 : 20, 8 * Mathf.Sin(t * 5 + g.start * 7));
        }

        void Turret()
        {
            Vector3 aim = V(0, 1.3f, 0);
            foreach (Guest g in guests) if (t < g.dies + 0.06f) { aim = g.a.Bone(Puppet.Spine, V(0, 0.15f, 0)); break; }
            turret.Stand(ShotDiploma.Place, 0, 0.35f * Wobble(t, 40, 0.2f));
            turret.Look(aim, dt, 34);
            turret.Step(dt);
            // It does not stop: two nails for everyone.
            if (t < First - 0.16f || t > First + Pause * All || !Every(Rate)) return;
            Vector3 hit = aim + Random.insideUnitSphere * 0.14f;
            turret.Fire(hit);
            s.fx.Sparks(hit, new Color(1, 0.85f, 0.5f), 4, 3, 0.035f, 0.25f, V(0, 1, -1.5f));
        }
    }
}
