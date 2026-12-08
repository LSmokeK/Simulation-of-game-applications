using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ArcaneTowerHealth), typeof(SpriteRenderer))]
public sealed class ArcaneTowerCollapse : MonoBehaviour
{
    [SerializeField] Sprite ruins;
    ArcaneTowerHealth health;
    SpriteRenderer intact;
    Transform hp;
    GameObject rubble;
    bool collapsed;
    Vector3 originalScale;
    Vector3 originalPosition;
    public bool IsCollapsed => collapsed;
    public void Configure(Sprite sprite) { ruins = sprite; }
    void Awake() {
        health = GetComponent<ArcaneTowerHealth>(); intact = GetComponent<SpriteRenderer>();
        hp = transform.Find("HP Display"); originalScale = transform.localScale; originalPosition = transform.localPosition;
    }
    void LateUpdate() {
        if (!collapsed && health.IsDestroyed) { collapsed = true; StartCoroutine(Collapse()); }
        else if (collapsed && !health.IsDestroyed) Restore();
    }
    IEnumerator Collapse() {
        if (hp) hp.gameObject.SetActive(false);
        Bounds b = intact.bounds;
        float elapsed = 0f;
        while (elapsed < .32f) {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed/.32f);
            transform.localScale = new Vector3(originalScale.x*(1+.07f*t),originalScale.y*Mathf.Lerp(1,.12f,t),originalScale.z);
            float shift = b.min.y - intact.bounds.min.y;
            transform.position += Vector3.up*shift;
            yield return null;
        }
        transform.localScale = originalScale; transform.localPosition = originalPosition;
        intact.enabled = false;
        if (ruins) {
            rubble = new GameObject("Tower Ruins"); rubble.transform.SetParent(transform,false);
            var r = rubble.AddComponent<SpriteRenderer>(); r.sprite = ruins; r.sharedMaterial = intact.sharedMaterial;
            r.sortingLayerID = intact.sortingLayerID; r.sortingOrder = intact.sortingOrder;
            float scale = b.size.x / (ruins.bounds.size.x * Mathf.Abs(transform.lossyScale.x));
            rubble.transform.localScale = new Vector3(scale,scale,1);
            rubble.transform.position = new Vector3(b.center.x-r.bounds.center.x+rubble.transform.position.x,b.min.y-r.bounds.min.y+rubble.transform.position.y,transform.position.z);
        }
    }
    void Restore() {
        StopAllCoroutines(); if (rubble) Destroy(rubble); collapsed=false;
        transform.localScale=originalScale; transform.localPosition=originalPosition;
        intact.enabled=true; if(hp) hp.gameObject.SetActive(true);
    }
    [ContextMenu("TEST / Destroy tower (Play mode)")]
    void TestDestroy() { if(Application.isPlaying) GetComponent<ArcaneTowerHealth>().TakeDamage(int.MaxValue); }
    [ContextMenu("TEST / Restore tower (Play mode)")]
    void TestRestore() { if(Application.isPlaying) GetComponent<ArcaneTowerHealth>().ResetHealth(); }
}
