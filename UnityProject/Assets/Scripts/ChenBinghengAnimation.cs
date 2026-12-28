using UnityEngine;

namespace ChubbySpider
{
    /// <summary>
    /// Procedural animation controller for the current character blockout.
    /// Named limb objects are joint pivots; replace this layer with a skinned Animator
    /// once the final rigged character asset is imported.
    /// </summary>
    public sealed class ChenBinghengAnimation : MonoBehaviour
    {
        private SpiderMotor motor;
        private Rigidbody body;
        private Transform torso, belly, head, armL, armR, legL, legR;
        private Quaternion armLBase, armRBase, legLBase, legRBase, torsoBaseRotation, headBaseRotation;
        private Vector3 torsoBasePosition, torsoBaseScale, bellyBaseScale;
        private float phase;
        private float attackBlend;
        private float dodgeLean;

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
            if (torso)
            {
                torsoBasePosition = torso.localPosition;
                torsoBaseScale = torso.localScale;
                torsoBaseRotation = torso.localRotation;
            }
            if (belly) bellyBaseScale = belly.localScale;
            if (head) headBaseRotation = head.localRotation;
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
            bool grounded = Physics.Raycast(transform.position + Vector3.up * 0.35f,
                Vector3.down, 0.95f, ~0, QueryTriggerInteraction.Ignore);
            bool swinging = motor != null && motor.IsSwinging;
            bool dodging = motor != null && motor.IsDodging;
            bool attacking = motor != null && motor.IsAttacking;
            bool airborne = !grounded;

            phase += dt * Mathf.Lerp(2f, 11f, Mathf.Clamp01(horizontalSpeed / 9f));
            attackBlend = Mathf.MoveTowards(attackBlend, attacking ? 1f : 0f, dt * (attacking ? 9f : 5f));
            dodgeLean = Mathf.MoveTowards(dodgeLean, dodging ? 1f : 0f, dt * (dodging ? 12f : 5f));

            float armLAngle = 0f, armRAngle = 0f, legLAngle = 0f, legRAngle = 0f;
            float lean = 0f;
            float roll = 0f;

            if (dodging)
            {
                // Compact tuck and side roll while the motor supplies the dodge impulse.
                armLAngle = -38f;
                armRAngle = -52f;
                legLAngle = 42f;
                legRAngle = 58f;
                lean = -16f;
                roll = Mathf.Sign(velocity.x == 0f ? 1f : velocity.x) * 22f;
            }
            else if (swinging)
            {
                armLAngle = -78f;
                armRAngle = -78f;
                legLAngle = 30f + Mathf.Sin(phase * 1.3f) * 10f;
                legRAngle = 30f - Mathf.Sin(phase * 1.3f) * 10f;
                lean = -15f;
            }
            else if (airborne)
            {
                if (velocity.y > 0.5f)
                {
                    armLAngle = -42f; armRAngle = -42f;
                    legLAngle = 32f; legRAngle = 32f;
                    lean = -10f;
                }
                else
                {
                    armLAngle = -18f; armRAngle = -18f;
                    legLAngle = -22f; legRAngle = -22f;
                    lean = 14f;
                }
            }
            else if (horizontalSpeed > 0.8f)
            {
                float swing = Mathf.Sin(phase) * Mathf.Lerp(14f, 38f, Mathf.Clamp01(horizontalSpeed / 8f));
                armLAngle = swing;
                armRAngle = -swing;
                legLAngle = -swing * 0.9f;
                legRAngle = swing * 0.9f;
                lean = Mathf.Clamp(horizontalSpeed * 1.15f, 0f, 12f);
            }

            // A short right-arm web strike layered over the current locomotion pose.
            armRAngle += -82f * attackBlend;
            armLAngle += -12f * attackBlend;

            if (torso)
            {
                float bob = grounded && horizontalSpeed > 0.8f
                    ? Mathf.Abs(Mathf.Sin(phase * 2f)) * 0.055f : 0f;
                torso.localPosition = torsoBasePosition + Vector3.up * bob;
                torso.localRotation = Quaternion.Slerp(torso.localRotation,
                    torsoBaseRotation * Quaternion.Euler(lean, 0f, roll), dt * 11f);
                float breathe = Mathf.Sin(Time.time * 2.1f) * 0.012f;
                torso.localScale = new Vector3(torsoBaseScale.x, torsoBaseScale.y + breathe, torsoBaseScale.z);
            }

            if (belly)
            {
                float breathe = Mathf.Sin(Time.time * 2.1f) * 0.014f;
                belly.localScale = new Vector3(bellyBaseScale.x, bellyBaseScale.y + breathe, bellyBaseScale.z);
            }

            if (armL) armL.localRotation = Quaternion.Slerp(armL.localRotation,
                armLBase * Quaternion.Euler(armLAngle, 0f, -8f), dt * 13f);
            if (armR) armR.localRotation = Quaternion.Slerp(armR.localRotation,
                armRBase * Quaternion.Euler(armRAngle, 0f, 8f), dt * 13f);
            if (legL) legL.localRotation = Quaternion.Slerp(legL.localRotation,
                legLBase * Quaternion.Euler(legLAngle, 0f, 0f), dt * 13f);
            if (legR) legR.localRotation = Quaternion.Slerp(legR.localRotation,
                legRBase * Quaternion.Euler(legRAngle, 0f, 0f), dt * 13f);

            if (head)
            {
                Quaternion headPose = headBaseRotation * Quaternion.Euler(
                    swinging || airborne ? -lean * 0.25f : dodging ? 10f : 0f, 0f, roll * 0.25f);
                head.localRotation = Quaternion.Slerp(head.localRotation, headPose, dt * 6f);
            }
        }
    }
}