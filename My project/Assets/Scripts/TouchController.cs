using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchController : MonoBehaviour
{
    private PlayerController player;

    // ボタン状態
    private bool leftPressed;
    private bool rightPressed;
    private bool jumpHeld;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (player == null) return;

        float move = 0f;
        if (leftPressed) move = -1f;
        if (rightPressed) move = 1f;
        player.SetTouchMove(move);
        player.SetTouchJumpHeld(jumpHeld);
    }

    // --- UIボタンから呼ばれるメソッド ---

    public void OnLeftDown() { leftPressed = true; }
    public void OnLeftUp() { leftPressed = false; }
    public void OnRightDown() { rightPressed = true; }
    public void OnRightUp() { rightPressed = false; }
    public void OnJumpDown() { player?.TouchJump(); }

    void OnGUI()
    {
        // スマホ or WebGLでタッチボタンを表示
        if (!IsTouchDevice()) return;

        float btnW = Screen.width * 0.12f;
        float btnH = Screen.height * 0.15f;
        float margin = Screen.width * 0.02f;
        float bottomY = Screen.height - btnH - margin;

        GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
        btnStyle.fontSize = (int)(btnH * 0.5f);
        btnStyle.fontStyle = FontStyle.Bold;
        btnStyle.alignment = TextAnchor.MiddleCenter;

        // 左ボタン
        Rect leftRect = new Rect(margin, bottomY, btnW, btnH);
        // 右ボタン
        Rect rightRect = new Rect(margin + btnW + margin, bottomY, btnW, btnH);
        // ジャンプボタン
        Rect jumpRect = new Rect(Screen.width - btnW - margin, bottomY, btnW, btnH);

        // タッチ入力の処理
        leftPressed = false;
        rightPressed = false;
        jumpHeld = false;

        foreach (var touch in Touch.activeTouches)
        {
            Vector2 pos = touch.screenPosition;
            pos.y = Screen.height - pos.y; // GUI座標に変換

            if (leftRect.Contains(pos))
                leftPressed = true;
            if (rightRect.Contains(pos))
                rightPressed = true;
            if (jumpRect.Contains(pos))
            {
                jumpHeld = true;
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                    player?.TouchJump();
            }
        }

        // マウスでもテスト可能
        var mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 mousePos = new Vector2(mouse.position.x.ReadValue(), Screen.height - mouse.position.y.ReadValue());
            if (mouse.leftButton.isPressed)
            {
                if (leftRect.Contains(mousePos)) leftPressed = true;
                if (rightRect.Contains(mousePos)) rightPressed = true;
                if (jumpRect.Contains(mousePos)) jumpHeld = true;
            }
            if (mouse.leftButton.wasPressedThisFrame && jumpRect.Contains(mousePos))
                player?.TouchJump();
        }

        // ボタン描画
        Color origBg = GUI.backgroundColor;

        GUI.backgroundColor = leftPressed ? new Color(0.5f, 0.5f, 0.5f, 0.8f) : new Color(0.2f, 0.2f, 0.2f, 0.6f);
        GUI.Button(leftRect, "<", btnStyle);

        GUI.backgroundColor = rightPressed ? new Color(0.5f, 0.5f, 0.5f, 0.8f) : new Color(0.2f, 0.2f, 0.2f, 0.6f);
        GUI.Button(rightRect, ">", btnStyle);

        GUI.backgroundColor = new Color(0.9f, 0.2f, 0.2f, 0.7f);
        GUI.Button(jumpRect, "^", btnStyle);

        GUI.backgroundColor = origBg;
    }

    bool IsTouchDevice()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        return true;
        #elif UNITY_IOS || UNITY_ANDROID
        return true;
        #else
        return UnityEngine.InputSystem.Touchscreen.current != null;
        #endif
    }
}
