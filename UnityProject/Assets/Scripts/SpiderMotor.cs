using UnityEngine;

namespace ChubbySpider
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class SpiderMotor : MonoBehaviour
    {
        public Transform CameraTransform;
        public float MoveSpeed = 8.5f;
        public float SwingAcceleration = 20f;
        public float Rage { get; private set; }
        public string Status { get; private set; } = "探索城市";
        public bool IsSwinging => anchor != null;
        private Rigidbody body;
        private Vector2 moveInput;
        private Vector3 anchor;
        private float ropeLength;
        private LineRenderer rope;
        private float rageCooldown;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            var lineObject = new GameObject("WebLine");
            rope = lineObject.AddComponent<LineRenderer>();
            rope.positionCount = 2;
            rope.startWidth = 0.045f;
            rope.endWidth = 0.018f;
            rope.material = new Material(Shader.Find("Sprites/Default"));
            rope.startColor = new Color(0.82f, 0.95f, 1f);
            rope.endColor = Color.white;
            rope.enabled = false;
        }

        public void SetMove(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

        public void FireWeb()
        {
            if (IsSwinging) { ReleaseWeb(); return; }
            if (CameraTransform == null) return;
            RaycastHit[] hits = Physics.RaycastAll(CameraTransform.position, CameraTransform.forward, 75f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.rigidbody == body || hit.collider.transform.IsChildOf(transform)) continue;
                if (hit.collider.GetComponentInParent<WebAnchor>() == null) continue;
                anchor = hit.point;
                ropeLength = Mathf.Max(4.5f, Vector3.Distance(transform.position + Vector3.up, anchor) * 0.92f);
                rope.enabled = true;
                Status = "蛛丝连接：利用摇杆改变摆荡方向";
                if (Rage > 50f && Random.value < 0.5f) ReleaseWeb();
                return;
            }
            Status = "没有命中可连接建筑，调整视角";
        }

        public void ReleaseWeb()
        {
            anchor = Vector3.zero;
            rope.enabled = false;
            Status = "蛛丝释放，保留当前惯性";
        }

        public void Jump()
        {
            if (Physics.Raycast(transform.position, Vector3.down, 1.25f))
            {
                body.AddForce(Vector3.up * 7.5f, ForceMode.VelocityChange);
                Rage = Mathf.Min(100, Rage + 2);
            }
        }

        public void Boost()
        {
            Vector3 forward = CameraTransform != null ? Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized : transform.forward;
            body.AddForce(forward * 7f + Vector3.up * 1.5f, ForceMode.VelocityChange);
        }

        private void FixedUpdate()
        {
            if (CameraTransform == null) return;
            Vector3 forward = Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(CameraTransform.right, Vector3.up).normalized;
            Vector3 direction = (right * moveInput.x + forward * moveInput.y).normalized;
            if (direction.sqrMagnitude > 0.01f)
            {
                body.AddForce(direction * (IsSwinging ? SwingAcceleration : MoveSpeed * 2f), ForceMode.Acceleration);
                if (!IsSwinging) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.fixedDeltaTime * 7f);
            }
            if (IsSwinging)
            {
                Vector3 chest = transform.position + Vector3.up;
                Vector3 radial = chest - anchor;
                float distance = radial.magnitude;
                if (distance > ropeLength)
                {
                    Vector3 normal = radial.normalized;
                    body.position -= normal * (distance - ropeLength);
                    float outward = Vector3.Dot(body.velocity, normal);
                    if (outward > 0) body.velocity -= normal * outward;
                }
                rope.SetPosition(0, transform.position + Vector3.up * 1.2f);
                rope.SetPosition(1, anchor);
                if (body.velocity.magnitude > 13f) rageCooldown += Time.fixedDeltaTime; else rageCooldown = 0;
                if (rageCooldown > 1.2f) { Rage = Mathf.Min(100, Rage + 5); rageCooldown = 0; }
            }
            else
            {
                Rage = Mathf.Max(0, Rage - Time.fixedDeltaTime * 1.4f);
            }
            if (transform.position.y < -15)
            {
                body.position = new Vector3(0, 2, -8);
                body.velocity = Vector3.zero;
                ReleaseWeb();
            }
        }
    }
}
