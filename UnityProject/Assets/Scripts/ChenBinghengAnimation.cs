using UnityEngine;

namespace ChubbySpider
{
    /// <summary>
    /// Lightweight procedural animation layer for the first character blockout.
    /// It drives the existing limb meshes from real movement state; replace with
    /// a skinned Animator Controller when the final rigged character is available.
    /// </summary>
    public sealed class ChenBinghengAnimation : MonoBehaviour
    {
        private SpiderMotor motor;
        private Rigidbody body;
        private Transform torso, belly, head, armL, armR, legL, legR;
        private Quaternion armLBase, armRBase, legLBase, legRBase;
        private Vector3 torsoBase;
        private float phase;

        private void Start()
        {
            motor = GetComponent<SpiderMotor>();
            body = GetComponent<Rigidbody>();
            torso = Find("Suit_Torso");
            belly = Find("Round_Belly");
            head = Find("Bald_Head");
            armL = Find("Arm_L");
            armR = Find("Arm_R");
            legL = Find("Leg_L");
            legR = Find("Leg_R");

            if (armL) armLBase = armL.localRotation;
            if (armR) armRBase = armR.localRotation;
            if (legL) legLBase = legL.localRotation;
            if (legR) legRBase = legR.localRotation;
            if (torso) torsoBase = torso.localPosition;
        }

        private Transform Find(string childName)
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            foreach (Transform item in all)
                if (item.name == childName) return item;
            return null;
        }

        private void LateUpdate()
        {
            if (body == null) return;
            float dt = Time.deltaTime;
            Vector3 velocity = body.velocity;
            float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.12f,
                Vector3.down, 0.30f, ~0, QueryTriggerInteraction.Ignore);
            bool swinging = motor != null && motor.IsSwinging;
            bool airborne = !grounded;

            phase += dt * Mathf.Lerp(2f, 11f, Mathf.Clamp01(horizontalSpeed / 9f));

            float armLAngle = 0f, armRAngle = 0f, legLAngle = 0f, legRAngle = 0f;
            float lean = 0f;

            if (swinging)
            {
                // Reach upward with the web-shooting arm and tuck the legs.
                armLAngle = -72f;
                armRAngle = -72f;
                legLAngle = 24f + Mathf.Sin(phase * 1.3f) * 8f;
                legRAngle = 24f - Mathf.Sin(phase * 1.3f) * 8f;
                lean = -12f;
            }
            else if (airborne)
            {
                if (velocity.y > 0.5f)
                {
                    armLAngle = -38f; armRAngle = -38f;
                    legLAngle = 28f; legRAngle = 28f;
                    lean = -8f;
                }
                else
                {
                    armLAngle = -18f; armRAngle = -18f;
                    legLAngle = -18f; legRAngle = -18f;
                    lean = 12f;
                }
            }
            else if (horizontalSpeed > 0.8f)
            {
                float swing = Mathf.Sin(phase) * Mathf.Lerp(12f, 34f, Mathf.Clamp01(horizontalSpeed / 8f));
                armLAngle = swing;
                armRAngle = -swing;
                legLAngle = -swing * 0.85f;
                legRAngle = swing * 0.85f;
                lean = Mathf.Clamp(horizontalSpeed * 1.2f, 0f, 10f);
            }
            else
            {
                float breathe = Mathf.Sin(Time.time * 2.1f);
                if (torso) torso.localScale = new Vector3(1.22f, 1.03f + breathe * 0.012f, 0.78f);
                if (belly) belly.localScale = new Vector3(1.27f, 0.86f + breathe * 0.014f, 0.82f);
            }

            if (torso)
            {
                torso.localPosition = torsoBase + Vector3.up *
                    ((grounded && horizontalSpeed > 0.8f) ? Mathf.Abs(Mathf.Sin(phase * 2f)) * 0.045f : 0f);
                if (swinging || airborne || horizontalSpeed > 0.8f)
                    torso.localRotation = Quaternion.Euler(lean, 0f, 0f);
                else
                    torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.identity, dt * 5f);
            }

            if (armL) armL.localRotation = armLBase * Quaternion.Euler(armLAngle, 0f, -8f);
            if (armR) armR.localRotation = armRBase * Quaternion.Euler(armRAngle, 0f, 8f);
            if (legL) legL.localRotation = legLBase * Quaternion.Euler(legLAngle, 0f, 0f);
            if (legR) legR.localRotation = legRBase * Quaternion.Euler(legRAngle, 0f, 0f);
            if (head && (swinging || airborne))
                head.localRotation = Quaternion.Slerp(head.localRotation,
                    Quaternion.Euler(-lean * 0.25f, 0f, 0f), dt * 4f);
            else if (head)
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.identity, dt * 4f);
        }
    }
}