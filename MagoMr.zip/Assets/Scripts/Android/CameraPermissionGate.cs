using UnityEngine;
using UnityEngine.Android;
using System;

namespace MagoMR.Android
{
    public class CameraPermissionGate : MonoBehaviour
    {
        public bool HasPermission { get; private set; }
        public event Action Granted;
        public event Action Denied;

        public void RequestCameraPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                HasPermission = true;
                Granted?.Invoke();
                return;
            }

            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ =>
            {
                HasPermission = true;
                Granted?.Invoke();
            };
            callbacks.PermissionDenied += _ =>
            {
                HasPermission = false;
                Denied?.Invoke();
            };
            callbacks.PermissionDeniedAndDontAskAgain += _ =>
            {
                HasPermission = false;
                Denied?.Invoke();
            };
            Permission.RequestUserPermission(Permission.Camera, callbacks);
#else
            HasPermission = true;
            Granted?.Invoke();
#endif
        }
    }
}
