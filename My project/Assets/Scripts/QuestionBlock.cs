using UnityEngine;

public class QuestionBlock : MonoBehaviour
{
    [Header("設定")]
    public Color usedColor = new Color(0.35f, 0.2f, 0.1f, 1f);
    public bool spawnsMushroom;
    public Sprite mushroomSprite;

    private bool isUsed = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isUsed) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    ActivateBlock();
                    break;
                }
            }
        }
    }

    void ActivateBlock()
    {
        isUsed = true;
        SoundManager.Instance?.PlayBlock();

        if (spriteRenderer != null)
            spriteRenderer.color = usedColor;

        Vector3 spawnPos = transform.position + Vector3.up * 0.5f;

        if (spawnsMushroom)
        {
            // きのこを生成
            GameObject mObj = new GameObject("Mushroom");
            mObj.transform.position = spawnPos;
            mObj.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
            var sr = mObj.AddComponent<SpriteRenderer>();
            sr.sprite = mushroomSprite;
            sr.sortingOrder = 1;
            var col = mObj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 1f);
            var rb = mObj.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            mObj.AddComponent<Mushroom>();
        }
        else
        {
            // コイン加算
            if (GameManager.Instance != null)
                GameManager.Instance.AddCoin();
            SoundManager.Instance?.PlayCoin();
        }
    }
}
