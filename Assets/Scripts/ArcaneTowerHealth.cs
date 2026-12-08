using UnityEngine;

public sealed class ArcaneTowerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 1500;
    [SerializeField] int currentHealth = 1500;
    [SerializeField] Transform fill;
    [SerializeField] TextMesh number;
    [SerializeField] float fullWidth;
    [SerializeField] float leftEdge;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDestroyed => currentHealth == 0;
    public void Configure(int maximum, Transform bar, TextMesh label)
    {
        maxHealth = Mathf.Max(1, maximum); currentHealth = maxHealth;
        fill = bar; number = label;
        fullWidth = fill.localScale.x; leftEdge = fill.localPosition.x - fullWidth * 0.5f;
        Refresh();
    }
    public void TakeDamage(int amount) { currentHealth = Mathf.Max(0, currentHealth - Mathf.Clamp(amount, 0, currentHealth)); Refresh(); }
    public void Heal(int amount) { currentHealth += Mathf.Clamp(amount, 0, maxHealth-currentHealth); Refresh(); }
    public void ResetHealth() { currentHealth = maxHealth; Refresh(); }
    void OnEnable() { Refresh(); }
    void Refresh()
    {
        if (fill != null) {
            float width = fullWidth * Mathf.Clamp01((float)currentHealth / Mathf.Max(1,maxHealth));
            var s = fill.localScale; s.x = width; fill.localScale = s;
            var p = fill.localPosition; p.x = leftEdge + width * 0.5f; fill.localPosition = p;
            fill.gameObject.SetActive(currentHealth > 0);
        }
        if (number != null) number.text = currentHealth.ToString();
    }
}
