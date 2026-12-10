using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-150)]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Player")]
    public AudioClip musicBG;
    public AudioClip shoot;
    public AudioClip jump;
    public AudioClip hurt;
    public AudioClip gameOver;
    public AudioClip playerHurt;
    public AudioClip reachCheckpoint;
    public AudioClip gameOverFun;
    public AudioClip playerRun;
    public PlayerController _playerController;

    [Header("Enemy")]
    public AudioClip enemy_Disappear;
    public AudioClip enemyShoot;
    public AudioClip nuclearMonkeyMusic;
    public AudioClip appear;

    [Header("Boss")]
    public AudioClip bossAppear;
    public AudioClip bossDamage;
    public AudioClip bossAttack;
    public AudioClip bossDie;

    [Header("Level Music")]
    [SerializeField] private AudioClip level01Music;
    [SerializeField] private AudioClip level02Music;
    [SerializeField] private AudioClip level03Music;

    [Header("Menu Music")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip welcomeMusic;
    [SerializeField] private AudioClip storyMusic;
    [SerializeField] private AudioClip checkpointMusic;
    [SerializeField] private AudioClip replayMusic;
    [SerializeField] private AudioClip chooseMusic;

    [Header("UI Sound")]
    [SerializeField] private AudioClip buttonClick;

    [Header("Audio Sources")]
    public AudioSource nuclearMonkeySource;
    public AudioSource runSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource gameOverSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource loopSource;
    [SerializeField, Min(0f)] private float crossfadeDuration = 2f;

    [Header("Gameplay Music Volume")]
    [SerializeField, Range(0f, 1f)] private float backgroundMusicVolume = 0.3f;
    [SerializeField, Range(0f, 1f)] private float bossMusicVolume = 1f;

    private const string MasterKey = "MasterVolume";
    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";
    private const string MuteKey = "IsMuted";

    public float MasterVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 1f;
    public float SFXVolume { get; private set; } = 1f;
    public bool IsMuted { get; private set; }

    private bool playerDie;
    private bool bossMusicActive;
    private Coroutine crossfadeCoroutine;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int WebUI_IsMenuMusicActive();

    [DllImport("__Internal")]
    private static extern void WebUI_SetMenuMusicVolume(float volume);
#endif

    public enum SoundID
    {
        musicBG = 0,
        Shoot = 1,
        NoSFX = 2,
        Jump = 3,
        Hurt,
        Enemy_Disappear,
        GameOver,
        PlayerHurt,
        ReachCheckpoint,
        EnemyShoot,
        Appear,
        PlayerRun,
        BossAppear,
        BossDamage,
        BossAttack,
        BossDie,
        ButtonClick
    }

    public SoundID currentSound = SoundID.NoSFX;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigureSource(musicSource, true);
        ConfigureSource(nuclearMonkeySource, true);

        if (nuclearMonkeySource != null)
        {
            nuclearMonkeySource.playOnAwake = false;
            nuclearMonkeySource.Stop();
            nuclearMonkeySource.volume = 0f;
        }

        bossMusicActive = false;

        ConfigureSource(sfxSource, false);
        ConfigureSource(gameOverSource, false);
        ConfigureSource(runSource, true);
        ConfigureSource(uiSource, false);
        ConfigureSource(loopSource, true);
        if (uiSource != null)
            uiSource.ignoreListenerPause = true;

        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
        MusicVolume = LoadChannelVolume(MusicKey, "volume");
        SFXVolume = LoadChannelVolume(SFXKey, "fbx");
        IsMuted = PlayerPrefs.GetInt(MuteKey, PlayerPrefs.GetInt("mute", 0)) == 1;

#if UNITY_WEBGL && !UNITY_EDITOR
        SetBrowserMusicActive(WebUI_IsMenuMusicActive() != 0);
#endif
    }

    private static float LoadChannelVolume(string key, string legacyKey)
    {
        if (PlayerPrefs.HasKey(key))
            return Mathf.Clamp01(PlayerPrefs.GetFloat(key, 1f));

        // The old Settings screen initialized missing sliders to zero and saved them without applying them.
        float legacyVolume = PlayerPrefs.GetFloat(legacyKey, 1f);
        return legacyVolume > 0f ? Mathf.Clamp01(legacyVolume) : 1f;
    }

    private void Start()
    {
        if (Instance != this)
            return;

        ApplyAudioSettings();

        if (!bossMusicActive)
            PlayMusic(GetMusicForScene(SceneManager.GetActiveScene().name));
    }

    private void OnEnable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private static void ConfigureSource(AudioSource source, bool loop)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.loop = loop;
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        SetMixerVolume(MasterKey, IsMuted ? 0f : MasterVolume);
        UpdateBrowserMusicVolume();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        SetMixerVolume(MusicKey, MusicVolume);
        UpdateBrowserMusicVolume();
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp01(value);
        SetMixerVolume(SFXKey, SFXVolume);
    }

    public void SetMute(bool value)
    {
        IsMuted = value;
        SetMixerVolume(MasterKey, IsMuted ? 0f : MasterVolume);
        UpdateBrowserMusicVolume();
    }

    public void SetMuteFromWeb(int value) => SetMute(value != 0);

    public void ApplyAudioSettings()
    {
        SetMixerVolume(MasterKey, IsMuted ? 0f : MasterVolume);
        SetMixerVolume(MusicKey, MusicVolume);
        SetMixerVolume(SFXKey, SFXVolume);
        UpdateBrowserMusicVolume();
    }

    private void UpdateBrowserMusicVolume()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebUI_SetMenuMusicVolume(IsMuted ? 0f : backgroundMusicVolume * MasterVolume * MusicVolume);
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    internal void SetBrowserMusicActive(bool active)
    {
        if (musicSource != null)
            musicSource.mute = active;
        if (nuclearMonkeySource != null)
            nuclearMonkeySource.mute = active;
    }
