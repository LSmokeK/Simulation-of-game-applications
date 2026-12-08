using UnityEngine;

// Compatibility with the old scene. No animation or additional fish are created.
public sealed class ArcaneArenaEnvironment : MonoBehaviour
{
    public Sprite background, fishA, fishB, glow, streak, petal;
    void Start()
    {
        if (background != null) SetArtwork(gameObject, background);
    }
    public static void SetArtwork(GameObject go, Sprite sprite)
    {
        var r = go.GetComponent<SpriteRenderer>();
        if (r == null) r = go.AddComponent<SpriteRenderer>();
        r.sprite = sprite;
        r.sortingOrder = -100;
        go.transform.localScale = new Vector3(16f / sprite.bounds.size.x, 9f / sprite.bounds.size.y, 1f);
    }
}
