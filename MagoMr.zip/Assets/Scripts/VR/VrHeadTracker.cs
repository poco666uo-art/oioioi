using UnityEngine;
using System.Collections;

namespace MagoMR.VR
{
    public class VrHeadTracker : MonoBehaviour
    {
        [SerializeField] private Transform headPivot;
        [Range(0.01f, 0.5f)] public float smoothing = 0.08f;
        [Range(30f, 89f)] public float pitchLimit = 85f;
        public bool lockRoll = true;
        public bool enableTouchFallback = true;
        public float touchSensitivity = 0.12f;

        private bool gyroAvailable;
        private Quaternion targetRotation = Quaternion.identity;
        private float yawOffset;
        private float touchYaw;
        private float touchPitch;
        private Vector2 lastPointer;
        private bool dragging;

        public bool GyroAvailable => gyroAvailable;

        private void Awake()
        {
            if (headPivot == null) headPivot = transform;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private IEnumerator Start()
        {
            gyroAvailable = SystemInfo.supportsGyroscope;
            if (gyroAvailable)
            {
                Input.gyro.enabled = true;
                Input.gyro.updateInterval = 1f / 60f;
                yield return new WaitForSeconds(0.25f);
                Recenter();
            }
        }

        private void Update()
        {
            if (gyroAvailable && Input.gyro.enabled) ReadGyro();
            else if (enableTouchFallback) ReadTouch();

            if (headPivot != null)
            {
                float t = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.001f, smoothing));
                headPivot.localRotation = Quaternion.Slerp(headPivot.localRotation, targetRotation, t);
            }
        }

        private void ReadGyro()
        {
            Quaternion a = Input.gyro.attitude;
            // Conversão de coordenadas do sensor para Unity.
            Quaternion q = new Quaternion(a.x, a.y, -a.z, -a.w);
            Vector3 forward = q * Vector3.forward;
            float yaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg + yawOffset;
            float pitch = -Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

            float roll = 0f;
            if (!lockRoll)
            {
                Vector3 up = q * Vector3.up;
                roll = Mathf.Atan2(-up.x, up.y) * Mathf.Rad2Deg;
            }
            targetRotation = Quaternion.Euler(pitch, yaw, roll);
        }

        private void ReadTouch()
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    lastPointer = touch.position;
                    dragging = true;
                }
                else if (touch.phase == TouchPhase.Moved && dragging)
                {
                    Vector2 delta = touch.position - lastPointer;
                    touchYaw += delta.x * touchSensitivity;
                    touchPitch = Mathf.Clamp(touchPitch - delta.y * touchSensitivity, -pitchLimit, pitchLimit);
                    lastPointer = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    dragging = false;
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    lastPointer = Input.mousePosition;
                    dragging = true;
                }
                if (Input.GetMouseButton(0) && dragging)
                {
                    Vector2 p = Input.mousePosition;
                    Vector2 d = p - lastPointer;
                    touchYaw += d.x * touchSensitivity;
                    touchPitch = Mathf.Clamp(touchPitch - d.y * touchSensitivity, -pitchLimit, pitchLimit);
                    lastPointer = p;
                }
                if (Input.GetMouseButtonUp(0)) dragging = false;
            }
            targetRotation = Quaternion.Euler(touchPitch, touchYaw, 0f);
        }

        public void Recenter()
        {
            if (!gyroAvailable || !Input.gyro.enabled)
            {
                touchYaw = 0f;
                touchPitch = 0f;
                targetRotation = Quaternion.identity;
                if (headPivot != null) headPivot.localRotation = targetRotation;
                return;
            }

            Quaternion a = Input.gyro.attitude;
            Quaternion q = new Quaternion(a.x, a.y, -a.z, -a.w);
            Vector3 f = q * Vector3.forward;
            float currentYaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
            yawOffset = -currentYaw;
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused && gyroAvailable)
                StartCoroutine(ResumeTracking());
        }

        private IEnumerator ResumeTracking()
        {
            Input.gyro.enabled = false;
            yield return null;
            Input.gyro.enabled = true;
            yield return new WaitForSeconds(0.3f);
            Recenter();
        }
    }
}
