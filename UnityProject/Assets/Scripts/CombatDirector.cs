using UnityEngine;

namespace ChubbySpider
{
    /// <summary>Boss encounter prototype with readable telegraphs and distinct CXY skills.</summary>
    public sealed class CombatDirector : MonoBehaviour
    {
        private enum SkillState { Idle, TelegraphShockwave, Shockwave, TelegraphDash, Dashing, TelegraphDomain, Domain, TelegraphUltimate, Ultimate }

        public Transform Player;
        public float PlayerHealth { get; private set; } = 100f;
        public float BossHealth { get; private set; } = 300f;
        public int BossPhase { get; private set; } = 1;
        public string CombatStatus { get; private set; } = "接近 CXY终结者";
        public bool EncounterActive { get; private set; }

        private Transform boss;
        private Transform core;
        private Renderer coreRenderer;
        private Material bossMat;
        private Material coreMat;
        private SpiderMotor playerMotor;
        private LineRenderer waveLine;
        private SkillState skillState = SkillState.Idle;
        private float skillTimer = 2.5f;
        private float stateTimer;
        private float attackCooldown;
        private float damageCooldown;
        private float waveRadius;
        private float waveMaxRadius;
        private bool waveHit;
        private Vector3 dashTarget;
        private bool defeated;
        private int phaseTwoSkillIndex;

        private void Start()
        {
            if (Player == null) return;
            playerMotor = Player.GetComponent<SpiderMotor>();
            var root = new GameObject("Boss_CXY_Terminator");
            root.transform.position = new Vector3(0f, 1.45f, 38f);
            boss = root.transform;
            bossMat = MakeMat(new Color(0.16f, 0.19f, 0.25f), 0.48f);
            coreMat = MakeMat(new Color(0.8f, 0.12f, 0.16f), 0.7f);
            MakePart(root.transform, PrimitiveType.Capsule, "CXY_Armor", Vector3.zero, new Vector3(1.25f, 1.5f, 0.85f), bossMat);
            core = MakePart(root.transform, PrimitiveType.Sphere, "CXY_Core", new Vector3(0, 0.2f, -0.48f), new Vector3(0.52f, 0.52f, 0.18f), coreMat).transform;
            MakePart(root.transform, PrimitiveType.Sphere, "CXY_Head", new Vector3(0, 1.12f, 0), new Vector3(0.7f, 0.72f, 0.68f), bossMat);
            MakePart(root.transform, PrimitiveType.Cube, "CXY_Shoulder_L", new Vector3(-0.9f, 0.55f, 0), new Vector3(0.6f, 0.55f, 0.8f), bossMat);
            MakePart(root.transform, PrimitiveType.Cube, "CXY_Shoulder_R", new Vector3(0.9f, 0.55f, 0), new Vector3(0.6f, 0.55f, 0.8f), bossMat);
            var collider = root.AddComponent<CapsuleCollider>();
            collider.height = 3.0f;
            collider.radius = 0.8f;
            root.AddComponent<Rigidbody>().isKinematic = true;
            CreateWaveLine();
            EncounterActive = false;
            CombatStatus = "任务：穿过城市，前往 CXY 区域";
        }

