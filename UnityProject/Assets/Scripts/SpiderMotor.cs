using UnityEngine;

namespace ChubbySpider
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class SpiderMotor : MonoBehaviour
    {
        public Transform CameraTransform;
        public float MoveSpeed = 8.5f;
        public float SwingAcceleration = 20f;
        public float MaxWebDistance = 90f;
        public float RopeSlack = 0.92f;
        public float WebReelSpeed = 5f;
        public float Rage { get; private set; }
        public string Status { get; private set; } = "探索城市";
        public bool IsSwinging => webAttached;
        public bool IsDodging => dodgeTimer > 0f;
        public float DodgeCooldownRemaining => Mathf.Max(0f, dodgeCooldown);
        public bool IsAttacking => attackAnimationTimer > 0f;

        private Rigidbody body;
        private Vector2 moveInput;
        private Vector3 anchor;
        private float ropeLength;
        private LineRenderer rope;
        private bool webAttached;
        private float rageCooldown;
        private float swingTime;
        private float lastSpeed;
        private bool wasGrounded = true;
        private float interferenceTimer;
        private float dodgeTimer;
        private float dodgeCooldown;
        private float attackAnimationTimer;
        public bool IsWebInterfered => interferenceTimer > 0f;

        public void ApplyWebInterference(float duration)
        {
            interferenceTimer = Mathf.Max(interferenceTimer, duration);
            ReleaseWeb();
            Status = "CXY蛛丝干扰 · 操控暂时受限";
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var lineObject = new GameObject("WebLine");
            rope = lineObject.AddComponent<LineRenderer>();
            rope.useWorldSpace = true;
            rope.positionCount = 2;
            rope.startWidth = 0.055f;
            rope.endWidth = 0.022f;
            rope.numCapVertices = 4;
            rope.material = new Material(Shader.Find("Sprites/Default"));
            rope.startColor = new Color(0.78f, 0.94f, 1f);
            rope.endColor = Color.white;
            rope.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rope.receiveShadows = false;
            rope.enabled = false;
        }

        public void SetMove(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

        public void FireWeb()
        {
            if (webAttached) { ReleaseWeb(); return; }
            if (CameraTransform == null) return;

            RaycastHit[] hits = Physics.RaycastAll(CameraTransform.position,
                CameraTransform.forward, MaxWebDistance, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.rigidbody == body || hit.collider.transform.IsChildOf(transform)) continue;
                if (hit.collider.GetComponentInParent<WebAnchor>() == null) continue;

                anchor = hit.point;
                ropeLength = Mathf.Max(4.5f,
                    Vector3.Distance(transform.position + Vector3.up, anchor) * RopeSlack);
                webAttached = true;
                swingTime = 0f;
                rope.enabled = true;
                Status = "蛛丝连接 · 摇杆控制摆荡方向";

                // High rage makes the initial connection unstable.
                if (Rage > 50f && Random.value < 0.5f)
                    ReleaseWeb();
                return;
            }
            Status = "未连接建筑 · 调整镜头瞄准锚点";
        }

        public void ReleaseWeb()
        {
            if (!webAttached) return;
            webAttached = false;
            rope.enabled = false;
            Status = "蛛丝释放 · 保留飞行惯性";
        }

        public void TriggerAttackAnimation() => attackAnimationTimer = 0.32f;

        public void Dodge()
        {
            if (dodgeCooldown > 0f || body == null) return;
            Vector3 forward = CameraTransform != null
                ? Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            Vector3 right = CameraTransform != null
                ? Vector3.ProjectOnPlane(CameraTransform.right, Vector3.up).normalized
                : transform.right;
            Vector3 direction = right * moveInput.x + forward * moveInput.y;
            if (direction.sqrMagnitude < 0.05f) direction = right;
            direction.Normalize();
            ReleaseWeb();
            body.AddForce(direction * 8.5f + Vector3.up * 1.4f, ForceMode.VelocityChange);
            dodgeTimer = 0.42f;
            dodgeCooldown = 1.15f;
            Status = "闪避！短暂无敌";
        }

        public void Jump()
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.12f,
                Vector3.down, 1.05f, ~0, QueryTriggerInteraction.Ignore))
            {
                body.AddForce(Vector3.up * 7.5f, ForceMode.VelocityChange);
                Rage = Mathf.Min(100f, Rage + 2f);
            }
        }

        public void Boost()
        {
            Vector3 forward = CameraTransform != null
                ? Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            body.AddForce(forward * 7f + Vector3.up * 1.5f, ForceMode.VelocityChange);
        }

        private void FixedUpdate()
        {
            if (CameraTransform == null) return;
            interferenceTimer = Mathf.Max(0f, interferenceTimer - Time.fixedDeltaTime);
            dodgeTimer = Mathf.Max(0f, dodgeTimer - Time.fixedDeltaTime);
            dodgeCooldown = Mathf.Max(0f, dodgeCooldown - Time.fixedDeltaTime);
            attackAnimationTimer = Mathf.Max(0f, attackAnimationTimer - Time.fixedDeltaTime);
            float controlFactor = IsWebInterfered ? 0.48f : 1f;

            Vector3 forward = Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(CameraTransform.right, Vector3.up).normalized;
            Vector3 direction = (right * moveInput.x + forward * moveInput.y);
            if (direction.sqrMagnitude > 1f) direction.Normalize();

            bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.12f,
                Vector3.down, 1.05f, ~0, QueryTriggerInteraction.Ignore);

            if (webAttached)
            {
                swingTime += Time.fixedDeltaTime;
                ApplySwingForces(direction, controlFactor);
                ConstrainRope();
                UpdateRopeVisual();

                float speed = body.velocity.magnitude;
                if (speed > 13f)
                {
                    rageCooldown += Time.fixedDeltaTime;
                    if (rageCooldown >= 1.2f)
                    {
                        Rage = Mathf.Min(100f, Rage + 5f);
                        rageCooldown = 0f;
                    }
                }
                else rageCooldown = 0f;
            }
            else
            {
                if (direction.sqrMagnitude > 0.01f)
                {
                    body.AddForce(direction * MoveSpeed * 2f * controlFactor, ForceMode.Acceleration);
                    Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.fixedDeltaTime * 7f);
                }

                Rage = Mathf.Max(0f, Rage - Time.fixedDeltaTime * (grounded ? 2.2f : 1.0f));
                rageCooldown = 0f;
            }

            if (grounded && !wasGrounded && lastSpeed > 8f)
                Rage = Mathf.Min(100f, Rage + 8f);

            wasGrounded = grounded;
            lastSpeed = body.velocity.magnitude;

            if (transform.position.y < -15f)
            {
                body.position = new Vector3(0f, 2f, -8f);
                body.velocity = Vector3.zero;
                ReleaseWeb();
            }
        }

        private void ApplySwingForces(Vector3 direction, float controlFactor)
        {
            Vector3 chest = transform.position + Vector3.up;
            Vector3 radial = (chest - anchor).normalized;

            // Input pumps the swing only along the rope's tangent plane.
            Vector3 tangentInput = Vector3.ProjectOnPlane(direction, radial);
            if (tangentInput.sqrMagnitude > 0.001f)
                body.AddForce(tangentInput.normalized * SwingAcceleration * controlFactor,
                    ForceMode.Acceleration);

            // Forward input can reel in slightly, increasing swing energy without teleporting.
            if (moveInput.y > 0.25f && ropeLength > 5f)
                ropeLength = Mathf.Max(5f, ropeLength - WebReelSpeed * Time.fixedDeltaTime);
            else if (moveInput.y < -0.65f)
                ropeLength = Mathf.Min(65f, ropeLength + WebReelSpeed * 0.55f * Time.fixedDeltaTime);
        }

        private void ConstrainRope()
        {
            Vector3 chest = body.position + Vector3.up;
            Vector3 offset = chest - anchor;
            float distance = offset.magnitude;
            if (distance <= ropeLength || distance < 0.001f) return;

            Vector3 radial = offset / distance;
            float excess = distance - ropeLength;

            // Correct positional stretch, then remove only outward radial velocity.
            body.position -= radial * excess;
            float outwardSpeed = Vector3.Dot(body.velocity, radial);
            if (outwardSpeed > 0f)
                body.velocity -= radial * outwardSpeed;
        }

        private void UpdateRopeVisual()
        {
            if (!rope) return;
            rope.SetPosition(0, transform.position + Vector3.up * 1.25f);
            rope.SetPosition(1, anchor);
        }

        private void OnDestroy()
        {
            if (rope != null)
                Destroy(rope.gameObject);
        }
    }
}