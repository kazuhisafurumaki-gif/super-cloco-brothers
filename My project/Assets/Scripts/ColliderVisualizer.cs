using UnityEngine;

public class ColliderVisualizer : MonoBehaviour
{
    public Color boxColor = new Color(0f, 1f, 0f, 0.3f);
    public Color circleColor = new Color(1f, 1f, 0f, 0.3f);
    public Color triggerColor = new Color(1f, 0f, 0f, 0.3f);

    void Start()
    {
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        var whiteSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        var allColliders = FindObjectsByType<Collider2D>(FindObjectsSortMode.None);
        foreach (var col in allColliders)
        {
            Color color = col.isTrigger ? triggerColor : (col is CircleCollider2D ? circleColor : boxColor);

            GameObject vis = new GameObject("_colliderVis");
            vis.transform.SetParent(col.transform, false);

            var sr = vis.AddComponent<SpriteRenderer>();
            sr.sprite = whiteSprite;
            sr.color = color;
            sr.sortingOrder = 999;

            if (col is BoxCollider2D box)
            {
                vis.transform.localPosition = (Vector3)box.offset;
                vis.transform.localScale = new Vector3(box.size.x, box.size.y, 1f);
            }
            else if (col is CircleCollider2D circle)
            {
                vis.transform.localPosition = (Vector3)circle.offset;
                float d = circle.radius * 2f;
                vis.transform.localScale = new Vector3(d, d, 1f);
            }
        }
    }
}
