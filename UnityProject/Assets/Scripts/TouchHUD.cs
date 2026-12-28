using UnityEngine;

namespace ChubbySpider
{
    public sealed class TouchHUD : MonoBehaviour
    {
        public SpiderMotor Motor;
        public FollowCamera CameraRig;
        public CombatDirector Combat;
        private int stickFinger = -1;
        private int lookFinger = -1;
        private Vector2 stickOrigin;
        private Vector2 stickValue;
        private GUIStyle buttonStyle;
        private GUIStyle labelStyle;
        private bool paused = true;
        private bool started;
        private bool showSettings;
        private float lookSensitivity = 0.12f;

        private Rect StickRect => new Rect(18, Screen.height - 205, 190, 190);
        private Rect WebRect => new Rect(Screen.width - 214, Screen.height - 154, 94, 58);
        private Rect ReleaseRect => new Rect(Screen.width - 110, Screen.height - 154, 94, 58);
        private Rect BoostRect => new Rect(Screen.width - 214, Screen.height - 88, 94, 58);
        private Rect JumpRect => new Rect(Screen.width - 110, Screen.height - 88, 94, 58);
        private Rect AttackRect => new Rect(Screen.width - 110, Screen.height - 220, 94, 58);
        private Rect DodgeRect => new Rect(Screen.width - 110, Screen.height - 286, 94, 58);

