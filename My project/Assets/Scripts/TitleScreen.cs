using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TitleScreen : MonoBehaviour
{
    public AudioClip titleBGM;

    private AudioSource bgmSource;
    private float blinkTimer;
    private bool anyKeyPressed;
    private InputAction anyKeyAction;

    private bool bgmStarted;

    void Start()
    {
        // 横画面固定
        Screen.orientation = UnityEngine.ScreenOrientation.LandscapeLeft;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.volume = 0.6f;
        if (titleBGM == null)
            titleBGM = Resources.Load<AudioClip>("TitleBGM");
        if (titleBGM != null)
            bgmSource.clip = titleBGM;

        anyKeyAction = new InputAction("AnyKey", InputActionType.Button);
        anyKeyAction.AddBinding("<Keyboard>/anyKey");
        anyKeyAction.AddBinding("<Mouse>/press");
        anyKeyAction.AddBinding("<Touchscreen>/primaryTouch/press");
        anyKeyAction.AddBinding("<Gamepad>/start");
        anyKeyAction.Enable();
    }

    void OnDisable()
    {
        anyKeyAction?.Disable();
    }

    void Update()
    {
        if (anyKeyPressed) return;

        blinkTimer += Time.deltaTime;

        // 最初の入力でBGM開始
        if (!bgmStarted && anyKeyAction.WasPressedThisFrame())
        {
            bgmStarted = true;
            if (bgmSource.clip != null)
                bgmSource.Play();
            return; // 最初の押下はBGM開始のみ
        }

        // 2回目の入力でゲーム開始
        if (bgmStarted && anyKeyAction.WasPressedThisFrame())
        {
            anyKeyPressed = true;
            bgmSource.Stop();
            SceneManager.LoadScene(1);
        }
    }

    void OnGUI()
    {
        float w = Screen.width;
        float h = Screen.height;

        // 背景（空色）
        GUI.DrawTexture(new Rect(0, 0, w, h), MakeTex(1, 1, new Color(0.4f, 0.7f, 1f)));

        // 地面
        GUI.DrawTexture(new Rect(0, h * 0.75f, w, h * 0.25f), MakeTex(1, 1, new Color(0.3f, 0.7f, 0.2f)));
        GUI.DrawTexture(new Rect(0, h * 0.82f, w, h * 0.18f), MakeTex(1, 1, new Color(0.55f, 0.35f, 0.17f)));

        // 雲（シンプルな白い楕円風）
        DrawCloud(w * 0.15f, h * 0.12f, w * 0.1f);
        DrawCloud(w * 0.55f, h * 0.08f, w * 0.12f);
        DrawCloud(w * 0.8f, h * 0.15f, w * 0.08f);

        // 丘（緑の半円風）
        GUI.DrawTexture(new Rect(w * 0.05f, h * 0.65f, w * 0.25f, h * 0.12f), MakeTex(1, 1, new Color(0.2f, 0.6f, 0.15f)));
        GUI.DrawTexture(new Rect(w * 0.6f, h * 0.68f, w * 0.2f, h * 0.09f), MakeTex(1, 1, new Color(0.25f, 0.65f, 0.18f)));

        // タイトルロゴ
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = (int)(w * 0.06f);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        // 影
        titleStyle.normal.textColor = new Color(0.6f, 0.1f, 0f);
        GUI.Label(new Rect(4, h * 0.12f + 4, w, h * 0.12f), "SUPER  CLOCO", titleStyle);
        GUI.Label(new Rect(4, h * 0.24f + 4, w, h * 0.12f), "BROTHERS", titleStyle);

        // 本体
        titleStyle.normal.textColor = new Color(1f, 0.85f, 0f);
        GUI.Label(new Rect(0, h * 0.12f, w, h * 0.12f), "SUPER  CLOCO", titleStyle);
        titleStyle.normal.textColor = new Color(1f, 0.3f, 0.1f);
        GUI.Label(new Rect(0, h * 0.24f, w, h * 0.12f), "BROTHERS", titleStyle);

        // サブタイトル
        GUIStyle subStyle = new GUIStyle(GUI.skin.label);
        subStyle.fontSize = (int)(w * 0.02f);
        subStyle.alignment = TextAnchor.MiddleCenter;
        subStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(0, h * 0.38f, w, h * 0.06f), "© 2026  CLOCO BROTHERS INC.", subStyle);

        // "PUSH ANY BUTTON" 点滅
        if (blinkTimer % 1f < 0.65f)
        {
            GUIStyle pushStyle = new GUIStyle(GUI.skin.label);
            pushStyle.fontSize = (int)(w * 0.035f);
            pushStyle.fontStyle = FontStyle.Bold;
            pushStyle.alignment = TextAnchor.MiddleCenter;
            pushStyle.normal.textColor = Color.white;

            // 影
            GUIStyle pushShadow = new GUIStyle(pushStyle);
            pushShadow.normal.textColor = new Color(0, 0, 0, 0.5f);
            GUI.Label(new Rect(3, h * 0.55f + 3, w, h * 0.08f), "PUSH  ANY  BUTTON", pushShadow);
            GUI.Label(new Rect(0, h * 0.55f, w, h * 0.08f), "PUSH  ANY  BUTTON", pushStyle);
        }

        // キャラクター表示（マリオ風）
        GUIStyle charStyle = new GUIStyle(GUI.skin.label);
        charStyle.fontSize = (int)(w * 0.025f);
        charStyle.alignment = TextAnchor.MiddleCenter;
        charStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(0, h * 0.65f, w, h * 0.06f), "♦ 1 PLAYER GAME ♦", charStyle);
    }

    void DrawCloud(float x, float y, float size)
    {
        var white = MakeTex(1, 1, new Color(1, 1, 1, 0.9f));
        GUI.DrawTexture(new Rect(x, y, size, size * 0.4f), white);
        GUI.DrawTexture(new Rect(x - size * 0.15f, y + size * 0.15f, size * 1.3f, size * 0.3f), white);
    }

    private System.Collections.Generic.Dictionary<Color, Texture2D> texCache
        = new System.Collections.Generic.Dictionary<Color, Texture2D>();

    Texture2D MakeTex(int w, int h, Color color)
    {
        if (texCache.TryGetValue(color, out var cached)) return cached;
        var tex = new Texture2D(w, h);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tex.SetPixel(x, y, color);
        tex.Apply();
        texCache[color] = tex;
        return tex;
    }
}
