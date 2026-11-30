using UnityEngine;

namespace MagoMR.VR
{
    [DefaultExecutionOrder(100)]
    public class VrBoxStereoRig : MonoBehaviour
    {
        public Camera leftEye;
        public Camera rightEye;
        [Range(0.050f, 0.075f)] public float ipdMeters = 0.064f;
        [Range(60f, 110f)] public float fieldOfView = 90f;
        public bool vrMode = true;
        public bool useMSAA = true;

        private Vector3 leftBase;
        private Vector3 rightBase;

        private void Start()
        {
            if (leftEye == null || rightEye == null)
            {
                Debug.LogError("MagoMR: configure Left Eye e Right Eye.");
                enabled = false;
                return;
            }
            leftBase = leftEye.transform.localPosition;
            rightBase = rightEye.transform.localPosition;
            Apply();
        }

        private void LateUpdate() => Apply();

        public void Apply()
        {
            if (leftEye == null || rightEye == null) return;

            float half = ipdMeters * 0.5f;
            leftEye.transform.localPosition = leftBase + Vector3.left * half;
            rightEye.transform.localPosition = rightBase + Vector3.right * half;

            leftEye.fieldOfView = fieldOfView;
            rightEye.fieldOfView = fieldOfView;
            leftEye.allowHDR = false;
            rightEye.allowHDR = false;
            leftEye.allowMSAA = useMSAA;
            rightEye.allowMSAA = useMSAA;
            leftEye.clearFlags = CameraClearFlags.Skybox;
            rightEye.clearFlags = CameraClearFlags.Depth;

            if (vrMode)
            {
                leftEye.rect = new Rect(0f, 0f, 0.5f, 1f);
                rightEye.rect = new Rect(0.5f, 0f, 0.5f, 1f);
                leftEye.depth = 0;
                rightEye.depth = 1;
                rightEye.clearFlags = CameraClearFlags.Depth;
            }
            else
            {
                leftEye.rect = new Rect(0f, 0f, 1f, 1f);
                rightEye.rect = new Rect(0f, 0f, 0f, 0f);
            }
        }

        public void SetVrMode(bool value) { vrMode = value; Apply(); }
        public void SetIpd(float value) { ipdMeters = Mathf.Clamp(value, 0.050f, 0.075f); Apply(); }
        public void SetFov(float value) { fieldOfView = Mathf.Clamp(value, 60f, 110f); Apply(); }
    }
}
