using UnityEngine;

namespace ChubbySpider
{
    /// <summary>First playable, non-graphic boss encounter prototype for CXY终结者.</summary>
    public sealed class CombatDirector : MonoBehaviour
    {
        public Transform Player;
        public float PlayerHealth { get; private set; } = 100f;
        public float BossHealth { get; private set; } = 300f;
        public int BossPhase { get; private set; } = 1;
        public string CombatStatus { get; private set; } = "接近 CXY终结者";
        public bool EncounterActive { get; private set; }

        private Transform boss;
        private Renderer bossRenderer;
        private float attackTimer = 2.5f;
        private float telegraphTimer;
        private float hitCooldown;
        private float attackCooldown;
        private bool telegraphing;
        private bool defeated;
        private Material bossMat;

        private void Start()
        {
            if (Player == null) return;
            var root = new GameObject("Boss_CXY_Terminator");
            root.transform.position = new Vector3(0f, 1.45f, 38f);
            boss = root.transform;
            bossMat = MakeMat(new Color(0.16f, 0.19f, 0.25f), 0.48f);
            MakePart(root.transform, PrimitiveType.Capsule, "CXY_Armor", new Vector3(0, 0, 0), new Vector3(1.25f, 1.5f, 0.85f), bossMat);
            MakePart(root.transform, PrimitiveType.Sphere, "CXY_Core", new Vector3(0, 0.2f, -0.48f), new Vector3(0.52f, 0.52f, 0.18f), MakeMat(new Color(0.8f, 0.12f, 0.16f), 0.7f));
            MakePart(root.transform, PrimitiveType.Sphere, "CXY_Head", new Vector3(0, 1.12f, 0), new Vector3(0.7f, 0.72f, 0.68f), bossMat);
            MakePart(root.transform, PrimitiveType.Cube, "CXY_Shoulder_L", new Vector3(-0.9f, 0.55f, 0), new Vector3(0.6f, 0.55f, 0.8f), bossMat);
            MakePart(root.transform, PrimitiveType.Cube, "CXY_Shoulder_R", new Vector3(0.9f, 0.55f, 0), new Vector3(0.6f, 0.55f, 0.8f), bossMat);
            var collider = root.AddComponent<CapsuleCollider>();
            collider.height = 3.0f;
            collider.radius = 0.8f;
            collider.center = Vector3.zero;
            root.AddComponent<Rigidbody>().isKinematic = true;
            EncounterActive = true;
            CombatStatus = "CXY终结者出现！靠近后点击攻击";
        }

        private void Update()
        {
            if (!EncounterActive || defeated || Player == null || boss == null) return;
            hitCooldown -= Time.deltaTime;
            attackCooldown -= Time.deltaTime;
            float distance = Vector3.Distance(Player.position, boss.position);
            Vector3 flat = Player.position - boss.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.1f)
                boss.rotation = Quaternion.Slerp(boss.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 3f);

            if (BossHealth <= 150f && BossPhase == 1)
            {
                BossPhase = 2;
                bossMat.color = new Color(0.32f, 0.08f, 0.12f);
                CombatStatus = "CXY终结者进入第二阶段！";
                attackTimer = 1.1f;
            }

            if (telegraphing)
            {
                telegraphTimer -= Time.deltaTime;
                float pulse = 1f + Mathf.Sin(Time.time * 18f) * 0.08f;
                boss.localScale = Vector3.one * pulse;
                if (telegraphTimer <= 0f)
                {
                    telegraphing = false;
                    boss.localScale = Vector3.one;
                    if (distance < (BossPhase == 2 ? 7.5f : 6f) && hitCooldown <= 0f)
                    {
                        PlayerHealth = Mathf.Max(0f, PlayerHealth - (BossPhase == 2 ? 18f : 12f));
                        hitCooldown = 1.2f;
                        CombatStatus = "受到冲击波影响！拉开距离";
                    }
                    attackTimer = BossPhase == 2 ? 2.0f : 3.1f;
                }
            }
            else if (attackTimer > 0f) attackTimer -= Time.deltaTime;
            else
            {
                telegraphing = true;
                telegraphTimer = BossPhase == 2 ? 0.65f : 0.95f;
                CombatStatus = BossPhase == 2 ? "警告：CXY领域冲击！" : "警告：CXY冲击波！";
            }

            if (PlayerHealth <= 0f) CombatStatus = "体力耗尽 · 暂时撤离并重新整备";
        }

        public void PlayerAttack()
        {
            if (!EncounterActive || defeated || Player == null || boss == null || attackCooldown > 0f) return;
            float distance = Vector3.Distance(Player.position, boss.position);
            if (distance > 5.5f)
            {
                CombatStatus = "距离太远 · 靠近 CXY终结者";
                return;
            }
            BossHealth = Mathf.Max(0f, BossHealth - 24f);
            attackCooldown = 0.48f;
            CombatStatus = "蛛丝冲击命中！";
            if (BossHealth <= 0f)
            {
                defeated = true;
                CombatStatus = "胜利！CXY终结者已被击败";
                boss.gameObject.SetActive(false);
            }
        }

        private void OnGUI()
        {
            if (!EncounterActive) return;
            GUI.color = Color.white;
            GUI.Box(new Rect(Screen.width * 0.5f - 145, 12, 290, 62), "CXY终结者  ·  阶段 " + BossPhase);
            GUI.Box(new Rect(Screen.width * 0.5f - 130, 43, 260, 14), "");
            GUI.color = new Color(0.78f, 0.12f, 0.16f);
            GUI.DrawTexture(new Rect(Screen.width * 0.5f - 126, 46, 252f * (BossHealth / 300f), 8), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(18, 96, 220, 24), "体力 " + Mathf.CeilToInt(PlayerHealth) + "%");
            GUI.Label(new Rect(18, 120, Screen.width - 36, 28), CombatStatus);
        }

        private static GameObject MakePart(Transform parent, PrimitiveType type, string partName, Vector3 pos, Vector3 scale, Material mat)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = pos;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = mat;
            Collider c = part.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
            return part;
        }

        private static Material MakeMat(Color color, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }
    }
}