using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S03. Two blows and a nail gun on a tripod is a turret. Three nails more and the bat is ready too.</summary>
    public sealed class ShotBench : CineShot
    {
        const float Top = 0.915f, Lift = 2.3f, Up = 2.62f;
        // How long the hammer is from the fist to the face, and how far the face is from the handle.
        const float Reach = 0.32f, Face = 0.115f;
        static readonly float[] head = { 0.3f, 0.7f }, nail = { 1.5f, 1.76f, 2.02f };
        static readonly Vector3 stand = new Vector3(-1.68f, Top, 14), grip = new Vector3(-0.56f, Top + 0.07f, 14.17f);

        CineActor hero;
        Transform turret, gun, nailer, hammer, bat, spiked;
        readonly Transform[] nails = new Transform[nail.Length], litter = new Transform[9];

        public override void Defaults()
        {
            code = "S03";
            length = 3.2f;
            stills = new[] { 0, 20, 48, 76 };
            hand = 0.3f;
            aperture = 0.012f;
            keys = new[]
            {
                Cam(0, V(-1.22f, 1.34f, 11.4f), V(-1.32f, 1.4f, 14.3f), 37),
                Cam(1.1f, V(-1.14f, 1.33f, 11.55f), V(-1.28f, 1.38f, 14.3f), 38),
                Cam(1.6f, V(-0.98f, 1.36f, 11.8f), V(-1.1f, 1.28f, 14.3f), 41),
                Cam(2.2f, V(-0.94f, 1.34f, 11.8f), V(-1.08f, 1.28f, 14.3f), 41),
                Cam(2.7f, V(-0.98f, 1.2f, 11.7f), V(-1.08f, 1.4f, 14.3f), 39),
                Cam(3.2f, V(-0.98f, 1.18f, 11.85f), V(-1.08f, 1.42f, 14.3f), 39),
            };
            sunAngles = V(46, 30, 0);
            sunPower = 2.2f;
            ambient = 0.95f;
            hidden = new[] { "Street", "Alley", "Tools", "Fight", "Front" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            turret = s.Make("tower/Nailgun/1", stand, 140);
            turret.localScale *= CineTurret.Size;
            gun = turret.Find("Head");
            gun.gameObject.SetActive(false);
            nailer = s.Make("nailer", stand + V(0, 0.5f, 0.05f), 150);
            nailer.rotation *= Quaternion.Euler(0, 0, 38);
            hammer = s.Make("hammer");
            hero.puppet.Hold(hammer, Puppet.HandR, HeroPose.Fist, Quaternion.Euler(0, 0, 180));
            bat = s.Make("item/bat");
            spiked = s.Make("weapon/spiked_bat");
            foreach (Transform b in new[] { bat, spiked }) b.localScale *= 0.9f;
            spiked.gameObject.SetActive(false);
            for (int i = 0; i < nails.Length; i++)
            {
                nails[i] = s.Make("nail");
                nails[i].localScale *= 0.42f;
            }
            for (int i = 0; i < litter.Length; i++)
            {
                litter[i] = s.Make(i < 3 ? "can" : i == 3 ? "tape" : "foot", V(i < 3 ? 0.02f + i * 0.09f : i == 3 ? -0.05f : Random.Range(-1.25f, -0.2f), Top + (i < 3 ? 0.06f : 0.03f), i < 3 ? 14.2f : 13.75f), Random.value * 360);
                if (i > 3) litter[i].localScale = V(0.35f, 0.35f, 0.35f);
            }
            s.Spot(V(-2.2f, 2.9f, 11.8f), V(-1.1f, 1.2f, 14.6f), new Color(1, 0.9f, 0.74f), 14, 60, 7, false);
            s.Motes(V(-1, 1.7f, 14.5f), V(4, 2, 4), 120, 12);
        }

        /// <summary>1 is the hammer on the mark, 0 is over the shoulder.</summary>
        float Down
        {
            get
            {
                float down = 0;
                foreach (float[] row in new[] { head, nail })
                    foreach (float hit in row) down = Mathf.Max(down, t < hit ? Line(t, hit - 0.07f, hit) : 1 - Ease(t, hit + 0.06f, hit + 0.17f));
                return down;
            }
        }

        protected override void Act()
        {
            float bench = Ease(t, 0.92f, 1.24f), proud = Ease(t, Lift, Up);
            Gun();
            Bat(proud);
            Body(bench, proud);
            foreach (float hit in head) if (At(hit)) Blow(Seam + V(0.1f, 0.04f, -0.06f), hit == head[1]);
            foreach (float hit in nail) if (At(hit)) Blow(Mark(hit), hit == nail[2]);
        }

        /// <summary>Where the nail gun meets the tripod.</summary>
        static Vector3 Seam => stand + V(0, 0.54f, 0.04f);

        static Vector3 Mark(float hit) => grip + V(-0.42f - 0.12f * (hit == nail[0] ? 0 : hit == nail[1] ? 1 : 2), 0.1f, -0.03f);

        void Body(float bench, float proud)
        {
            Puppet p = hero.puppet;
            float down = Down, blow = down * (1 - proud);
            hero.Walk(V(-1.02f, 0, 14.82f), 180 + 10 * (1 - bench), dt);
            p.rate = 34;
            p.Crouch(8 + 6 * blow, 10);
            p.Arms(-50, 0, 12, -50);
            p.Set(Puppet.Spine, 6 + 18 * blow - 12 * proud, 12 * (1 - bench) * (1 - proud), 0);
            p.Set(Puppet.Head, 14 + 4 * blow - 24 * proud, 18 * (1 - bench) + 8 * bench * (1 - proud), 0);

            // The hammer sits in the fist all the time. The arm swings beside the head: from above the shoulder down to the mark.
            Vector3 mark = Vector3.Lerp(Seam + V(0, 0.08f, 0), Mark(t < nail[0] + 0.17f ? nail[0] : t < nail[1] + 0.17f ? nail[1] : nail[2]), bench);
            Vector3 along = Vector3.Slerp(V(-0.62f, 0, -0.78f), V(0.22f, 0, -1), bench).normalized;
            Vector3 up = V(-1.44f, 1.84f, 14.45f), low = mark + Vector3.up * Face - along * Reach, work = Vector3.Lerp(up, low, down);
            hero.Strike(along, blow);
            // At the end both tools are up: the hammer lies on the right shoulder, the bat is on the left.
            Vector3 high = hero.Bone(Puppet.Spine, V(0.36f, 0.06f, 0.26f)), hold = Vector3.Lerp(work, high, proud);
            hero.Grab(false, () => hold);
            p.Set(Puppet.HandR, -20 - 6 * proud, 0, 0);

            // The left hand holds the tripod, then takes the bat.
            Vector3 side = stand + V(0.26f, 0.32f, 0.2f);
            Transform b = t < nail[2] ? bat : spiked;
            hero.Grab(true, () => Vector3.Lerp(side, b.position, Ease(t, 0.86f, 1.14f)));
            if (At(Lift)) s.Sound("hero/swing", 0.8f, 0.9f);
            if (At(Up)) s.Sound("hit/wood", 0.7f, 1.2f);
        }

        void Blow(Vector3 p, bool last)
        {
            s.Smack(p, V(0.2f, 1, 0), t < nail[0] - 0.1f ? last ? 0.5f : 0.3f : last ? 0.3f : 0.12f);
            s.Sound("hit/metal", 1, last ? 1.2f : 1);
            if (last) s.Sound(t < nail[0] - 0.1f ? "tower/build" : "tower/upgrade", 0.8f);
            foreach (Transform l in litter) if (l.position.y < Top + 0.3f) s.Toss(l, V(Random.Range(-0.2f, 0.2f), Random.Range(0.7f, 1.5f), Random.Range(-0.15f, 0.15f)), 260, Top + 0.05f);
        }

        void Gun()
        {
            // The flash of the second blow hides the swap: a small spring, then a look at us.
            float age = t - head[1];
            if (At(head[1]))
            {
                nailer.gameObject.SetActive(false);
                gun.gameObject.SetActive(true);
                s.fx.Glow(Seam, new Color(1, 0.92f, 0.7f, 1), 1.5f, 0.12f);
            }
            if (age < 0) { nailer.position = stand + V(0, 0.5f - 0.03f * Wobble(t - head[0], 30, 12), 0.05f); return; }
            turret.localScale = Vector3.one * (CineTurret.Size * (1 + 0.12f * Wobble(age, 26, 8)));
            gun.localRotation = Quaternion.Euler(0, 26 * Ease(t, 0.95f, 1.2f), 0);
        }

        void Bat(float proud)
        {
            Quaternion flat = Quaternion.Euler(0, -95, 0);
            Vector3 lies = grip + V(0, 0.02f * (Mathf.Abs(Wobble(t - nail[0], 30, 12)) + Mathf.Abs(Wobble(t - nail[1], 30, 12))), 0);
            for (int i = 0; i < nails.Length; i++)
            {
                // They stand in the wood and wait. Every blow drives one.
                nails[i].gameObject.SetActive(t < nail[2]);
                nails[i].SetPositionAndRotation(Mark(nail[i]) + V(0, 0.085f - 0.085f * Line(t, nail[i] - 0.01f, nail[i] + 0.02f), 0), Quaternion.Euler(90 + (i - 1) * 7, 0, 0));
            }
            bat.gameObject.SetActive(t < nail[2]);
            spiked.gameObject.SetActive(t >= nail[2]);
            if (At(nail[2])) s.fx.Glow(Mark(nail[1]), new Color(1, 0.92f, 0.7f, 1), 0.7f, 0.08f);
            bat.SetPositionAndRotation(lies, flat);
            // Up in an arc and on the shoulder, the hand never lets it go.
            Vector3 high = hero.Bone(Puppet.Spine, V(-0.34f, 0.02f, 0.36f));
            Quaternion rest = Quaternion.LookRotation(V(0.34f, 0.92f, 0.12f), Vector3.back);
            float over = 10 * Wobble(t - Up, 17, 7);
            spiked.SetPositionAndRotation(Vector3.Lerp(grip, high, proud) + V(0, 0, -0.12f * Hump(t, Lift, Lift + 0.16f, Up)), Quaternion.Slerp(flat, rest, proud) * Quaternion.Euler(over, 0, 0));
        }
    }
}
