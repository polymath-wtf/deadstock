using UnityEngine;
using static TD.Presentation.Cinematic.Cine;

namespace TD.Presentation.Cinematic
{
    /// <summary>Poses of the hero that several shots share. Call after <see cref="CineActor.Walk"/>.</summary>
    public static class HeroPose
    {
        /// <summary>Where a thing lies in the fist.</summary>
        public static readonly Vector3 Fist = new Vector3(0, -0.075f, 0.015f);

        /// <summary>The bat hangs behind the back, as in the game.</summary>
        public static void OnBack(CineActor a, Transform bat) => a.puppet.Hold(bat, Puppet.Spine, new Vector3(0.2f, 0.02f, -0.42f), Quaternion.LookRotation(new Vector3(-0.55f, 0.83f, 0), Vector3.back));

        public static void InHand(CineActor a, Transform thing) => a.puppet.Hold(thing, Puppet.HandR, Fist, Quaternion.identity);

        /// <summary>Ready to hit: knees bent, the bat is behind the right hip.</summary>
        public static void Guard(Puppet p, float weight = 1)
        {
            p.Crouch(26 * weight, 14);
            p.Set(Puppet.Spine, 12, 44, 0, weight);
            p.Set(Puppet.Head, -6, -38, 0, weight);
            p.Set(Puppet.ArmR, -34, 34, 34, weight);
            p.Set(Puppet.ForeR, -58, 0, 0, weight);
            p.Set(Puppet.HandR, -46, 20, 0, weight);
        }

        /// <summary>
        /// A swing from the right to the left. Age is the time from the hit: the body coils before it and flies through after it.
        /// </summary>
        public static void Swing(Puppet p, float age, float windup = 0.3f, float rest = 0.3f)
        {
            float coil = Ease(age, -windup, -0.09f), hit = Line(age, -0.09f, 0.07f), back = Ease(age, 0.07f + rest * 0.35f, 0.07f + rest);
            float turn = Mathf.Lerp(Mathf.Lerp(44, 78, coil), -62, hit), weight = 1 - back;
            p.rate = age > -0.1f && age < 0.2f ? 60 : 22;
            p.Set(Puppet.Spine, Mathf.Lerp(10, 16, hit), turn, Mathf.Lerp(-6, 6, hit), weight);
            p.Set(Puppet.Head, -4, -turn * 0.75f, 0, weight);
            p.Set(Puppet.ArmR, Mathf.Lerp(-62, -84, hit), Mathf.Lerp(62, -46, hit), 10, weight);
            p.Set(Puppet.ForeR, Mathf.Lerp(-64, -8, hit), 0, 0, weight);
            p.Set(Puppet.HandR, Mathf.Lerp(-30, 78, hit), 0, Mathf.Lerp(20, -14, hit), weight);
            p.Lunge(Mathf.Lerp(12, 30, hit), 0.9f * weight);
        }

        /// <summary>A blow straight down with both hands.</summary>
        public static void Smash(Puppet p, float age, float windup = 0.4f, float rest = 0.5f)
        {
            float up = Ease(age, -windup, -0.1f), hit = Line(age, -0.08f, 0.02f), back = Ease(age, rest * 0.5f, rest), weight = up * (1 - back);
            p.rate = age > -0.1f && age < 0.15f ? 60 : 20;
            p.Set(Puppet.Spine, Mathf.Lerp(-24, 44, hit), 0, 0, weight);
            p.Set(Puppet.Head, Mathf.Lerp(16, -26, hit), 0, 0, weight);
            p.Set(Puppet.ArmR, Mathf.Lerp(-186, -58, hit), -14, 4, weight);
            p.Set(Puppet.ForeR, Mathf.Lerp(-70, -10, hit), 0, 0, weight);
            p.Set(Puppet.HandR, Mathf.Lerp(-20, 62, hit), 0, 0, weight);
            if (hit > 0) p.Lunge(34, (1 - back) * hit);
        }

        /// <summary>Stands behind the handle of the cart.</summary>
        public static void Ride(Puppet p, float deep, float lean, float look)
        {
            p.rate = 24;
            p.floating = true;
            p.lift = -deep * 0.0032f;
            p.Crouch(deep, 9);
            p.Set(Puppet.Spine, lean, look * 0.2f);
            p.Set(Puppet.Head, -lean * 0.7f, look);
            p.Arms(-62, 0, 24, -14);
        }

        /// <summary>A roll over the shoulder, 0 to 1.</summary>
        public static void Ball(Puppet p)
        {
            p.rate = 26;
            p.floating = true;
            p.Set(Puppet.Spine, 48);
            p.Set(Puppet.Head, 32);
            p.Arms(-62, 20, 4, -104);
            p.Leg(Puppet.LegL, -98, 122, -6);
            p.Leg(Puppet.LegR, -84, 126, 6);
        }
    }
}
