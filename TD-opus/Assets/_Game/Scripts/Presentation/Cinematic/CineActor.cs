using System;
using UnityEngine;

namespace TD.Presentation.Cinematic
{
    /// <summary>A figure of the game on the film set. Walks where it is put, plays poses of <see cref="Puppet"/> and can be thrown like a doll.</summary>
    public sealed class CineActor
    {
        const float Gravity = 15, FlashSeconds = 0.05f;

        public readonly Transform root, body;
        public readonly Puppet puppet;
        public Vector3 pos;
        public float yaw;
        /// <summary>Flat like a pancake: 1 is healthy.</summary>
        public float squash = 1;
        readonly float size, hips, seed;
        float time, hitAge = 9;
        bool placed;
        Func<Vector3> leftTo, rightTo;
        float leftWeight, rightWeight;
        Quaternion blow;
        float blowWeight;

        // Doll
        public bool Thrown { get; private set; }
        public bool Lies { get; private set; }
        /// <summary>The walls that stop a thrown body, by x.</summary>
        public Vector2 walls = new Vector2(-99, 99);
        public Action<CineActor> onWall, onFloor;
        public Vector3 vel;
        Vector3 hip;
        float pitch, rest, spin, thrownAge;

        public CineActor(Transform root, Transform model, Gait gait, int seed)
        {
            this.root = root;
            body = model;
            body.SetParent(root, false);
            size = body.localScale.x;
            this.seed = seed * 3.7f;
            puppet = new Puppet(model, gait, seed);
            hips = puppet.bones[Puppet.Hips].localPosition.y * size;
            foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                r.forceMatrixRecalculationPerRender = true;
                r.updateWhenOffscreen = true;
            }
        }

        public float HipHeight => hips;
        public Vector3 Bone(int bone, Vector3 local = default) => puppet.Point(bone, local);
        public Vector3 Hips => puppet.bones[Puppet.Hips].position;
        public Vector3 Forward => Quaternion.Euler(0, yaw, 0) * Vector3.forward;

        /// <summary>Stands or walks at the place. The speed of the legs comes from the way since the last step.</summary>
        public void Walk(Vector3 at, float yaw, float dt)
        {
            if (Thrown) { Fall(dt); return; }
            time += dt;
            Vector3 v = placed && dt > 1e-6f ? (at - pos) / dt : Vector3.zero;
            v.y = 0;
            placed = true;
            pos = at;
            this.yaw = yaw;
            Vector3 local = Quaternion.Euler(0, -yaw, 0) * v / size;
            puppet.Walk(new Vector2(local.x, local.z), dt, time);
            root.localPosition = at;
            body.localRotation = Quaternion.Euler(0, yaw, 0);
            body.localPosition = Vector3.zero;
        }

        /// <summary>Turns the whole body around the hips, which hang at the given point. Call after Walk.</summary>
        public void Hang(Vector3 hipAt, Quaternion turn)
        {
            puppet.floating = true;
            root.localPosition = Vector3.zero;
            body.localRotation = turn;
            body.localPosition = hipAt - turn * new Vector3(0, puppet.bones[Puppet.Hips].localPosition.y * size, 0);
        }

        public void Hit() => hitAge = 0;

        /// <summary>Flies away like a doll. Back is a fall on the back, else on the face. Turns are full rolls in the air.</summary>
        public void Throw(Vector3 v, bool back = true, float spinSpeed = 420, int turns = 0)
        {
            hip = Thrown ? hip : Hips;
            Vector3 e = body.localEulerAngles;
            if (!Thrown) pitch = Mathf.DeltaAngle(0, e.x);
            Thrown = true;
            Lies = false;
            thrownAge = 0;
            vel = v;
            rest = (back ? -88 : 88) + (back ? -360 : 360) * turns;
            spin = spinSpeed;
        }

