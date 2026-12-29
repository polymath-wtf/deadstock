using UnityEngine;

namespace TD.Presentation.Cinematic
{
    /// <summary>The first turret of the hero: the game model, smaller, on three wooden feet. The fourth foot is lost.</summary>
    public sealed class CineTurret
    {
        public const float Size = 0.68f, Foot = 0.055f;
        // Half of the pallet.
        public const float Edge = 0.24f;

        public readonly Transform root, model, head;
        readonly CineStage s;
        Quaternion rest;
        float kick = 9;
        int kicks;

        public CineTurret(CineStage s)
        {
            this.s = s;
            root = BlockFactory.Group(s.root, "Turret");
            model = s.Make("tower/Nailgun/1", root);
            model.localPosition = new Vector3(0, Foot, 0);
            model.localScale *= Size;
            head = model.Find("Head");
            rest = head.localRotation;
            for (int i = 0; i < 4; i++)
            {
                // The near left one is broken.
                if (i == 0) continue;
                Transform foot = s.Make("foot", root);
                foot.localPosition = new Vector3(i % 2 == 0 ? -Edge : Edge, 0, i < 2 ? -Edge : Edge);
                foot.localScale = new Vector3(0.8f, Foot / 0.06f, 0.8f);
            }
        }

        /// <summary>Stands at the place and leans over the line between two feet, to the broken one.</summary>
        public void Stand(Vector3 at, float yaw, float lean)
        {
            root.SetPositionAndRotation(at, Quaternion.AngleAxis(lean, Quaternion.Euler(0, yaw, 0) * new Vector3(-1, 0, 1).normalized) * Quaternion.Euler(0, yaw, 0));
        }

        public Vector3 Muzzle => head.TransformPoint(0, 0.05f, 0.55f);

        /// <summary>Looks at a point of the world.</summary>
        public void Look(Vector3 at, float dt, float speed = 12)
        {
            Vector3 way = head.parent.InverseTransformPoint(at) - head.localPosition;
            rest = Quaternion.Slerp(rest, Quaternion.LookRotation(way), 1 - Mathf.Exp(-speed * dt));
        }

        /// <summary>One nail: a flash, a light on everything around, a line and a brass case.</summary>
        public void Fire(Vector3 to)
        {
            kick = 0;
            Vector3 from = Muzzle, way = (to - from).normalized;
            s.fx.Glow(from, new Color(1, 0.8f, 0.4f, 1), 0.55f, 0.05f);
            // The star of the muzzle: long forward, short to the sides.
            for (int i = 0; i < 6; i++)
            {
                Vector3 side = Quaternion.AngleAxis(i * 60 + kicks++ * 25, way) * Vector3.Cross(way, Vector3.up).normalized;
                s.fx.Segment(from, from + (way * (i % 2 == 0 ? 1.6f : 0.7f) + side).normalized * (i % 2 == 0 ? 0.34f : 0.2f), new Color(1, 0.85f, 0.4f, 1), 0.05f, 0.055f);
            }
            s.fx.Flash(from + way * 0.2f, new Color(1, 0.78f, 0.45f), 4, 2.5f, 0.06f);
            s.fx.Segment(from + way * 0.3f, Vector3.Lerp(from, to, 0.97f), new Color(1, 0.93f, 0.7f, 0.95f), 0.045f, 0.07f);
            s.fx.Sparks(from, new Color(1, 0.7f, 0.25f), 2, 2, 0.012f, 0.35f, head.right * 2.2f + Vector3.up * 2);
            s.Sound("tower/nail", 0.8f, 1 + 0.06f * Cine.Noise(from.x * 9 + Time.frameCount, 2));
        }

        public void Step(float dt)
        {
            kick += dt;
            float back = Mathf.Exp(-kick * 18) * 0.13f;
            head.localRotation = rest * Quaternion.Euler(-back * 40, 0, 0);
            head.localPosition = new Vector3(0, 0.64f, 0) - rest * Vector3.forward * back;
        }
    }
}
