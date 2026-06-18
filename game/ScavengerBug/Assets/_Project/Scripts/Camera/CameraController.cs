using UnityEngine;

namespace ScavengerBug.CameraSys
{
    /// <summary>
    /// MVP 俯视跟随摄像机：支持鼠标滚轮缩放。
    /// 不依赖 Cinemachine，后期可替换。
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 6f, -5f);
        public float followLerp = 8f;
        public float zoomSpeed = 2f;
        public float minZoom = 3f;
        public float maxZoom = 12f;

        private float _zoom;

        private void Start()
        {
            _zoom = offset.magnitude;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
                _zoom = Mathf.Clamp(_zoom - scroll * zoomSpeed, minZoom, maxZoom);

            Vector3 desired = target.position + offset.normalized * _zoom;
            transform.position = Vector3.Lerp(transform.position, desired, followLerp * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * 0.3f);
        }
    }
}
