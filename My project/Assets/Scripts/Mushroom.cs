using UnityEngine;

public class Mushroom : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float riseSpeed = 2f;
    public float riseHeight = 1.2f;

    private bool isRising = true;
    private float startY;
    private Rigidbody2D rb;
    private bool movingRight = true;

    void Start()
    {
        startY = transform.position.y;
        rb = GetComponent<Rigidbody2D>();
        // 出現中は物理無効
        rb.simulated = false;
    }

    void Update()
    {
        if (isRising)
        {
            // ブロックからニョキッと出る
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
            if (transform.position.y >= startY + riseHeight)
            {
                isRising = false;
                rb.simulated = true;
            }
            return;
        }

        // 左右に移動
        float dir = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isRising) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // プレイヤーがパワーアップ
            var pc = collision.gameObject.GetComponent<PlayerController>();
            if (pc != null) pc.PowerUp();
            SoundManager.Instance?.PlayPowerUp();
            Destroy(gameObject);
        }
        else
        {
            // 壁にぶつかったら反転
            foreach (var contact in collision.contacts)
            {
                if (Mathf.Abs(contact.normal.x) > 0.5f)
                {
                    movingRight = !movingRight;
                    break;
                }
            }
        }
    }
}
