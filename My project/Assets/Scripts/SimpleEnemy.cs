using UnityEngine;

public class SimpleEnemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform leftPoint;
    public Transform rightPoint;

    private bool movingRight = true;

    void Update()
    {
        // 左右をパトロール
        if (movingRight)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
            if (transform.position.x >= rightPoint.position.x)
                movingRight = false;
        }
        else
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
            if (transform.position.x <= leftPoint.position.x)
                movingRight = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // プレイヤーが上から踏んだら敵を倒す
            if (collision.contacts[0].normal.y < -0.5f)
            {
                SoundManager.Instance?.PlayStomp();
                Destroy(gameObject);
                // 踏んだ反動で少しジャンプ
                var rb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 7f);
            }
            else
            {
                // 横から当たったらプレイヤーを倒す
                var pc = collision.gameObject.GetComponent<PlayerController>();
                if (pc != null) pc.Kill();
            }
        }
    }
}
