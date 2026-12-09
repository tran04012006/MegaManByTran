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
    private GameObject loadingPanel;
    private RectTransform progressFill;
    private Text loadingMessage;
    private Text progressLabel;
    private float loadingProgress;
    private string loadingPhase;

    private const string MissionMessage = "PREPARING YOUR NEXT MISSION...";
    private const string InterfaceMessage = "PREPARING INTERFACE...";
    private const string RetryMessage = "INTERFACE FAILED TO LOAD";

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int WebUI_SetFade(float alpha);

    [DllImport("__Internal")]
    private static extern void WebUI_SetLoading(float progress, string message, int canRetry);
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

        CreateLoadingPanel(overlay.transform);
        SetAlpha(0f);
    }

    private void CreateLoadingPanel(Transform parent)
    {
        loadingPanel = new GameObject("Loading", typeof(RectTransform));
        loadingPanel.transform.SetParent(parent, false);
        RectTransform panel = loadingPanel.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.12f, 0.32f);
        panel.anchorMax = new Vector2(0.88f, 0.68f);
        panel.offsetMin = panel.offsetMax = Vector2.zero;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        progressLabel = CreateLabel(panel, font, "Progress", 0.55f, 1f, 58);
        loadingMessage = CreateLabel(panel, font, "Message", 0f, 0.30f, 24);

        RectTransform bar = CreateRect(panel, "ProgressBar", new Vector2(0.16f, 0.36f), new Vector2(0.84f, 0.48f));
        bar.gameObject.AddComponent<Image>().color = new Color32(28, 42, 57, 255);
        progressFill = CreateRect(bar, "Fill", Vector2.zero, Vector2.one);
        progressFill.gameObject.AddComponent<Image>().color = new Color32(60, 188, 252, 255);
        loadingPanel.SetActive(false);
    }

    private static RectTransform CreateRect(Transform parent, string name, Vector2 min, Vector2 max)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static Text CreateLabel(Transform parent, Font font, string name, float bottom, float top, int size)
    {
        Text label = CreateRect(parent, name, new Vector2(0f, bottom), new Vector2(1f, top)).gameObject.AddComponent<Text>();
        label.font = font;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 8;
        label.resizeTextMaxSize = size;
        label.color = Color.white;
        return label;
    }

    public void ShowLoading()
    {
        loadingPhase = MissionMessage;
        loadingPanel.SetActive(true);
        SetProgress(0f);
    }

    public void SetProgress(float progress)
    {
        loadingProgress = Mathf.Clamp01(progress);
        progressLabel.text = $"{Mathf.RoundToInt(loadingProgress * 100f)}%";
        progressFill.anchorMax = new Vector2(loadingProgress, 1f);
        PublishLoading();
    }

    internal void ShowInterfaceLoading(bool failed)
    {
        if (!loadingPanel.activeSelf)
            return;

        loadingPhase = failed ? RetryMessage : InterfaceMessage;
        PublishLoading();
    }

    public void HideLoading()
    {
        loadingPhase = null;
        loadingPanel.SetActive(false);
        PublishLoading();
    }

    private void PublishLoading()
    {
        loadingMessage.text = loadingPhase;
#if UNITY_WEBGL && !UNITY_EDITOR
        WebUI_SetLoading(loadingProgress, loadingPhase ?? "", loadingPhase == RetryMessage ? 1 : 0);
#endif
    }

    public IEnumerator FadeOut() => FadeTo(1f, FadeOutDuration);

    public IEnumerator FadeIn() => FadeTo(0f, FadeInDuration);

    internal void Cover() => SetAlpha(1f);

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

    internal void RefreshOverlay()
    {
        SetAlpha(currentAlpha);
        if (loadingPhase != null)
            PublishLoading();
    }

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
