using ScavengerBug.Core;
using UnityEngine;

namespace ScavengerBug.Player
{
    /// <summary>
    /// MVP 载具式控制：WASD 移动 + 鼠标转向。
    /// 需要 Rigidbody + Collider。走简化车辆物理（力驱动，不用 WheelCollider）。
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveForce = 15f;
        public float maxSpeed = 6f;
        public float turnSpeed = 180f;          // deg/s
        public float brakeDrag = 3f;
        public float idleDrag = 1.5f;

        [Header("Energy")]
        [Tooltip("每秒移动能耗")] public float moveEnergyCost = 0.1f;

        private Rigidbody _rb;
        private float _energyAccum;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        private void FixedUpdate()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            // 转向
            if (Mathf.Abs(h) > 0.01f)
                transform.Rotate(Vector3.up, h * turnSpeed * Time.fixedDeltaTime, Space.World);

            // 前后
            bool moving = Mathf.Abs(v) > 0.01f;
            if (moving)
            {
                Vector3 dir = transform.forward * v;
                _rb.AddForce(dir * moveForce, ForceMode.Acceleration);
                if (_rb.linearVelocity.magnitude > maxSpeed)
                    _rb.linearVelocity = _rb.linearVelocity.normalized * maxSpeed;
                _rb.linearDamping = idleDrag;
            }
            else
            {
                _rb.linearDamping = brakeDrag;
            }

            // 能耗（每秒积分扣一次）
            if (moving && GameManager.Instance != null)
            {
                _energyAccum += Time.fixedDeltaTime;
                if (_energyAccum >= 1f)
                {
                    GameManager.Instance.ConsumeEnergy(moveEnergyCost);
                    _energyAccum = 0f;
                }
            }
        }
    }
}
