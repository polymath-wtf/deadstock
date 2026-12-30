using UnityEngine;

namespace TD.Presentation
{
    /// <summary>Follows a unit, or flies over the store for the commander. Always looks north, so WASD matches the screen.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] float followPitch = 58;
        [SerializeField] float followDistance = 19;
        [SerializeField] float commanderPitch = 66;
        [SerializeField] Vector2 commanderZoom = new Vector2(12, 34);

        public Camera Camera { get; private set; }
        public float Distance => distance;
        public bool Following { get; private set; }
        public Vector2 Focus => focus;

        // Only for filming: a constant step instead of the real time of a frame, a weaker shake and a point to look at instead of the unit.
        public float FilmStep { get; set; }
        public float FilmShake { get; set; } = 1;
        public Vector2? FilmLook { get; set; }

        Vector2 focus, target, min, max;
        float distance, zoom = 26, pitch, shake;

        void Awake() => Camera = GetComponent<Camera>();

        public void Init(Vector2 start, Vector2 boundsMin, Vector2 boundsMax)
        {
            focus = target = start;
            min = boundsMin;
            max = boundsMax;
            distance = followDistance;
            pitch = followPitch;
        }

        public void Follow(Vector2 point)
        {
            Following = true;
            target = point;
        }

        public void Fly(Vector2 pan, float scroll)
        {
            if (Following) target = focus;
            Following = false;
            zoom = Mathf.Clamp(zoom - scroll * 2.5f, commanderZoom.x, commanderZoom.y);
            target += pan * zoom;
            target = Vector2.Max(min, Vector2.Min(max, target));
        }

        public void Shake(float power) => shake = Mathf.Max(shake, Mathf.Min(power, 0.6f));

        void LateUpdate()
        {
            float dt = FilmStep > 0 ? FilmStep : Time.unscaledDeltaTime;
            focus = Vector2.Lerp(focus, FilmLook ?? target, 1 - Mathf.Exp(-10 * dt));
            float k = 1 - Mathf.Exp(-6 * dt);
            distance = Mathf.Lerp(distance, Following ? followDistance : zoom, k);
            pitch = Mathf.Lerp(pitch, Following ? followPitch : commanderPitch, k);
            shake = Mathf.MoveTowards(shake, 0, dt * 1.6f);
            Quaternion look = Quaternion.Euler(pitch, 0, 0);
            Vector3 jitter = Random.insideUnitSphere * shake * 0.5f * FilmShake;
            transform.SetPositionAndRotation(new Vector3(focus.x, 0.5f, focus.y) - look * Vector3.forward * distance + jitter, look);
        }

        /// <summary>Point of the floor under a screen position.</summary>
        public Vector2 FloorPoint(Vector2 screen, float height = 0)
        {
            Ray ray = Camera.ScreenPointToRay(screen);
            float t = (height - ray.origin.y) / ray.direction.y;
            Vector3 p = ray.origin + ray.direction * t;
            return new Vector2(p.x, p.z);
        }
    }
}
