using System.Collections;
using UnityEngine;

public class Hurt : MonoBehaviour
{
    [Header("Hit Flash")]
    [SerializeField] private Material hitFlashMaterial;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.08f;

    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Color originalColor;
    private Coroutine flashCoroutine;
    private bool usesMaterial;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void getHurt()
    {
        if (spriteRenderer == null || !isActiveAndEnabled)
            return;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        else
        {
            originalMaterial = spriteRenderer.sharedMaterial;
            originalColor = spriteRenderer.color;
        }

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        usesMaterial = hitFlashMaterial != null;
        if (usesMaterial)
            spriteRenderer.sharedMaterial = hitFlashMaterial;
        else
            spriteRenderer.color = new Color(1f, 0f, 0f, originalColor.a);

        yield return new WaitForSeconds(flashDuration);
        RestoreAppearance();
    }

    private void RestoreAppearance()
    {
        if (spriteRenderer != null)
        {
            if (usesMaterial)
                spriteRenderer.sharedMaterial = originalMaterial;
            else
                spriteRenderer.color = originalColor;
        }

        flashCoroutine = null;
    }

    private void OnDisable()
    {
        if (flashCoroutine == null)
            return;

        StopCoroutine(flashCoroutine);
        RestoreAppearance();
    }
}