#endif

    private void SetMixerVolume(string parameter, float volume)
    {
        float decibels = volume <= 0.0001f ? -80f : 20f * Mathf.Log10(volume);
        if (audioMixer == null || !audioMixer.SetFloat(parameter, decibels))
            Debug.LogWarning($"SoundManager: mixer parameter unavailable: {parameter}", this);
    }

    public void SaveAudioSettings()
    {
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        PlayerPrefs.SetFloat(SFXKey, SFXVolume);
        PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ResetAudioSettings()
    {
        MasterVolume = MusicVolume = SFXVolume = 1f;
        IsMuted = false;
        ApplyAudioSettings();
        SaveAudioSettings();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CancelCrossfade();

        if (nuclearMonkeySource != null)
        {
            nuclearMonkeySource.Stop();
            nuclearMonkeySource.volume = 0f;
        }

        bossMusicActive = false;
        StopSource(sfxSource);
        StopSource(gameOverSource);
        StopLoopSound();
        StopPlayerRun();
        playerDie = false;
        currentSound = SoundID.NoSFX;

        // Keep the current track playing across menu scenes that share it.
        AudioClip clip = GetMusicForScene(scene.name);
        if (clip != null && !scene.name.StartsWith("Level", System.StringComparison.Ordinal) &&
            musicSource != null && musicSource.isPlaying && musicSource.clip == clip &&
            Mathf.Approximately(musicSource.volume, backgroundMusicVolume))
            return;

        StopSource(musicSource);
        PlayMusic(clip);
    }

    private AudioClip GetMusicForScene(string sceneName)
    {
        return sceneName switch
        {
            SceneNames.Level01 => level01Music != null ? level01Music : musicBG,
            SceneNames.Level02 => level02Music != null ? level02Music : musicBG,
            SceneNames.Level03 => level03Music != null ? level03Music : musicBG,
            SceneNames.MainMenu or
            SceneNames.Setting or
            SceneNames.Choose or
            SceneNames.Checkpoint or
            SceneNames.Replay =>
                chooseMusic != null ? chooseMusic : mainMenuMusic,
            SceneNames.Welcome => welcomeMusic,
            SceneNames.Story => storyMusic,
            _ => null
        };
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null)
            return;

        CancelCrossfade();

        // Always stop boss music before playing background music.
        if (nuclearMonkeySource != null)
        {
            nuclearMonkeySource.Stop();
            nuclearMonkeySource.volume = 0f;
        }

        bossMusicActive = false;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.volume = backgroundMusicVolume;
        musicSource.Play();
    }

    public void StopBackgroundMusic()
    {
        CancelCrossfade();

        StopSource(musicSource);
        StopSource(nuclearMonkeySource);

        bossMusicActive = false;
    }

    public void MeetNuclearMonkey()
    {
        if (bossMusicActive || playerDie || nuclearMonkeyMusic == null ||
            musicSource == null || nuclearMonkeySource == null)
            return;

        bossMusicActive = true;
        nuclearMonkeySource.clip = nuclearMonkeyMusic;
        nuclearMonkeySource.loop = true;
        nuclearMonkeySource.volume = crossfadeDuration > 0f ? 0f : bossMusicVolume;
        nuclearMonkeySource.Play();

        if (crossfadeDuration > 0f)
            crossfadeCoroutine = StartCoroutine(CrossFadeMusic(crossfadeDuration));
        else
            musicSource.Stop();
    }

    private IEnumerator CrossFadeMusic(float duration)
    {
        float startingVolume = musicSource.volume;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return null;
            if (PauseManager.IsGameplaySuspended)
                continue;

            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            musicSource.volume = Mathf.Lerp(startingVolume, 0f, progress);
            nuclearMonkeySource.volume = Mathf.Lerp(0f, bossMusicVolume, progress);
        }

        musicSource.Stop();
        musicSource.volume = backgroundMusicVolume;
        nuclearMonkeySource.volume = bossMusicVolume;
        crossfadeCoroutine = null;
    }

    private void CancelCrossfade()
    {
        if (crossfadeCoroutine == null)
            return;

        StopCoroutine(crossfadeCoroutine);
        crossfadeCoroutine = null;
    }

    public void PlaySfx(SoundID sound)
    {
        switch (sound)
        {
            case SoundID.ButtonClick:
                PlayButtonClick();
                return;
            case SoundID.GameOver:
                PlayGameOver();
                return;
            case SoundID.musicBG:
                PlayMusic(musicBG);
                return;
            case SoundID.PlayerRun:
                StartPlayerRun();
                return;
        }

        AudioClip clip = sound switch
        {
            SoundID.Shoot => shoot,
            SoundID.Jump => jump,
            SoundID.Hurt => hurt,
            SoundID.PlayerHurt => playerHurt,
            SoundID.Enemy_Disappear => enemy_Disappear,
            SoundID.EnemyShoot => enemyShoot,
            SoundID.Appear => appear,
            SoundID.ReachCheckpoint => reachCheckpoint,
            SoundID.BossAppear => bossAppear,
            SoundID.BossDamage => bossDamage,
            SoundID.BossAttack => bossAttack,
            SoundID.BossDie => bossDie,
            _ => null
        };
        PlaySound(clip, false);
    }

    public void StartPlayerRun()
    {
        if (playerDie || PauseManager.IsGameplaySuspended || runSource == null ||
            playerRun == null || runSource.isPlaying)
            return;

        runSource.clip = playerRun;
        runSource.Play();
    }

    public void StopPlayerRun() => StopSource(runSource);

    public void PlaySound(AudioClip clip, bool loop)
    {
        if (clip == null || playerDie || PauseManager.IsGameplaySuspended)
            return;

        if (!loop)
        {
            if (sfxSource != null)
                sfxSource.PlayOneShot(clip);
            return;
        }

        if (loopSource == null || (loopSource.clip == clip && loopSource.isPlaying))
            return;

        loopSource.Stop();
        loopSource.clip = clip;
        loopSource.Play();
    }

    public void StopLoopSound() => StopSource(loopSource);

    public void PlayButtonClick() => PlayUISound(buttonClick);

    public void PlayUISound(AudioClip clip)
    {
        if (clip != null && uiSource != null)
            uiSource.PlayOneShot(clip);
    }

    private void PlayGameOver()
    {
        if (playerDie)
            return;

        playerDie = true;
        bossMusicActive = false;
        CancelCrossfade();
        StopSource(musicSource);
        StopSource(nuclearMonkeySource);
        StopSource(sfxSource);
        StopLoopSound();
        StopPlayerRun();

        if (gameOverSource != null && gameOver != null)
        {
            gameOverSource.clip = gameOver;
            gameOverSource.Play();
        }
    }

    private static void StopSource(AudioSource source)
    {
        if (source != null)
            source.Stop();
    }
}
