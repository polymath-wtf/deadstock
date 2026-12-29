using UnityEngine;
using static TD.Presentation.Cinematic.Cine;
using Random = UnityEngine.Random;

namespace TD.Presentation.Cinematic
{
    /// <summary>S03. Two blows make a turret, one more makes a bat with nails. Every flash hides a swap.</summary>
    public sealed class ShotBench : CineShot
    {
        const float Top = 0.915f, First = 0.3f, Second = 0.7f, Third = 1.3f, Caught = 1.76f;

        CineActor hero;
        Transform turret, head, nailer, hammer, bat, spiked;
        Transform[] litter;

        public override void Defaults()
        {
            code = "S03";
            length = 2.5f;
            stills = new[] { 0, 31, 59 };
            hand = 0.3f;
            aperture = 0.012f;
            keys = new[]
            {
                Cam(0, V(-0.95f, 1.22f, 11.35f), V(-1.02f, 1.3f, 14.4f), 40),
                Cam(1.3f, V(-0.9f, 1.28f, 11.65f), V(-0.98f, 1.3f, 14.4f), 40),
                Cam(1.8f, V(-0.88f, 1.16f, 11.75f), V(-1, 1.38f, 14.4f), 40),
                Cam(2.5f, V(-0.86f, 1.12f, 11.95f), V(-1, 1.42f, 14.4f), 40),
            };
            sunAngles = V(46, 30, 0);
            sunPower = 2.2f;
            ambient = 0.95f;
            hidden = new[] { "Street", "Alley", "Tools", "Fight", "Front" };
        }

        protected override void Setup()
        {
            hero = s.Actor("hero", Gait.Hero, 1);
            turret = s.Make("tower/Nailgun/1", V(-1.68f, Top, 14), 140);
            turret.localScale *= CineTurret.Size;
            head = turret.Find("Head");
            head.gameObject.SetActive(false);
            nailer = s.Make("nailer", V(-1.68f, Top + 0.5f, 14.05f), 150);
            nailer.rotation *= Quaternion.Euler(0, 0, 38);
            hammer = s.Make("hammer");
            HeroPose.InHand(hero, hammer);
            bat = s.Make("item/bat");
            spiked = s.Make("weapon/spiked_bat");
            spiked.gameObject.SetActive(false);
            litter = new Transform[9];
            for (int i = 0; i < litter.Length; i++)
            {
                litter[i] = s.Make(i < 3 ? "can" : i == 3 ? "tape" : "foot", V(i < 3 ? 0.02f + i * 0.09f : i == 3 ? -0.05f : Random.Range(-1.2f, -0.1f), Top + (i < 3 ? 0.06f : 0.03f), i < 3 ? 14.2f : 13.75f), Random.value * 360);
                if (i > 3) litter[i].localScale = V(0.35f, 0.35f, 0.35f);
            }
            s.Spot(V(-2.2f, 2.9f, 11.8f), V(-1, 1.2f, 14.6f), new Color(1, 0.9f, 0.74f), 14, 60, 7, false);
            s.Motes(V(-1, 1.7f, 14.5f), V(4, 2, 4), 120, 12);
        }

        protected override void Act()
        {
            Puppet p = hero.puppet;
            hero.Walk(V(-1.02f, 0, 14.82f), 180 + 10 * Hump(t, -0.4f, 0.5f, 1), dt);
            float proud = Ease(t, 1.6f, 1.85f);
            p.rate = 30;
            p.Crouch(8, 10);
            p.Arms(-50, 0, 12, -50);

            // Blows: up slowly, down in a blink.
            float down = 0;
            Vector3 mark = V(-1.5f, 1.5f, 14.05f);
            foreach (float hit in new[] { First, Second, Third })
            {
                down = Mathf.Max(down, t < hit ? Line(t, hit - 0.06f, hit) : 1 - Ease(t, hit + 0.08f, hit + 0.22f));
                if (At(hit)) Blow(hit);
            }
            mark = Vector3.Lerp(mark, V(-0.86f, 1.02f, 14), Ease(t, 0.88f, 1.08f));
            float turn = Ease(t, 0.85f, 1.08f);
            p.Set(Puppet.Spine, 6 + 20 * down - 14 * proud, Mathf.Lerp(12, -10, turn) * (1 - proud), 0);
            p.Set(Puppet.Head, 14 + 4 * down - 26 * proud, Mathf.Lerp(20, -16, turn) * (1 - proud) + 12 * Ease(t, 2, 2.2f), 0);

            Vector3 up = V(Mathf.Min(mark.x + 0.05f, -1.36f), 1.86f, 14.45f), low = mark + V(-0.02f, 0.1f, 0.3f), work = Vector3.Lerp(up, low, down);
            Vector3 shoulder = hero.Bone(Puppet.Spine, V(0.3f, 0.2f, 0.26f)), fly = V(-1.24f, 1.55f, 14.45f);
            Vector3 right = Vector3.Lerp(Vector3.Lerp(work, fly, Ease(t, 1.44f, 1.62f)), shoulder, Ease(t, Caught - 0.08f, Caught + 0.14f));
            hero.Grab(false, () => right);
            p.Set(Puppet.HandR, Mathf.Lerp(-20, 64, down) * (1 - proud), 0, 0);
            if (At(1.42f)) { hero.puppet.Hold(hammer, Puppet.HandR, HeroPose.Fist, Quaternion.identity); hammer.SetParent(s.root, true); s.Toss(hammer, V(-0.2f, 0.8f, -0.8f), 160, Top + 0.05f, Quaternion.Euler(0, 60, 90)); }

            Bat(proud);
            Vector3 hold = t < 0.86f ? V(-1.4f, 1.2f, 14.2f) : (t < Third ? bat : spiked).TransformPoint(0, 0, 0.02f);
            hero.Grab(true, () => Vector3.Lerp(hold, hero.Bone(Puppet.Hips, V(-0.26f, 0.1f, 0.02f)), Ease(t, 1.5f, 1.75f)));
        }

