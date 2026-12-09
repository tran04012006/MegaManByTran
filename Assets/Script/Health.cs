using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Image damageTrailImage;

    [Header("Low HP Warning")]
    [SerializeField, Range(0f, 1f)] private float lowHPThreshold = 0.3f;
    [SerializeField, Min(0.01f)] private float lowHPBlinkInterval = 0.3f;
    [SerializeField, Range(0f, 1f)] private float lowHPBlinkAlpha = 0.2f;
    [SerializeField] private Color lowHPColor = Color.red;

    [Header("Player Reference")]
    public PlayerController pc;

    private const float FillDuration = 0.15f;
    private const float DamageTrailDelay = 0.2f;
    private const float DamageTrailDuration = 0.35f;

    private FillLayer fillLayer;
    private FillLayer damageTrailLayer;
    private float targetFill;
    private float fillStart;
    private float trailStart;
    private float elapsed;
    private bool animateDamageTrail;
    private bool isAnimating;
    private Color originalFillColor;
    private float lowHPBlinkTimer;
    private bool lowHPBlinkVisible = true;

    private void Awake()
    {
        if (fillImage == null)
            return;

        originalFillColor = fillImage.color;
        fillLayer = new FillLayer(fillImage);
        if (damageTrailImage == null)
            return;

        damageTrailImage.sprite = fillImage.overrideSprite;
        damageTrailImage.type = fillImage.type;
        damageTrailImage.preserveAspect = fillImage.preserveAspect;
        damageTrailImage.pixelsPerUnitMultiplier = fillImage.pixelsPerUnitMultiplier;
        damageTrailImage.fillCenter = fillImage.fillCenter;
        damageTrailImage.fillMethod = fillImage.fillMethod;
        damageTrailImage.fillOrigin = fillImage.fillOrigin;
        damageTrailLayer = new FillLayer(damageTrailImage);
    }

    private void Start()
    {
        RefreshBar(GameManager.Instance, immediate: true);
    }

    private void OnEnable()
    {
        if (pc != null)
            pc.onHpChange += OnHpChanged;

        RefreshBar(GameManager.Instance, immediate: true);
    }

    private void OnDisable()
    {
        if (pc != null)
            pc.onHpChange -= OnHpChanged;
    }

    public void changeHP(float amount)
    {
        GameManager game = GameManager.Instance;
        if (game == null || game.IsLevelEnding || amount <= 0f)
            return;

        game.hp = Mathf.Min(game.maxHP, game.hp + amount);
        RefreshBar(game);
    }

    private void OnHpChanged(float _)
    {
        RefreshBar(GameManager.Instance);
    }

    private void RefreshBar(GameManager game, bool immediate = false)
    {
        if (game == null || fillLayer == null || game.maxHP <= 0)
            return;

        float nextFill = Mathf.Clamp01(game.hp / game.maxHP);
        if (immediate)
        {
            targetFill = nextFill;
            fillLayer.SetAmount(nextFill);
            damageTrailLayer?.SetAmount(nextFill);

            isAnimating = false;
            return;
        }

        if (nextFill == targetFill)
            return;

        fillStart = fillLayer.Amount;
        animateDamageTrail = damageTrailLayer != null && nextFill < targetFill;
        if (animateDamageTrail)
            trailStart = Mathf.Max(fillStart, damageTrailLayer.Amount);

        targetFill = nextFill;
        elapsed = 0f;
        isAnimating = true;
    }

    private void Update()
    {
        if (PauseManager.IsGameplaySuspended)
            return;

        UpdateLowHPWarning();

        if (!isAnimating)
            return;

        elapsed += Time.unscaledDeltaTime;
        float fill = Mathf.SmoothStep(fillStart, targetFill, elapsed / FillDuration);
        fillLayer.SetAmount(fill);

        if (damageTrailLayer != null)
        {
            float trail = animateDamageTrail
                ? Mathf.SmoothStep(trailStart, targetFill, (elapsed - DamageTrailDelay) / DamageTrailDuration)
                : fill;
            damageTrailLayer.SetAmount(trail);
        }

        float duration = animateDamageTrail ? DamageTrailDelay + DamageTrailDuration : FillDuration;
        isAnimating = elapsed < duration;
    }

    private void UpdateLowHPWarning()
    {
        if (fillImage == null)
            return;

        GameManager game = GameManager.Instance;
        if (game == null || game.maxHP <= 0)
            return;

        float hpPercentage = game.hp / game.maxHP;
        if (hpPercentage >= lowHPThreshold || game.hp <= 0f)
        {
            fillImage.color = originalFillColor;
            lowHPBlinkTimer = 0f;
            lowHPBlinkVisible = true;
            return;
        }

        lowHPBlinkTimer += Time.unscaledDeltaTime;
        if (lowHPBlinkTimer >= lowHPBlinkInterval)
        {
            lowHPBlinkTimer = 0f;
            lowHPBlinkVisible = !lowHPBlinkVisible;
        }

        Color color = lowHPColor;
        color.a = lowHPBlinkVisible ? 1f : lowHPBlinkAlpha;
        fillImage.color = color;
    }

    private void OnRectTransformDimensionsChange()
    {
        fillLayer?.UpdateWidth();
        damageTrailLayer?.UpdateWidth();
    }

    private sealed class FillLayer
    {
        private readonly Image image;
        private readonly RectTransform rect;
        private readonly RectTransform parent;
        private readonly float fullWidthDelta;
        private readonly float fullRightOffset;
        private readonly bool usesFillAmount;

        public float Amount { get; private set; } = 1f;

        public FillLayer(Image image)
        {
            this.image = image;
            rect = image.rectTransform;
            parent = rect.parent as RectTransform;
            fullWidthDelta = rect.sizeDelta.x;
            fullRightOffset = rect.offsetMax.x;
            usesFillAmount = image.type == Image.Type.Filled && image.overrideSprite != null;
        }

        public void SetAmount(float amount)
        {
            Amount = amount;
            if (usesFillAmount)
                image.fillAmount = amount;
            else
                UpdateWidth();
        }

        public void UpdateWidth()
        {
            if (usesFillAmount)
                return;

            float parentWidth = parent != null ? parent.rect.width : 0f;
            float fullWidth = parentWidth * (rect.anchorMax.x - rect.anchorMin.x) + fullWidthDelta;
            Vector2 offset = rect.offsetMax;
            // Moving the right offset keeps the left edge and the sprite's slice borders fixed.
            offset.x = fullRightOffset - Mathf.Max(0f, fullWidth) * (1f - Amount);
            rect.offsetMax = offset;
        }
    }
}