        private void Update()
        {
            if (defeated || Player == null || boss == null) return;
            if (!EncounterActive)
            {
                if (Vector3.Distance(Player.position, boss.position) <= 30f)
                {
                    EncounterActive = true;
                    CombatStatus = "CXY终结者出现！靠近后点击攻击";
                }
                else return;
            }
            float dt = Time.deltaTime;
            attackCooldown = Mathf.Max(0f, attackCooldown - dt);
            damageCooldown = Mathf.Max(0f, damageCooldown - dt);
            Vector3 toPlayer = Player.position - boss.position;
            Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
            if (flat.sqrMagnitude > 0.1f)
                boss.rotation = Quaternion.Slerp(boss.rotation, Quaternion.LookRotation(flat), dt * 3f);

            AnimateBoss(dt);
            if (BossHealth <= 150f && BossPhase == 1) EnterPhaseTwo();

            stateTimer -= dt;
            switch (skillState)
            {
                case SkillState.Idle:
                    skillTimer -= dt;
                    if (skillTimer <= 0f) BeginNextSkill();
                    break;
                case SkillState.TelegraphShockwave:
                    if (stateTimer <= 0f) StartShockwave(BossPhase == 2 ? 13f : 9f, BossPhase == 2 ? 20f : 13f, false);
                    break;
                case SkillState.Shockwave:
                    UpdateShockwave(dt, BossPhase == 2 ? 0.95f : 0.8f, BossPhase == 2 ? 20f : 13f);
                    break;
                case SkillState.TelegraphDash:
                    if (stateTimer <= 0f)
                    {
                        dashTarget = Player.position;
                        Vector3 dashDir = dashTarget - boss.position;
                        dashDir.y = 0f;
                        if (dashDir.sqrMagnitude > 0.01f) dashTarget += dashDir.normalized * 2.5f;
                        skillState = SkillState.Dashing;
                        stateTimer = 0.52f;
                        CombatStatus = "CXY突进！横向移动躲避";
                    }
                    break;
                case SkillState.Dashing:
                    boss.position = Vector3.MoveTowards(boss.position, new Vector3(dashTarget.x, boss.position.y, dashTarget.z), dt * 23f);
                    if (stateTimer <= 0f)
                    {
                        if (Vector3.Distance(Player.position, boss.position) < 3.8f) DamagePlayer(19f, "被CXY突进波及！");
                        skillState = SkillState.Idle;
                        skillTimer = 1.5f;
                    }
                    break;
                case SkillState.TelegraphDomain:
                    if (stateTimer <= 0f)
                    {
                        skillState = SkillState.Domain;
                        stateTimer = 3.2f;
                        if (playerMotor != null) playerMotor.ApplyWebInterference(3.2f);
                        if (Vector3.Distance(Player.position, boss.position) < 13f)
                            DamagePlayer(9f, "CXY领域压制！蛛丝暂时失效");
                        CombatStatus = "CXY领域压制 · 蛛丝干扰中";
                    }
                    break;
                case SkillState.Domain:
                    if (stateTimer <= 0f)
                    {
                        skillState = SkillState.Idle;
                        skillTimer = 1.8f;
                        CombatStatus = "领域解除 · 蛛丝控制恢复";
                    }
                    break;
                case SkillState.TelegraphUltimate:
                    if (stateTimer <= 0f)
                        StartShockwave(19f, 25f, true);
                    break;
                case SkillState.Ultimate:
                    UpdateShockwave(dt, 1.25f, 25f);
                    break;
            }

            if (PlayerHealth <= 0f)
                CombatStatus = "体力耗尽 · 暂时撤离并重新整备";
        }

        private void BeginNextSkill()
        {
            if (BossPhase == 1)
            {
                skillState = SkillState.TelegraphShockwave;
                stateTimer = 0.9f;
                CombatStatus = "警告：CXY冲击波蓄力！准备闪避";
                return;
            }

            int pick = phaseTwoSkillIndex++ % 4;
            if (pick == 0)
            {
                skillState = SkillState.TelegraphDash;
                stateTimer = 0.72f;
                CombatStatus = "警告：CXY正在锁定并准备突进！";
            }
            else if (pick == 1)
            {
                skillState = SkillState.TelegraphShockwave;
                stateTimer = 0.8f;
                CombatStatus = "警告：CXY强化冲击波！";
            }
            else if (pick == 2)
            {
                skillState = SkillState.TelegraphDomain;
                stateTimer = 0.85f;
                CombatStatus = "警告：CXY领域压制即将展开！";
            }
            else
            {
                skillState = SkillState.TelegraphUltimate;
                stateTimer = 1.35f;
                CombatStatus = "终极觉醒：CXY核心过载！迅速拉开距离";
            }
        }

        private void StartShockwave(float maxRadius, float duration, bool ultimate)
        {
            waveRadius = 1.5f;
            waveMaxRadius = maxRadius;
            waveHit = false;
            stateTimer = duration;
            skillState = ultimate ? SkillState.Ultimate : SkillState.Shockwave;
            CombatStatus = ultimate ? "CXY终极觉醒 · 大范围冲击波释放" : "CXY冲击波释放！跳跃或拉开距离";
            if (waveLine != null) waveLine.enabled = true;
        }

        private void UpdateShockwave(float dt, float duration, float damage)
        {
            float progress = 1f - Mathf.Clamp01(stateTimer / duration);
            waveRadius = Mathf.Lerp(1.5f, waveMaxRadius, progress);
            DrawWave();
            float distance = Vector3.Distance(
                new Vector3(Player.position.x, 0f, Player.position.z),
                new Vector3(boss.position.x, 0f, boss.position.z));
            if (!waveHit && distance <= waveRadius + 0.8f)
            {
                waveHit = true;
                DamagePlayer(damage, "冲击波命中！注意观察红色预警范围");
            }
            if (stateTimer <= 0f)
            {
                if (waveLine != null) waveLine.enabled = false;
                skillState = SkillState.Idle;
                skillTimer = BossPhase == 2 ? 1.2f : 2.4f;
                if (PlayerHealth > 0f) CombatStatus = "冲击波结束 · 寻找攻击窗口";
            }
        }

