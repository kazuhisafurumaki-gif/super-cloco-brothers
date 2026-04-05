using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("設定")]
    public float restartDelay = 2f;

    private int coins = 0;
    private bool isCleared;
    private bool isDead;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddCoin()
    {
        coins++;
    }

    public void LevelClear()
    {
        isCleared = true;
        // GoalSequenceが演出とシーン遷移を管理するので、ここではフラグのみ
    }

    public void PlayerDied()
    {
        isDead = true;
        Invoke(nameof(RestartLevel), restartDelay);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        // コインカウンター
        GUIStyle coinStyle = new GUIStyle(GUI.skin.label);
        coinStyle.fontSize = 32;
        coinStyle.fontStyle = FontStyle.Bold;
        coinStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 10, 300, 50), "Coins: " + coins, coinStyle);

        // ステージクリア表示
        if (isCleared)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 64;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.yellow;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(Screen.width / 2 - 300, Screen.height / 2 - 50, 600, 100), "STAGE CLEAR!", style);
        }

        // 死亡表示
        if (isDead)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 48;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.red;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(Screen.width / 2 - 300, Screen.height / 2 - 50, 600, 100), "MISS!", style);
        }
    }
}