        void Blow(float hit)
        {
            bool last = hit == Third;
            Vector3 p = last ? V(-0.68f, 1.06f, 13.95f) : V(-1.55f, 1.46f, 13.95f);
            s.Smack(p, V(0.2f, 1, 0), last ? 0.5f : hit == Second ? 0.6f : 0.4f);
            s.Sound("hit/metal", 1, hit == First ? 1 : 1.15f);
            s.Sound(last ? "tower/upgrade" : hit == Second ? "tower/build" : "hit/wood", 0.8f);
            foreach (Transform l in litter) if (l.position.y < Top + 0.3f) s.Toss(l, V(Random.Range(-0.2f, 0.2f), Random.Range(1f, 2), Random.Range(-0.15f, 0.15f)), 260, Top + 0.05f);
            if (hit == First) return;
            s.fx.Glow(p, new Color(1, 0.92f, 0.7f, 1), 1.5f, 0.12f);
            if (hit == Second)
            {
                nailer.gameObject.SetActive(false);
                head.gameObject.SetActive(true);
                return;
            }
            bat.gameObject.SetActive(false);
            spiked.gameObject.SetActive(true);
        }

        void Bat(float proud)
        {
            Quaternion flat = Quaternion.Euler(0, 82, 0);
            Vector3 lies = V(-0.62f, Top + 0.06f, 14.02f), pulled = V(-1.05f, Top + 0.08f, 13.98f);
            // The head of the turret: a small spring after the swap, then a look at us.
            float age = t - Second;
            if (age > 0)
            {
                turret.localScale = Vector3.one * (CineTurret.Size * (1 + 0.12f * Wobble(age, 26, 8)));
                head.localRotation = Quaternion.Euler(0, 26 * Ease(t, 0.95f, 1.2f), 0);
            }
            else nailer.position = V(-1.68f, Top + 0.5f - 0.03f * Wobble(t - First, 30, 12), 14.05f);
            Vector3 at = Vector3.Lerp(lies, pulled, Ease(t, 0.88f, 1.06f));
            bat.SetPositionAndRotation(at + V(0, 0.03f * Wobble(t - Second, 30, 12), 0), flat);
            if (t < Third) return;
            // One turn in the air and into the other hand, then on the shoulder.
            float fly = Line(t, 1.44f, Caught);
            Vector3 hand = hero.Bone(Puppet.HandR, HeroPose.Fist);
            Vector3 air = Vector3.Lerp(pulled, hand, fly) + V(0, 4 * fly * (1 - fly) * 0.5f, 0);
            Quaternion rest = Quaternion.LookRotation(V(-0.5f, 0.82f, 0.34f), Vector3.back);
            spiked.SetPositionAndRotation(fly < 1 ? air : hand, Quaternion.Slerp(flat, rest, fly) * Quaternion.Euler(-360 * Ease(fly, 0, 1), 0, 0));
            if (At(1.44f)) s.Sound("hero/swing");
            if (!At(Caught)) return;
            s.Sound("hit/wood", 0.7f, 1.2f);
            s.Sound("hero/swing", 0.5f);
            s.fx.Spikes(hand, new Color(1, 0.9f, 0.5f), 7, 0.1f, 0.34f, V(0, 1, 0), 180, 0.03f, 0.18f);
        }
    }
}