        private void CreateWaveLine()
        {
            var go = new GameObject("CXY_Shockwave_Warning_Ring");
            waveLine = go.AddComponent<LineRenderer>();
            waveLine.useWorldSpace = true;
            waveLine.loop = true;
            waveLine.positionCount = 65;
            waveLine.startWidth = 0.22f;
            waveLine.endWidth = 0.22f;
            waveLine.material = new Material(Shader.Find("Sprites/Default"));
            waveLine.startColor = new Color(1f, 0.12f, 0.08f, 0.95f);
            waveLine.endColor = new Color(1f, 0.38f, 0.08f, 0.95f);
            waveLine.enabled = false;
            waveLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private void DrawWave()
        {
            if (waveLine == null) return;
            Vector3 center = new Vector3(boss.position.x, 0.12f, boss.position.z);
            for (int i = 0; i < 65; i++)
            {
                float angle = i / 64f * Mathf.PI * 2f;
                waveLine.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * waveRadius, 0f, Mathf.Sin(angle) * waveRadius));
            }
        }

        private void EnterPhaseTwo()
        {
            BossPhase = 2;
            bossMat.color = new Color(0.32f, 0.08f, 0.12f);
            coreMat.color = new Color(1f, 0.025f, 0.015f);
            if (coreMat.HasProperty("_EmissionColor"))
            {
                coreMat.EnableKeyword("_EMISSION");
                coreMat.SetColor("_EmissionColor", new Color(1f, 0.025f, 0.008f) * 2.8f);
            }
            skillTimer = 1.1f;
            CombatStatus = "CXY终极觉醒！进入第二阶段";
        }

        private void AnimateBoss(float dt)
        {
            if (core != null)
            {
                float pulse = 1f + Mathf.Sin(Time.time * (BossPhase == 2 ? 9f : 4f)) * (BossPhase == 2 ? 0.16f : 0.07f);
                core.localScale = new Vector3(0.52f, 0.52f, 0.18f) * pulse;
            }
            if (boss != null && skillState != SkillState.Dashing)
            {
                Vector3 p = boss.position;
                p.y = 1.45f + Mathf.Sin(Time.time * 2.1f) * 0.08f;
                boss.position = Vector3.Lerp(boss.position, p, dt * 5f);
            }
        }

        private void DamagePlayer(float amount, string message)
        {
            if (damageCooldown > 0f || PlayerHealth <= 0f) return;
            if (playerMotor != null && playerMotor.IsDodging)
            {
                CombatStatus = "完美闪避！没有受到伤害";
                return;
            }
            PlayerHealth = Mathf.Max(0f, PlayerHealth - amount);
            damageCooldown = 0.85f;
            CombatStatus = message;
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
            if (playerMotor != null) playerMotor.TriggerAttackAnimation();
            CombatStatus = "蛛丝冲击命中！";
            if (BossHealth <= 0f)
            {
                defeated = true;
                EncounterActive = false;
                if (waveLine != null) waveLine.enabled = false;
                CombatStatus = "胜利！CXY终结者已被击败";
                boss.gameObject.SetActive(false);
            }
        }

        private void OnGUI()
        {
            if (!EncounterActive && !defeated)
            {
                GUI.color = Color.white;
                GUI.Label(new Rect(18, 96, Screen.width - 36, 32), "主线任务：穿过城市，前往 CXY 区域");
                return;
            }
            GUI.color = Color.white;
            GUI.Box(new Rect(Screen.width * 0.5f - 145, 12, 290, 62), "CXY终结者  ·  阶段 " + BossPhase);
            GUI.Box(new Rect(Screen.width * 0.5f - 130, 43, 260, 14), "");
            GUI.color = new Color(0.78f, 0.12f, 0.16f);
            GUI.DrawTexture(new Rect(Screen.width * 0.5f - 126, 46, 252f * (BossHealth / 300f), 8), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(18, 96, 220, 24), "体力 " + Mathf.CeilToInt(PlayerHealth) + "%");
            GUI.Label(new Rect(18, 120, Screen.width - 36, 42), CombatStatus);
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

        private void OnDestroy()
        {
            if (waveLine != null) Destroy(waveLine.gameObject);
        }
    }
}