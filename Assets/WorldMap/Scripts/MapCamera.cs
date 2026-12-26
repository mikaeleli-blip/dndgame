using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace WorldMap
{
    public enum MapMode { Auto, Terrain, Parchment }

    /// <summary>
    /// Strategy-map camera. Orbits a focus point on the ground; tilts down to a near-top-down view as you zoom out,
    /// and the terrain fades into the parchment map at continental zoom.
    ///  Pan: WASD / arrows / right-drag (Shift = faster) · Zoom: wheel (towards cursor), +/- · Rotate: Q/E or middle-drag
    ///  Home: whole world · R: north up
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class MapCamera : MonoBehaviour
    {
        public Vector2 Focus = HomeFocus;                 // km
        public float Distance = HomeDistance;             // km from focus
        public float Yaw;
        public MapMode Mode = MapMode.Auto;

        /// <summary>The opening view and the Home key: the whole map with its frame.</summary>
        public static readonly Vector2 HomeFocus = new Vector2(4096, 2048);
        public const float HomeDistance = 6900f;          // at 16:9; the camera works out its own, see FitDistance
        public const float MinDistance = 15f, MaxDistance = 10000f;
        /// <summary>Camera distance from its focus this frame (km), for other systems.</summary>
        public static float CurrentDistance = HomeDistance;
        public const float ParchmentStart = 2400f, ParchmentEnd = 3300f;
        /// <summary>
        /// Optional hook for your UI: return true when the mouse (screen pixels, origin bottom-left) is over a panel, so
        /// the map ignores the wheel and drags there. Unset = the map takes every input.
        /// </summary>
        public static System.Func<Vector2, bool> PointerBlocked;

        Camera cam;
        WorldData world;
        float focusY, targetDistance;
        bool dragging; Vector3 dragAnchor;
        bool rotating; float rotateStartX, rotateStartYaw;
        float parchment;

        // beyond the drawn world: mist around the land, a dark table around the paper (as in WorldSurface.hlsl)
        static readonly Color MistColor = new Color(0.36f, 0.44f, 0.51f).gamma, TableColor = new Color(0.11f, 0.095f, 0.08f);

        public Camera Cam => cam;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.fieldOfView = 40f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = TableColor;
            targetDistance = Distance;
        }

        void Start()
        {
            world = WorldData.Current;
            // open on the whole map, unless somebody has already asked for another view
            if (Focus == HomeFocus && targetDistance == HomeDistance) { fitted = FitDistance(cam.aspect); Distance = targetDistance = fitted; }
            ClampFocus();
            Apply(true);
        }

        float fitted;   // distance of the whole-map view while it is on, so it can follow a resized window

        /// <summary>Distance that shows the whole paper map, torn rim included, for a screen width / height.</summary>
        public static float FitDistance(float aspect)
        {
            const float sheetW = 8192f + 2f * 300f, sheetH = 4096f + 2f * 300f;   // rim as drawn by PaperMap in WorldSurface.hlsl
            return Mathf.Clamp(Mathf.Max(sheetH, sheetW / Mathf.Max(0.1f, aspect)) / (2f * Mathf.Tan(20f * Mathf.Deg2Rad)), HomeDistance * 0.5f, MaxDistance);
        }

        public void ShowWholeWorld()
        {
            if (world == null) return;
            Focus = HomeFocus;
            targetDistance = fitted = FitDistance(cam.aspect); Yaw = 0;
        }

        public void LookAt(Vector2 km, float distance)
        {
            Focus = km; targetDistance = Mathf.Clamp(distance, MinDistance, MaxDistance);
        }

        void Update()
        {
            if (world == null) { world = WorldData.Current; if (world == null) return; }
            float dt = Time.unscaledDeltaTime;
            bool overUI = PointerBlocked != null && PointerBlocked(Input.mousePosition);

            float fit = FitDistance(cam.aspect);
            if (targetDistance == fitted && fit != fitted) targetDistance = Distance = fitted = fit;     // the window was resized
            float farthest = Mathf.Min(MaxDistance, fit * 1.08f);

            // ---------------- zoom (towards the point under the cursor)
            float wheel = Input.mouseScrollDelta.y;
            if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.Plus) || Input.GetKey(KeyCode.KeypadPlus) || Input.GetKey(KeyCode.PageUp)) wheel += 6f * dt;
            if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus) || Input.GetKey(KeyCode.PageDown)) wheel -= 6f * dt;
            if (Mathf.Abs(wheel) > 0.0001f && !overUI)
            {
                bool haveAnchor = MouseGround(out Vector3 before);
                targetDistance = Mathf.Clamp(targetDistance * Mathf.Exp(-wheel * 0.18f), MinDistance, farthest);
                Distance = targetDistance;     // apply immediately so the cursor anchor stays put
                Apply(false);
                if (haveAnchor && MouseGround(out Vector3 after))
                {
                    Focus += new Vector2(before.x - after.x, before.z - after.z);
                    ClampFocus();
                    Apply(false);
                }
            }

            // ---------------- keyboard pan / rotate
            Vector2 move = Vector2.zero;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.y += 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.y -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1;
            if (move != Vector2.zero)
            {
                float speed = Distance * 0.9f * (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 3f : 1f);
                float yr = Yaw * Mathf.Deg2Rad;
                Vector2 fwd = new Vector2(Mathf.Sin(yr), Mathf.Cos(yr)), right = new Vector2(fwd.y, -fwd.x);
                Focus += (fwd * move.y + right * move.x).normalized * speed * dt;
            }
            if (Input.GetKey(KeyCode.Q)) Yaw -= 70f * dt;
            if (Input.GetKey(KeyCode.E)) Yaw += 70f * dt;
            if (Input.GetKeyDown(KeyCode.R)) Yaw = 0;
            if (Input.GetKeyDown(KeyCode.Home)) ShowWholeWorld();
            if (Input.GetKeyDown(KeyCode.P)) Mode = (MapMode)(((int)Mode + 1) % 3);

            // ---------------- drag to pan (right mouse), drag to rotate (middle mouse)
            if (Input.GetMouseButtonDown(1) && !overUI && MouseGround(out dragAnchor)) dragging = true;
            if (Input.GetMouseButtonUp(1)) dragging = false;
            if (dragging)
            {
                Ray r = cam.ScreenPointToRay(Input.mousePosition);
                var plane = new Plane(Vector3.up, new Vector3(0, dragAnchor.y, 0));
                if (plane.Raycast(r, out float t))
                {
                    Vector3 p = r.GetPoint(t);
                    Focus += new Vector2(dragAnchor.x - p.x, dragAnchor.z - p.z);
                }
            }
            if (Input.GetMouseButtonDown(2) && !overUI) { rotating = true; rotateStartX = Input.mousePosition.x; rotateStartYaw = Yaw; }
            if (Input.GetMouseButtonUp(2)) rotating = false;
            if (rotating) Yaw = rotateStartYaw + (Input.mousePosition.x - rotateStartX) * 0.25f;

            Distance = Mathf.Lerp(Distance, targetDistance, 1f - Mathf.Exp(-12f * dt));
            ClampFocus();
            Apply(false);
        }

        void ClampFocus()
        {
            if (world == null) return;
            // keep the map in the picture: the further out, the closer the focus stays to the middle
            float half = Mathf.Min(Distance, targetDistance) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 0.72f;
            float mx = Mathf.Min(half * cam.aspect, world.Width * 0.47f), mz = Mathf.Min(half, world.Height * 0.46f);
            Focus.x = Mathf.Clamp(Focus.x, mx, world.Width - mx);
            Focus.y = Mathf.Clamp(Focus.y, mz, world.Height - mz);
        }

        /// <summary>Camera tilt: 34° above the ground up close, straight down at continental zoom.</summary>
        public static float PitchFor(float distance)
        {
            float t = Mathf.InverseLerp(Mathf.Log(12f), Mathf.Log(2400f), Mathf.Log(Mathf.Max(1f, distance)));
            t = t * t * (3f - 2f * t);
            return Mathf.Lerp(34f, 89.5f, t);
        }

        void Apply(bool snap)
        {
            if (world == null) return;
            // parchment blend
            float target = Mode switch
            {
                MapMode.Terrain => 0f,
                MapMode.Parchment => 1f,
                _ => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ParchmentStart, ParchmentEnd, Distance))
            };
            parchment = snap ? target : Mathf.MoveTowards(parchment, target, Time.unscaledDeltaTime * 1.6f);
            MapView.Parchment = parchment;

            float groundY = world.DisplayY(Focus.x, Focus.y);
            focusY = snap ? groundY : Mathf.Lerp(focusY, groundY, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
            float pitch = PitchFor(Distance);
            var rot = Quaternion.Euler(pitch, Yaw, 0f);
            Vector3 focusPos = new Vector3(Focus.x, focusY, Focus.y);
            Vector3 pos = focusPos + rot * new Vector3(0, 0, -Distance);
            // never dip into a mountain
            float minY = world.DisplayY(pos.x, pos.z) + 0.25f + Distance * 0.03f;
            if (pos.y < minY) pos.y = minY;
            transform.SetPositionAndRotation(pos, rot);
            cam.nearClipPlane = Mathf.Max(0.02f, Distance * 0.01f);
            cam.farClipPlane = Distance * 5f + 4000f;

            Shader.SetGlobalFloat("_ParchmentBlend", parchment);
            Shader.SetGlobalFloat("_HeightScale", MapView.HeightScale);
            Shader.SetGlobalFloat("_PixelAngle", 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height));
            Shader.SetGlobalFloat("_HazeDensity", 0.27f);      // per camera distance beyond the focus
            Shader.SetGlobalFloat("_CamDistance", Distance);
            Shader.SetGlobalFloat("_MapDetail", MapView.Detail);
            CurrentDistance = Distance;
            cam.backgroundColor = Color.Lerp(MistColor, TableColor, parchment);

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
                urp.shadowDistance = Mathf.Clamp(Distance * 3.2f, 40f, 5000f);
        }

        /// <summary>Ground point under the mouse cursor.</summary>
        public bool MouseGround(out Vector3 hit)
        {
            hit = default;
            if (world == null || cam == null) return false;
            return world.Raycast(cam.ScreenPointToRay(Input.mousePosition), out hit, cam.farClipPlane);
        }

        public bool ScreenGround(Vector2 screen, out Vector3 hit)
        {
            hit = default;
            if (world == null || cam == null) return false;
            return world.Raycast(cam.ScreenPointToRay(screen), out hit, cam.farClipPlane);
        }
    }
}
