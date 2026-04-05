using UnityEngine;

public class GoalFlag : MonoBehaviour
{
    public Vector3 castlePosition;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                GoalSequence.Start(player, castlePosition);
            }
            // トリガーを無効化して2回呼ばれないように
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
