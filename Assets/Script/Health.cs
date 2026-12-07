using UnityEngine;

public class Health : MonoBehaviour
{
    public Sprite[] healthPrites;
    public PlayerController pc;
    public float currentHPSprite;
    public int max = 17;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (healthPrites != null && healthPrites.Length > 0)
            sr.sprite = healthPrites[Mathf.Clamp((int)currentHPSprite, 0, healthPrites.Length - 1)];
    }

    private void Start()
    {
        OnHpChanged(0f);
    }

    private void OnEnable()
    {
        if (pc != null)
            pc.onHpChange += OnHpChanged;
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
        if (GameManager.Instance != null)
            RefreshBar(GameManager.Instance);
    }

    private void RefreshBar(GameManager game)
    {
        if (healthPrites == null || healthPrites.Length == 0 || game.maxHP <= 0)
            return;

        int missingHealth = Mathf.RoundToInt((1f - Mathf.Clamp01(game.hp / game.maxHP)) * max);
        currentHPSprite = Mathf.Clamp(missingHealth, 0, healthPrites.Length - 1);
        sr.sprite = healthPrites[(int)currentHPSprite];
    }
}
