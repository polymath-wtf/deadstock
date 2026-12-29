using System;
using UnityEngine;

namespace TD.Presentation.Cinematic
{
    /// <summary>One point of the way of the camera. Lens is in millimetres of a 36 mm film.</summary>
    [Serializable]
    public struct CineKey
    {
        public float time;
        public Vector3 position, look;
        public float lens, roll;
        [Tooltip("Metres to the sharp plane. 0 is the look point.")] public float focus;

        public CineKey(float time, Vector3 position, Vector3 look, float lens, float focus = 0, float roll = 0)
        {
            this.time = time;
            this.position = position;
            this.look = look;
            this.lens = lens;
            this.focus = focus;
            this.roll = roll;
        }
    }

    /// <summary>
    /// A shot of the trailer. Time 0 is the first frame of the edited piece, there is half a second more on both sides.
    /// The camera and the light are set in the inspector, the actors play in the code of the shot.
    /// </summary>
    public abstract class CineShot : MonoBehaviour
    {
        public const float Handle = 0.5f;

        public string code;
        public float length = 3;
        [Tooltip("Frames that are saved as sharp pictures: first, middle, last.")] public int[] stills = new int[0];
        public CineKey[] keys = new CineKey[0];
        [Tooltip("Hand-held shake, degrees.")] public float hand = 0.25f;
        [Tooltip("Size of the lens in metres: bigger is a softer background.")] public float aperture = 0.012f;

        [Header("Light")]
        public Vector3 sunAngles = new Vector3(34, 28, 0);
        public float sunPower = 1.9f, ambient = 0.8f, lampPower = 0.55f;
        [Range(0, 1)] public float dark;
        public Color lampColor = new Color(1, 0.93f, 0.82f), sky = new Color(0.62f, 0.82f, 0.95f);
        [Tooltip("Parts of the set that are not there in this shot.")] public string[] hidden = new string[0];

        protected CineStage s;
        /// <summary>Time of the edit and the step of the world: in slow motion the step is shorter.</summary>
        protected float t, dt;
        /// <summary>Time of the world: stops growing fast in slow motion. Equals t until the first slow motion.</summary>
        protected float w;
        float last;

        /// <summary>The camera, the light and the timing as they were staged.</summary>
        public abstract void Defaults();
        protected abstract void Setup();
        protected abstract void Act();
        /// <summary>1 is the usual speed of the world.</summary>
        protected virtual float Speed(float t) => 1;
        /// <summary>Moves the whole way of the camera, for a chase.</summary>
        protected virtual Vector3 Rail => Vector3.zero;

        protected static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        protected static CineKey Cam(float time, Vector3 position, Vector3 look, float lens, float focus = 0, float roll = 0) => new CineKey(time, position, look, lens, focus, roll);

        /// <summary>True in the one step that crosses the time.</summary>
        protected bool At(float time) => last < time && t >= time;

        /// <summary>Same, by the time of the world.</summary>
        protected bool AtWorld(float time) => w - dt < time && w >= time;

        /// <summary>True once in every so many seconds of the world.</summary>
        protected bool Every(float seconds) => Mathf.Floor(w / seconds) != Mathf.Floor((w - dt) / seconds);

        public void Begin(CineStage stage, float from)
        {
            s = stage;
            t = last = w = from;
            dt = 0;
            Setup();
        }

        public void Step(float step)
        {
            last = t;
            t += step;
            dt = step * Speed(t);
            w += dt;
            s.Begin(dt);
            Act();
            s.End(dt);
            Aim(s.camera);
        }

        /// <summary>Puts the camera on its way. Returns the distance to the sharp plane.</summary>
        public float Aim(Camera camera)
        {
            if (keys.Length == 0) return 3;
            CineKey k = Sample(t);
            Vector3 rail = s != null ? Rail : Vector3.zero, p = k.position + rail, look = k.look + rail;
            float shake = s != null ? s.trauma * s.trauma : 0;
            Quaternion turn = Quaternion.LookRotation(look - p) * Quaternion.Euler(0, 0, k.roll);
            turn *= Quaternion.Euler(Cine.Noise(t * 1.3f, 1) * hand + Cine.Noise(t * 17, 4) * shake * 3.4f, Cine.Noise(t * 1.1f, 2) * hand + Cine.Noise(t * 16, 5) * shake * 3.4f, Cine.Noise(t * 0.9f, 3) * hand * 0.7f + Cine.Noise(t * 14, 6) * shake * 3);
            p += turn * new Vector3(Cine.Noise(t * 15, 7), Cine.Noise(t * 16, 8), 0) * (shake * 0.12f);
            camera.transform.SetPositionAndRotation(p, turn);
            camera.fieldOfView = 2 * Mathf.Atan(10.125f / k.lens) * Mathf.Rad2Deg;
            return k.focus > 0 ? k.focus : Vector3.Distance(p, look);
        }

        CineKey Sample(float time)
        {
            var a = new Vector4[keys.Length];
            var b = new Vector4[keys.Length];
            var c = new Vector4[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                CineKey k = keys[i];
                a[i] = new Vector4(k.position.x, k.position.y, k.position.z, k.time);
                b[i] = new Vector4(k.look.x, k.look.y, k.look.z, k.time);
                c[i] = new Vector4(k.lens, k.focus, k.roll, k.time);
            }
            // The camera never runs far away from the outer keys.
            time = Mathf.Clamp(time, keys[0].time - Handle, keys[keys.Length - 1].time + Handle);
            Vector3 lens = Cine.Path(time, c);
            return new CineKey(time, Cine.Path(time, a), Cine.Path(time, b), Mathf.Max(8, lens.x), lens.y, lens.z);
        }

        [ContextMenu("Look through the first key")]
        void LookFirst() => Look(0);
        [ContextMenu("Look through the last key")]
        void LookLast() => Look(length);
        [ContextMenu("Back to the staged camera and light")]
        void Restore() => Defaults();

        void Look(float time)
        {
            var d = GetComponentInParent<CineDirector>();
            if (d == null || d.view == null) return;
            s = null;
            t = time;
            Aim(d.view);
        }

        void OnDrawGizmosSelected()
        {
            for (int i = 0; i < keys.Length; i++)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(keys[i].position, 0.08f);
                if (i > 0) Gizmos.DrawLine(keys[i - 1].position, keys[i].position);
                Gizmos.color = new Color(1, 1, 1, 0.3f);
                Gizmos.DrawLine(keys[i].position, keys[i].look);
            }
        }
    }
}
