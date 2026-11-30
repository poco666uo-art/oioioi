using UnityEngine;
using UnityEngine.UI;
using MagoMR.VR;
using MagoMR.UI;
using MagoMR.Core;

namespace MagoMR
{
    public class MagoMRBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            BuildRig();
            BuildMenu();
        }

        private void BuildRig()
        {
            GameObject rig = new GameObject("VRSystem");
            GameObject head = new GameObject("HeadPivot");
            head.transform.SetParent(rig.transform, false);

            Camera left = CreateEye("LeftEyeCamera", head.transform, new Rect(0, 0, 0.5f, 1), 0);
            Camera right = CreateEye("RightEyeCamera", head.transform, new Rect(0.5f, 0, 0.5f, 1), 1);
            right.clearFlags = CameraClearFlags.Depth;

            var tracker = rig.AddComponent<VrHeadTracker>();
            // O tracker move o pivô local, então fica no próprio pivô.
            tracker.enabled = false;
            var headTracker = head.AddComponent<VrHeadTracker>();

            var stereo = rig.AddComponent<VrBoxStereoRig>();
            stereo.leftEye = left;
            stereo.rightEye = right;

            var audio = left.gameObject.AddComponent<AudioListener>();
            DontDestroyOnLoad(rig);
        }

        private Camera CreateEye(string objectName, Transform parent, Rect rect, int depth)
        {
            GameObject go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            Camera cam = go.AddComponent<Camera>();
            cam.rect = rect;
            cam.depth = depth;
            cam.fieldOfView = 90;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 500f;
            return cam;
        }

        private void BuildMenu()
        {
            Canvas canvas = new GameObject("MagoMRMenu").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.gameObject.AddComponent<CanvasScaler>();
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            RectTransform rt = canvas.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(900, 540);
            rt.localScale = Vector3.one * 0.0015f;

            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(canvas.transform, false);
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.025f, 0.035f, 0.06f, 0.92f);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;

            AddLabel(panel.transform, "MagoMR", new Vector2(0, 180), 54);
            AddLabel(panel.transform, "Escolha seu mundo", new Vector2(0, 105), 32);
            AddLabel(panel.transform, "Estação Espacial  |  Lounge  |  Parque", new Vector2(0, 25), 26);
            AddLabel(panel.transform, "Protótipo inicial — controles e mundos em desenvolvimento", new Vector2(0, -100), 18);

            canvas.transform.position = new Vector3(0, 1.55f, 1.4f);
            canvas.transform.rotation = Quaternion.identity;
            DontDestroyOnLoad(canvas.gameObject);
        }

        private void AddLabel(Transform parent, string value, Vector2 pos, int size)
        {
            GameObject go = new GameObject("Label_" + value);
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            RectTransform rt = text.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(820, 70);
            rt.anchoredPosition = pos;
        }
    }
}
