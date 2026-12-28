using UnityEngine;

namespace ChubbySpider
{
    public sealed class TouchHUD : MonoBehaviour
    {
        public SpiderMotor Motor;
        public FollowCamera CameraRig;
        private int stickFinger = -1;
        private int lookFinger = -1;
        private Vector2 stickOrigin;
        private Vector2 stickValue;
        private GUIStyle buttonStyle;
        private GUIStyle labelStyle;
        private bool paused;

        private Rect StickRect => new Rect(18, Screen.height - 205, 190, 190);
        private Rect WebRect => new Rect(Screen.width - 214, Screen.height - 154, 94, 58);
        private Rect ReleaseRect => new Rect(Screen.width - 110, Screen.height - 154, 94, 58);
        private Rect BoostRect => new Rect(Screen.width - 214, Screen.height - 88, 94, 58);
        private Rect JumpRect => new Rect(Screen.width - 110, Screen.height - 88, 94, 58);

        private void Update()
        {
            if (paused) return;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began)
                {
                    if (StickRect.Contains(t.position) && stickFinger == -1)
                    {
                        stickFinger = t.fingerId;
                        stickOrigin = t.position;
                        stickValue = Vector2.zero;
                    }
                    else if (IsAction(t.position, WebRect)) Motor?.FireWeb();
                    else if (IsAction(t.position, ReleaseRect)) Motor?.ReleaseWeb();
                    else if (IsAction(t.position, BoostRect)) Motor?.Boost();
                    else if (IsAction(t.position, JumpRect)) Motor?.Jump();
                    else if (t.position.x > Screen.width * 0.48f && lookFinger == -1)
                    {
                        lookFinger = t.fingerId;
                        CameraRig?.BeginLook();
                    }
                }
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    if (t.fingerId == stickFinger)
                    {
                        Vector2 d = t.position - stickOrigin;
                        stickValue = Vector2.ClampMagnitude(d / 62f, 1f);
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

        private bool IsAction(Vector2 p, Rect topLeftRect)
        {
            Rect r = new Rect(topLeftRect.x, Screen.height - topLeftRect.y - topLeftRect.height, topLeftRect.width, topLeftRect.height);
            return r.Contains(p);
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
            if (GUI.Button(new Rect(Screen.width - 72, 12, 58, 48), "Ⅱ", buttonStyle)) paused = !paused;
            DrawJoystick();
            DrawButton(WebRect, "射蛛丝");
            DrawButton(ReleaseRect, "松开");
            DrawButton(BoostRect, "加速");
            DrawButton(JumpRect, "跳跃");
            if (paused)
            {
                GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 110, 300, 220), "游戏暂停");
                if (GUI.Button(new Rect(Screen.width / 2 - 105, Screen.height / 2 - 45, 210, 48), "继续游戏", buttonStyle)) paused = false;
                if (GUI.Button(new Rect(Screen.width / 2 - 105, Screen.height / 2 + 15, 210, 48), "返回主界面", buttonStyle)) { paused = false; }
            }
        }

        private void DrawButton(Rect rect, string title)
        {
            Rect guiRect = new Rect(rect.x, Screen.height - rect.y - rect.height, rect.width, rect.height);
            GUI.Box(guiRect, title, buttonStyle);
        }

        private void DrawJoystick()
        {
            Vector2 c = new Vector2(StickRect.x + StickRect.width / 2, Screen.height - StickRect.y - StickRect.height / 2);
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