        private void Awake()
        {
            paused = true;
            Time.timeScale = 0f;
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                paused = true;
                Time.timeScale = 0f;
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (paused || !started || showSettings)
            {
                stickFinger = -1; lookFinger = -1; stickValue = Vector2.zero;
                Motor?.SetMove(Vector2.zero); CameraRig?.EndLook();
                return;
            }
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                Vector2 guiPosition = new Vector2(t.position.x, Screen.height - t.position.y);
                if (t.phase == TouchPhase.Began)
                {
                    if (InsideStickCircle(guiPosition) && stickFinger == -1)
                    {
                        stickFinger = t.fingerId;
                        stickOrigin = guiPosition;
                        stickValue = Vector2.zero;
                    }
                    else if (IsAction(guiPosition, WebRect)) Motor?.FireWeb();
                    else if (IsAction(guiPosition, ReleaseRect)) Motor?.ReleaseWeb();
                    else if (IsAction(guiPosition, BoostRect)) Motor?.Boost();
                    else if (IsAction(guiPosition, JumpRect)) Motor?.Jump();
                    else if (IsAction(guiPosition, AttackRect)) Combat?.PlayerAttack();
                    else if (IsAction(guiPosition, DodgeRect)) Motor?.Dodge();
                    else if (guiPosition.x > Screen.width * 0.48f && guiPosition.y < Screen.height - 72 && lookFinger == -1)
                    {
                        lookFinger = t.fingerId;
                        CameraRig?.BeginLook();
                    }
                }
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    if (t.fingerId == stickFinger)
                    {
                        Vector2 d = guiPosition - stickOrigin;
                        stickValue = Vector2.ClampMagnitude(new Vector2(d.x, -d.y) / 62f, 1f);
                        Motor?.SetMove(stickValue);
                    }
                    else if (t.fingerId == lookFinger)
                    {
                        CameraRig?.Look(t.deltaPosition);
                    }
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    if (t.fingerId == stickFinger)
                    {
                        stickFinger = -1; stickValue = Vector2.zero; Motor?.SetMove(Vector2.zero);
                    }
                    if (t.fingerId == lookFinger)
                    {
                        lookFinger = -1; CameraRig?.EndLook();
                    }
                }
            }
        }

        private bool InsideStickCircle(Vector2 p)
        {
            Vector2 center = new Vector2(StickRect.x + StickRect.width * 0.5f, StickRect.y + StickRect.height * 0.5f);
            return Vector2.Distance(p, center) <= 82f;
        }

        private bool IsAction(Vector2 p, Rect topLeftRect)
        {
            return topLeftRect.Contains(p);
        }

        private void OnGUI()
        {
            if (buttonStyle == null)
            {
                buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
                labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, normal = { textColor = Color.white } };
            }
            GUI.Label(new Rect(18, 12, 360, 30), "胖蛛侠 · Unity 重制原型", labelStyle);
            GUI.Label(new Rect(18, 42, 300, 25), Motor ? Motor.Status : "初始化中", labelStyle);
            GUI.Label(new Rect(18, 68, 220, 25), "浪气值 " + (Motor ? Mathf.RoundToInt(Motor.Rage) : 0) + "%", labelStyle);
            if (!started)
            {
                GUI.Box(new Rect(Screen.width / 2 - 170, Screen.height / 2 - 145, 340, 290), "胖蛛侠");
                GUI.Label(new Rect(Screen.width / 2 - 145, Screen.height / 2 - 90, 290, 34), "陈柄亨 · CXY终结者", labelStyle);
                if (GUI.Button(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 35, 220, 52), "开始游戏", buttonStyle)) { started = true; paused = false; Time.timeScale = 1f; }
                if (GUI.Button(new Rect(Screen.width / 2 - 110, Screen.height / 2 + 30, 220, 48), "设置", buttonStyle)) showSettings = true;
                if (showSettings) DrawSettings();
                return;
            }
            if (GUI.Button(new Rect(Screen.width - 72, 12, 58, 48), "Ⅱ", buttonStyle)) { paused = !paused; Time.timeScale = paused ? 0f : 1f; }
            DrawJoystick();
            DrawButton(WebRect, "射蛛丝");
            DrawButton(ReleaseRect, "松开");
            DrawButton(BoostRect, "加速");
            DrawButton(JumpRect, "跳跃");
            DrawButton(AttackRect, "蛛丝攻击");
            DrawButton(DodgeRect, "闪避");
            if (paused)
            {
                GUI.Box(new Rect(Screen.width / 2 - 155, Screen.height / 2 - 135, 310, 270), "游戏暂停");
                if (GUI.Button(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 75, 220, 48), "继续游戏", buttonStyle)) { paused = false; Time.timeScale = 1f; }
                if (GUI.Button(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 15, 220, 48), "设置", buttonStyle)) showSettings = true;
                if (GUI.Button(new Rect(Screen.width / 2 - 110, Screen.height / 2 + 45, 220, 48), "返回主界面", buttonStyle)) { started = false; paused = true; Time.timeScale = 0f; }
                if (showSettings) DrawSettings();
            }
        }

        private void DrawSettings()
        {
            GUI.Box(new Rect(Screen.width / 2 - 145, Screen.height / 2 - 95, 290, 190), "设置");
            GUI.Label(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 45, 240, 25), "镜头灵敏度", labelStyle);
            lookSensitivity = GUI.HorizontalSlider(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 10, 220, 25), lookSensitivity, 0.04f, 0.28f);
            if (CameraRig != null) CameraRig.Sensitivity = lookSensitivity;
            if (GUI.Button(new Rect(Screen.width / 2 - 95, Screen.height / 2 + 35, 190, 42), "返回", buttonStyle)) showSettings = false;
        }

        private void DrawButton(Rect rect, string title)
        {
            GUI.Box(rect, title, buttonStyle);
        }

        private void DrawJoystick()
        {
            Vector2 c = new Vector2(StickRect.x + StickRect.width / 2, StickRect.y + StickRect.height / 2);
            GUI.color = new Color(1, 1, 1, 0.25f);
            GUI.DrawTexture(new Rect(c.x - 76, c.y - 76, 152, 152), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Vector2 knob = c + new Vector2(stickValue.x, -stickValue.y) * 48;
            GUI.color = new Color(0.7f, 0.85f, 1f, 0.8f);
            GUI.DrawTexture(new Rect(knob.x - 24, knob.y - 24, 48, 48), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
