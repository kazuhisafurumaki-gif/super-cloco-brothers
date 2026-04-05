using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("回転設定")]
    public float rotateSpeed = 200f;

    void Update()
    {
        // Y軸で回転してコインがくるくる回る演出
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddCoin();

            SoundManager.Instance?.PlayCoin();
            Destroy(gameObject);
        }
    }
}
