using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class HPbarController : MonoBehaviour
{
    [Header("References")]
    public EnemyController enemyController;
    public GameObject fill;
    [SerializeField] private Image fillImage;

    [Header("Health Bar Colors")]
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    [Header("Health Thresholds")]
    [SerializeField, Range(0f, 1f)] private float warningThreshold = 0.6f;
    [SerializeField, Range(0f, 1f)] private float criticalThreshold = 0.25f;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        if (fillImage == null && fill != null)
            fillImage = fill.GetComponent<Image>();
        if (fillImage == null && slider.fillRect != null)
            fillImage = slider.fillRect.GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (enemyController != null)
            enemyController.HPEnemyChange += UpdateHP;

        RefreshHealthBar();
    }

    private void Start() => RefreshHealthBar();

    private void OnDisable()
    {
        if (enemyController != null)
            enemyController.HPEnemyChange -= UpdateHP;
    }

    private void OnValidate()
    {
        warningThreshold = Mathf.Clamp01(warningThreshold);
        criticalThreshold = Mathf.Clamp(criticalThreshold, 0f, warningThreshold);
    }

    private void RefreshHealthBar()
    {
        if (slider == null || enemyController == null)
            return;

        float maxHP = enemyController.MaxHP;
        if (maxHP <= 0f && enemyController.enemyData != null)
            maxHP = enemyController.enemyData.hp;
        if (maxHP <= 0f)
            return;

        slider.minValue = 0f;
        slider.maxValue = maxHP;
        UpdateHP(enemyController.MaxHP > 0f ? enemyController.hp : maxHP);
    }

    public void UpdateHP(float currentHP)
    {
        if (slider == null)
            return;

        if (enemyController != null && enemyController.MaxHP > 0f)
            slider.maxValue = enemyController.MaxHP;

        slider.SetValueWithoutNotify(currentHP);
        if (fillImage == null)
            return;

        float percentage = slider.normalizedValue;
        if (percentage <= criticalThreshold)
            fillImage.color = criticalColor;
        else if (percentage <= warningThreshold)
            fillImage.color = warningColor;
        else
            fillImage.color = normalColor;
    }

    public void fullHP() => RefreshHealthBar();
}
