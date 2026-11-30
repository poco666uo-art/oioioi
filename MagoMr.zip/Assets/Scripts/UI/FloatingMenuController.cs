using UnityEngine;

namespace MagoMR.UI
{
    public class FloatingMenuController : MonoBehaviour
    {
        public Transform head;
        public GameObject menuRoot;
        public float distance = 1.35f;
        public float heightOffset = -0.05f;
        public bool lazyFollow = true;
        [Range(1f, 20f)] public float followSpeed = 8f;

        private void LateUpdate()
        {
            if (head == null || menuRoot == null || !menuRoot.activeSelf || !lazyFollow) return;

            Vector3 flatForward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            if (flatForward.sqrMagnitude < 0.001f) flatForward = Vector3.forward;

            Vector3 targetPosition = head.position + flatForward * distance + Vector3.up * heightOffset;
            Quaternion targetRotation = Quaternion.LookRotation(flatForward, Vector3.up);

            float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            menuRoot.transform.position = Vector3.Lerp(menuRoot.transform.position, targetPosition, t);
            menuRoot.transform.rotation = Quaternion.Slerp(menuRoot.transform.rotation, targetRotation, t);
        }

        public void ToggleMenu()
        {
            if (menuRoot != null) menuRoot.SetActive(!menuRoot.activeSelf);
            if (menuRoot != null && menuRoot.activeSelf) PlaceInFront();
        }

        public void PlaceInFront()
        {
            if (head == null || menuRoot == null) return;
            Vector3 flatForward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            if (flatForward.sqrMagnitude < 0.001f) flatForward = Vector3.forward;
            menuRoot.transform.position = head.position + flatForward * distance + Vector3.up * heightOffset;
            menuRoot.transform.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
        }
    }
}
