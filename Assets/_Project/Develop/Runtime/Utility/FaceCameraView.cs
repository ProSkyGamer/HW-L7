#region

using UnityEngine;

#endregion

namespace Runtime.Utility
{
    #region

    #endregion

    namespace Runtime.UI.CommonView
    {
        public class FaceCameraView : MonoBehaviour
        {
            [SerializeField] private bool _rotateAroundYOnly;

            private Transform _cameraTransform;

            private void LateUpdate()
            {
                if (_cameraTransform == null)
                {
                    TryCacheCamera();

                    if (_cameraTransform == null)
                        return;
                }

                if (_rotateAroundYOnly)
                {
                    RotateAroundYOnly();

                    return;
                }

                transform.rotation = _cameraTransform.rotation;
            }

            private void RotateAroundYOnly()
            {
                Vector3 forward = _cameraTransform.forward;
                forward.y = 0f;

                if (forward.sqrMagnitude < 0.0001f)
                    return;

                transform.rotation = Quaternion.LookRotation(forward);
            }

            private void TryCacheCamera()
            {
                Camera mainCamera = Camera.main;

                if (mainCamera != null)
                    _cameraTransform = mainCamera.transform;
            }
        }
    }
}