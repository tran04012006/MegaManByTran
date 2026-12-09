using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    private const float FadeOutDuration = 0.30f;
    private const float FadeInDuration = 0.40f;

    public static SceneTransition Instance { get; private set; }

    private CanvasGroup canvasGroup;
    private float currentAlpha;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int WebUI_SetFade(float alpha);
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance == null)
            new GameObject(nameof(SceneTransition)).AddComponent<SceneTransition>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        GameObject overlay = new GameObject("TransitionCanvas", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
        overlay.transform.SetParent(transform, false);

        Canvas canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        canvasGroup = overlay.GetComponent<CanvasGroup>();
        canvasGroup.interactable = false;

        GameObject panel = new GameObject("BlackPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(overlay.transform, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = Color.black;

        SetAlpha(0f);
    }

    public IEnumerator FadeOut() => FadeTo(1f, FadeOutDuration);

    public IEnumerator FadeIn() => FadeTo(0f, FadeInDuration);

    private IEnumerator FadeTo(float target, float duration)
    {
        float start = currentAlpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(start, target, elapsed / duration));
            yield return null;
        }
    }

    internal void RefreshOverlay() => SetAlpha(currentAlpha);

    private void SetAlpha(float alpha)
    {
        currentAlpha = alpha;
        bool browserOverlay = false;
#if UNITY_WEBGL && !UNITY_EDITOR
        browserOverlay = WebUI_SetFade(alpha) != 0;
#endif
        canvasGroup.alpha = browserOverlay ? 0f : alpha;
        canvasGroup.blocksRaycasts = alpha > 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
