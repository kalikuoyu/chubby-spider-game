using UnityEngine;

namespace ChubbySpider
{
    public sealed class FollowCamera : MonoBehaviour
    {
        public Transform Target;
        public float Sensitivity = 0.12f;
        public float FollowDistance = 7.5f;
        private float yaw;
        private float pitch = 12f;
        private float idle;
        private bool dragging;

        public void BeginLook() { dragging = true; idle = 0; }
        public void EndLook() { dragging = false; }
        public void Look(Vector2 delta)
        {
            yaw += delta.x * Sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * Sensitivity, -12f, 58f);
            idle = 0;
        }

        private void LateUpdate()
        {
            if (Target == null) return;
            if (!dragging)
            {
                idle += Time.deltaTime;
                if (idle >= 4.5f)
                {
                    yaw = Mathf.LerpAngle(yaw, Target.eulerAngles.y, Time.deltaTime * 1.8f);
                    pitch = Mathf.Lerp(pitch, 12f, Time.deltaTime * 1.8f);
                }
            }
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
            Vector3 focus = Target.position + Vector3.up * 1.2f;
            Vector3 desired = focus - rotation * Vector3.forward * FollowDistance;
            if (Physics.SphereCast(focus, 0.22f, (desired - focus).normalized, out RaycastHit hit, FollowDistance))
                desired = focus - rotation * Vector3.forward * Mathf.Max(1.1f, hit.distance - 0.15f);
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 12f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 14f);
        }
    }
}
