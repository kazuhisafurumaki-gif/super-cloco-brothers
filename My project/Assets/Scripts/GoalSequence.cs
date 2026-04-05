using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GoalSequence : MonoBehaviour
{
    public static void Start(PlayerController player, Vector3 castlePos)
    {
        var go = new GameObject("GoalSequence");
        var seq = go.AddComponent<GoalSequence>();
        seq.StartCoroutine(seq.Sequence(player, castlePos));
    }

    IEnumerator Sequence(PlayerController player, Vector3 castlePos)
    {
        var rb = player.GetComponent<Rigidbody2D>();
        var sr = player.GetComponent<SpriteRenderer>();

        // BGM停止
        SoundManager.Instance?.StopBGM();

        SoundManager.Instance?.PlayClear();

        // プレイヤーの入力を無効化（isDead扱いにはしない）
        player.enabled = false;
        rb.linearVelocity = Vector2.zero;

        // 城のドアの位置（城の中央下部）
        Vector3 doorPos = castlePos + new Vector3(0, -0.5f, 0);

        // プレイヤーが城に向かって歩く
        float walkSpeed = 3f;
        while (Mathf.Abs(player.transform.position.x - doorPos.x) > 0.2f)
        {
            float dir = Mathf.Sign(doorPos.x - player.transform.position.x);
            rb.linearVelocity = new Vector2(dir * walkSpeed, rb.linearVelocity.y);

            // 向きを合わせる
            Vector3 scale = player.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * dir;
            player.transform.localScale = scale;

            yield return null;
        }

        // 城に到着、プレイヤー非表示
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        sr.enabled = false;

        yield return new WaitForSeconds(0.5f);

        // ピーチ姫表示
        var princessSprite = Resources.Load<Sprite>("Princess");
        if (princessSprite != null)
        {
            GameObject princess = new GameObject("Princess");
            princess.transform.position = castlePos + new Vector3(0, 0.5f, 0);
            princess.transform.localScale = new Vector3(1.2f, 1.2f, 1);
            var psr = princess.AddComponent<SpriteRenderer>();
            psr.sprite = princessSprite;
            psr.sortingOrder = 10;
        }

        yield return new WaitForSeconds(1f);

        // 花火3回
        var fireworkSprite = Resources.Load<Sprite>("Firework");
        var fireworkClip = Resources.Load<AudioClip>("Firework");
        var cam = Camera.main;

        for (int i = 0; i < 3; i++)
        {
            // 花火の位置（カメラ基準でランダム）
            float fx = cam.transform.position.x + Random.Range(-4f, 4f);
            float fy = cam.transform.position.y + Random.Range(1f, 3.5f);

            // 効果音
            if (fireworkClip != null)
                AudioSource.PlayClipAtPoint(fireworkClip, cam.transform.position, 0.8f);

            // 花火スプライト表示
            if (fireworkSprite != null)
            {
                Color[] colors = { Color.red, Color.yellow, Color.green };
                GameObject fw = new GameObject("Firework");
                fw.transform.position = new Vector3(fx, fy, 0);
                fw.transform.localScale = new Vector3(2f, 2f, 1);
                var fsr = fw.AddComponent<SpriteRenderer>();
                fsr.sprite = fireworkSprite;
                fsr.color = colors[i % colors.Length];
                fsr.sortingOrder = 20;

                // フェードアウト
                StartCoroutine(FadeAndDestroy(fsr, 1f));
            }

            yield return new WaitForSeconds(1.5f);
        }

        yield return new WaitForSeconds(1f);

        // タイトル画面に戻る
        SceneManager.LoadScene(0);
    }

    IEnumerator FadeAndDestroy(SpriteRenderer sr, float duration)
    {
        float timer = 0;
        Vector3 startScale = sr.transform.localScale;
        Color startColor = sr.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            // 拡大しながらフェードアウト
            sr.transform.localScale = startScale * (1f + t * 1.5f);
            Color c = startColor;
            c.a = 1f - t;
            sr.color = c;

            yield return null;
        }

        Destroy(sr.gameObject);
    }
}