        void Fall(float dt)
        {
            time += dt;
            thrownAge += dt;
            Puppet p = puppet;
            p.Walk(Vector2.zero, dt, time);
            p.floating = true;
            vel.y -= Gravity * dt;
            hip += vel * dt;
            pitch = Mathf.MoveTowards(pitch, rest, spin * dt);
            if ((hip.x < walls.x && vel.x < 0) || (hip.x > walls.y && vel.x > 0))
            {
                hip.x = Mathf.Clamp(hip.x, walls.x, walls.y);
                vel.x *= -0.25f;
                vel.z *= 0.5f;
                onWall?.Invoke(this);
                onWall = null;
            }
            // The hips lie lower than they stand.
            float flat = Mathf.Abs(Mathf.Sin(pitch * Mathf.Deg2Rad)), floor = Mathf.Lerp(hips, 0.17f * size, flat);
            if (hip.y < floor)
            {
                hip.y = floor;
                if (vel.y < -1.2f && !Lies) { onFloor?.Invoke(this); onFloor = null; }
                vel.y = vel.y < -2 ? -vel.y * 0.22f : 0;
                vel.x *= Mathf.Exp(-5 * dt);
                vel.z *= Mathf.Exp(-5 * dt);
                pitch = Mathf.MoveTowards(pitch, rest, 500 * dt);
                Lies = Mathf.Abs(pitch - rest) < 4;
            }
            bool face = rest > 0;
            float flop = Lies ? Mathf.Exp(-thrownAge * 2) : 1, n = Cine.Noise(thrownAge * 9, seed) * 30 * flop, m = Cine.Noise(thrownAge * 8, seed + 5) * 30 * flop;
            p.rate = Lies ? 14 : 22;
            if (Lies)
            {
                p.Set(Puppet.Hips, 0);
                p.Set(Puppet.Spine, face ? -4 : 6, seed % 1 * 10);
                p.Set(Puppet.Head, face ? -20 : 14, 40 * Mathf.Sign(Mathf.Sin(seed * 5)));
                p.Set(Puppet.ArmL, face ? -150 : -30 + n, 0, -58);
                p.Set(Puppet.ArmR, face ? -165 : -14 + m, 0, 70);
                p.Set(Puppet.ForeL, -34);
                p.Set(Puppet.ForeR, -20);
                p.Leg(Puppet.LegL, face ? 2 : -16, face ? 12 : 26, -10);
                p.Leg(Puppet.LegR, 0, 8, 16);
            }
            else
            {
                p.Set(Puppet.Spine, face ? -18 : 20 + n * 0.4f, m * 0.5f);
                p.Set(Puppet.Head, face ? -30 : 24, n * 0.5f);
                p.Set(Puppet.ArmL, -96 + n, 0, -46 + m);
                p.Set(Puppet.ArmR, -84 - m, 0, 52 + n);
                p.Set(Puppet.ForeL, -26 + m);
                p.Set(Puppet.ForeR, -20 - n);
                p.Leg(Puppet.LegL, -48 + n, 34, -10);
                p.Leg(Puppet.LegR, -22 - m, 56, 12);
            }
            Hang(hip, Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(pitch, 0, 0));
        }

        /// <summary>The hand goes to a point of the world after all poses, for this step only.</summary>
        public void Grab(bool left, Func<Vector3> target, float weight = 1)
        {
            if (left) { leftTo = target; leftWeight = weight; }
            else { rightTo = target; rightWeight = weight; }
        }

        /// <summary>The right fist points its thing along a line of the world, for a blow. For this step only.</summary>
        public void Strike(Vector3 along, float weight)
        {
            blow = Quaternion.LookRotation(along, Vector3.up);
            blowWeight = weight;
        }

        // Two bones and a target. The arm keeps the side of its elbow from the pose.
        void Reach(int upper, Vector3 target, float weight)
        {
            if (weight <= 0) return;
            Transform a = puppet.bones[upper], b = puppet.bones[upper + 1], c = puppet.bones[upper + 2];
            Vector3 from = a.position;
            float up = Vector3.Distance(from, b.position), low = Vector3.Distance(b.position, c.position) + 0.07f * size, far = Mathf.Clamp(Vector3.Distance(from, target), 0.1f, (up + low) * 0.995f);
            Vector3 way = (target - from).normalized, side = body.rotation * new Vector3(upper == Puppet.ArmL ? -0.7f : 0.7f, -1, -0.35f);
            side = Vector3.ProjectOnPlane(side, way).normalized;
            float cos = Mathf.Clamp((up * up + far * far - low * low) / (2 * up * far), -1, 1);
            Vector3 elbow = from + way * (cos * up) + side * (Mathf.Sqrt(1 - cos * cos) * up), u = (elbow - from).normalized, f = (from + way * far - elbow).normalized;
            Vector3 bend = Vector3.ProjectOnPlane(f, u);
            bend = bend.sqrMagnitude < 1e-6f ? Vector3.ProjectOnPlane(-side, u) : bend;
            Quaternion fore = Quaternion.LookRotation(Vector3.ProjectOnPlane(-u, f).sqrMagnitude < 1e-6f ? bend : Vector3.ProjectOnPlane(-u, f), -f);
            a.rotation = Quaternion.Slerp(a.rotation, Quaternion.LookRotation(bend, -u), weight);
            b.rotation = Quaternion.Slerp(b.rotation, fore, weight);
        }

        public void Apply(float dt)
        {
            puppet.Apply(dt);
            if (rightTo != null) Reach(Puppet.ArmR, rightTo(), rightWeight);
            if (leftTo != null) Reach(Puppet.ArmL, leftTo(), leftWeight);
            leftTo = rightTo = null;
            if (blowWeight > 0)
            {
                Transform hand = puppet.bones[Puppet.HandR];
                hand.rotation = Quaternion.Slerp(hand.rotation, blow, blowWeight);
            }
            blowWeight = 0;
            body.localScale = new Vector3(size * (1 + (1 - squash) * 0.45f), size * squash, size * (1 + (1 - squash) * 0.45f));
            hitAge += dt;
            puppet.Paint(hitAge < FlashSeconds ? new Color(1.3f, 1.25f, 1.15f, 1) : hitAge < FlashSeconds * 1.8f ? new Color(0.03f, 0.02f, 0.06f, 0.75f) : default);
        }
    }
}
