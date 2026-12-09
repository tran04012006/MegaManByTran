using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private RectTransform pauseOverlay;
    [SerializeField] private RectTransform pausePanel;
    [SerializeField] private RectTransform settingsPanel;

    [Header("Buttons")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private GameObject quitButton;

    [Header("Audio Settings")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private TMP_Text masterVolumeText;
    [SerializeField] private TMP_Text musicVolumeText;
    [SerializeField] private TMP_Text sfxVolumeText;

    private Vector2 pauseButtonPosition;
    private bool initialized;
    private bool audioSettingsChanged;

    public bool IsSettingsOpen => settingsPanel != null && settingsPanel.gameObject.activeInHierarchy;

    private void Awake()
    {
        if (pauseButton == null)
            pauseButton = transform.parent?.Find("PauseButton")?.GetComponent<Button>();

        pauseOverlay.gameObject.SetActive(false);
        settingsPanel.gameObject.SetActive(false);

#if UNITY_WEBGL
        quitButton.SetActive(false);
        pausePanel.sizeDelta -= Vector2.up * 62f;
#endif
    }

    private void OnEnable()
    {
        PauseManager.OnPauseChanged += OnPauseChanged;
        if (initialized)
            OnPauseChanged(PauseManager.IsPaused);
    }

    private void Start()
    {
        if (pauseButton != null)
            pauseButtonPosition = ((RectTransform)pauseButton.transform).anchoredPosition;

        initialized = true;
        OnRectTransformDimensionsChange();
        OnPauseChanged(PauseManager.IsPaused);
    }

    private void OnDisable()
    {
        PauseManager.OnPauseChanged -= OnPauseChanged;
        SaveAudioSettings();
    }

    private void OnPauseChanged(bool isPaused)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log("PauseMenuUI received: " + isPaused, this);
#endif

        if (!isPaused)
        {
            SaveAudioSettings();
            if (pauseOverlay.gameObject.activeSelf)
                EventSystem.current?.SetSelectedGameObject(null);
        }

        settingsPanel.gameObject.SetActive(false);
        pausePanel.gameObject.SetActive(true);
        pauseOverlay.gameObject.SetActive(isPaused);

        if (pauseButton != null)
            pauseButton.interactable = !isPaused;

        if (isPaused)
        {
            FitPanels();
            resumeButton.Select();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log("Overlay activeSelf: " + pauseOverlay.gameObject.activeSelf +
                  "\nOverlay activeInHierarchy: " + pauseOverlay.gameObject.activeInHierarchy +
                  "\nOverlay size: " + pauseOverlay.rect.size +
                  "\nPanel scale: " + pausePanel.localScale, this);
#endif
    }

    public void Resume()
    {
        if (!PauseManager.IsPaused)
            return;

        PlayClick();
        PauseManager.Instance?.Resume();
    }

    public void Restart()
    {
        if (!PauseManager.IsPaused || SceneLoader.IsLoading)
            return;

        SaveAudioSettings();
        PlayClick();
        PauseManager.Instance?.RestartLevel();
    }

    public void MainMenu()
    {
        if (!PauseManager.IsPaused || SceneLoader.IsLoading)
            return;

        SaveAudioSettings();
        PlayClick();
        PauseManager.Instance?.MainMenu();
    }

    public void Quit()
    {
#if !UNITY_WEBGL
        if (!PauseManager.IsPaused)
            return;

        SaveAudioSettings();
        PlayClick();
        Application.Quit();
#endif
    }

    public void OpenSettings()
    {
        if (!PauseManager.IsPaused)
            return;

        PlayClick();
        RefreshSettings();
        pausePanel.gameObject.SetActive(false);
        settingsPanel.gameObject.SetActive(true);
        FitPanels();
        masterVolumeSlider.Select();
    }

    public void BackToPauseMenu()
    {
        if (!PauseManager.IsPaused)
            return;

        SaveAudioSettings();
        PlayClick();
        settingsPanel.gameObject.SetActive(false);
        pausePanel.gameObject.SetActive(true);
        settingsButton.Select();
    }

    private void RefreshSettings()
    {
        SoundManager sound = SoundManager.Instance;
        if (sound == null)
            return;

        masterVolumeSlider.SetValueWithoutNotify(sound.MasterVolume);
        musicVolumeSlider.SetValueWithoutNotify(sound.MusicVolume);
        sfxVolumeSlider.SetValueWithoutNotify(sound.SFXVolume);
        muteToggle.SetIsOnWithoutNotify(sound.IsMuted);
        ShowVolume(masterVolumeText, sound.MasterVolume);
        ShowVolume(musicVolumeText, sound.MusicVolume);
        ShowVolume(sfxVolumeText, sound.SFXVolume);
    }

    public void SetMasterVolume(float value)
    {
        SoundManager.Instance?.SetMasterVolume(value);
        ShowVolume(masterVolumeText, value);
        audioSettingsChanged = true;
    }

    public void SetMusicVolume(float value)
    {
        SoundManager.Instance?.SetMusicVolume(value);
        ShowVolume(musicVolumeText, value);
        audioSettingsChanged = true;
    }

    public void SetSFXVolume(float value)
    {
        SoundManager.Instance?.SetSFXVolume(value);
        ShowVolume(sfxVolumeText, value);
        audioSettingsChanged = true;
    }

    public void SetMute(bool value)
    {
        SoundManager.Instance?.SetMute(value);
        audioSettingsChanged = true;
    }

    private static void ShowVolume(TMP_Text label, float value)
    {
        label.SetText("{0:0}%", Mathf.RoundToInt(value * 100f));
    }

    private void SaveAudioSettings()
    {
        if (!audioSettingsChanged)
            return;

        SoundManager.Instance?.SaveAudioSettings();
        audioSettingsChanged = false;
    }

    private static void PlayClick() => SoundManager.Instance?.PlayButtonClick();

    private void OnRectTransformDimensionsChange()
    {
        if (!initialized)
            return;

        if (pauseButton != null)
        {
            RectTransform buttonRect = (RectTransform)pauseButton.transform;
            Rect bounds = ((RectTransform)buttonRect.parent).rect;
            Vector2 margin = Vector2.Scale(buttonRect.rect.size, buttonRect.localScale) * 0.5f
                + Vector2.one * 12f;
            Vector2 anchor = bounds.min + Vector2.Scale(bounds.size, buttonRect.anchorMin);
            Vector2 available = Vector2.Max(Vector2.zero, bounds.size * 0.5f - margin);
            Vector2 center = bounds.center - anchor;
            buttonRect.anchoredPosition = new Vector2(
                Mathf.Clamp(pauseButtonPosition.x, center.x - available.x, center.x + available.x),
                Mathf.Clamp(pauseButtonPosition.y, center.y - available.y, center.y + available.y));
        }

        if (pauseOverlay.gameObject.activeSelf)
            FitPanels();
    }

    private void FitPanels()
    {
        Canvas.ForceUpdateCanvases();

        Vector2 available = pauseOverlay.rect.size - Vector2.one * 32f;
        if (available.x <= 0f || available.y <= 0f)
            return;

        FitPanel(pausePanel, available);
        FitPanel(settingsPanel, available);
    }

    private static void FitPanel(RectTransform panel, Vector2 available)
    {
        if (panel == null)
            return;

        Vector2 size = panel.rect.size;
        if (size.x <= 0f || size.y <= 0f)
            return;

        float scale = Mathf.Clamp(Mathf.Min(available.x / size.x, available.y / size.y), 0.01f, 1f);
        panel.localScale = Vector3.one * scale;
    }
}
