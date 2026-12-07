using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BossTelegraph : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bossSprite;
    [SerializeField] private Color warningColor = new Color(1f, 0.65f, 0.25f, 1f);

    private Color originalColor;

    public bool IsShowing { get; private set; }

    private void Awake()
    {
        if (bossSprite == null)
            bossSprite = GetComponent<SpriteRenderer>();
    }

    public void Show()
    {
        if (IsShowing || bossSprite == null)
            return;

        originalColor = bossSprite.color;
        bossSprite.color = new Color(warningColor.r, warningColor.g, warningColor.b, originalColor.a);
        IsShowing = true;
    }

    public void Hide()
    {
        if (!IsShowing)
            return;

        IsShowing = false;
        if (bossSprite != null)
            bossSprite.color = originalColor;
    }

    private void OnDisable() => Hide();
}
