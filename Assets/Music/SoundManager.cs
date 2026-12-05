using System;
using System.Collections;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    private bool playerDie = false;

    [Header("Player")]
    public AudioClip musicBG;
    public AudioClip shoot;
    public AudioClip jump;
    public AudioClip hurt;
    public AudioClip gameOver; //sau khi enemy bi chet
    public AudioClip playerHurt;
    public AudioClip reachCheckpoint;
    public AudioClip gameOverFun;
    public AudioClip playerRun;
    public PlayerController _playerController;
    
    [Header("Enemy")]
    public AudioClip enemy_Disappear; //sau khi enemy bi chet
    public AudioClip enemyShoot;
    public AudioClip nuclearMonkeyMusic;
    public AudioClip appear;

    [Header("External audio source")] 
    public AudioSource nuclearMonkeySource;
    public AudioSource runSource;

    [Header("Boss")] 
    public AudioClip bossAppear;
    public AudioClip bossDamage;
    public AudioClip bossAttack;
    public AudioClip bossDie;



    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource gameOverSource;
    
    private AudioClip currentMusicBG;

    private bool isRunning = false;

    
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
        BossDie
    }

    public SoundID currentSound = SoundID.musicBG;

    private void OnEnable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        StopPlayerRun();

        StopAllCoroutines();

        nuclearMonkeySource.Stop();
        gameOverSource.Stop();
        sfxSource.Stop();

        playerDie = false;
        currentSound = SoundID.NoSFX;

        switch (scene.name)
        {
            case "Level01":
                PlayMusic(musicBG);
                break;

            case "Level02":
                PlayMusic(musicBG);
                break;

            case "Level03":
                PlayMusic(musicBG);
                break;

            default:
                musicSource.Stop();
                break;
        }
    }
    
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null)
            return;

        if (musicSource.clip == clip &&
            musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.volume = 1f;
        musicSource.Play();
    }
    
    // SoundManager.Instance.MeetNuclearMonkey();
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        runSource.clip = playerRun;
        runSource.loop = true;
    }
    
    

    private void Update()
    {
        //Debug.Log("currentSound: " + currentSound);
        updateSoundID(currentSound);

        //Debug.Log("runSource: " + runSource.isPlaying);

    }

    void updateSoundID(SoundID sound)
    {
        
        switch (sound)
        {
            case SoundID.BossDie:
                sfxSource.PlayOneShot(bossDie);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.BossAttack:
                sfxSource.PlayOneShot(bossAttack);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.BossAppear:
                sfxSource.PlayOneShot(bossAppear);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.BossDamage:
                sfxSource.PlayOneShot(bossDamage);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.EnemyShoot:
                sfxSource.PlayOneShot(enemyShoot);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.Appear:
                sfxSource.PlayOneShot(appear);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.Shoot:
                sfxSource.PlayOneShot(shoot);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.Jump:
                sfxSource.PlayOneShot(jump);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.Hurt:
                sfxSource.PlayOneShot(hurt);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.GameOver:
                if (!playerDie)
                {
                    playerDie = true;

                    StopAllCoroutines();

                    musicSource.Stop();
                    nuclearMonkeySource.Stop();

                    StopPlayerRun();

                    gameOverSource.clip = gameOver;
                    gameOverSource.loop = false;
                    gameOverSource.Play();
                }

                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.PlayerHurt:
                sfxSource.PlayOneShot(playerHurt);
                currentSound = SoundID.NoSFX;
                break;
            
            case SoundID.ReachCheckpoint:
                sfxSource.PlayOneShot(reachCheckpoint);
                currentSound = SoundID.NoSFX;
                break;
        }    
        
    }

    public void StartPlayerRun()
    {
        if (isRunning == false)
        {
            isRunning = true;
            runSource.Play();
        }
    }

    public void StopPlayerRun()
    {
        isRunning = false;
        runSource.Stop();
    }
    

    public void PlaySound(AudioClip clip, bool loop)
    {
        sfxSource.PlayOneShot(clip);
        sfxSource.loop = loop;
    }
    
    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(1f);
        gameOverSource.PlayOneShot(gameOverFun);
    }

    public void MeetNuclearMonkey()
    {
        ChangeMusicBG(nuclearMonkeyMusic);
    }

    void ChangeMusicBG(AudioClip newMusicBG)
    {
        StartCoroutine(CrossFadeMusic(newMusicBG, nuclearMonkeySource, 2f));
    }
    

    IEnumerator CrossFadeMusic(
        AudioClip newMusicBG,
        AudioSource nuclearMonkeySource,
        float duration)
    {
        float startVolume = musicSource.volume;

        nuclearMonkeySource.clip = newMusicBG;
        nuclearMonkeySource.loop = true;
        nuclearMonkeySource.volume = 0f;
        nuclearMonkeySource.Play();

        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;

            float progress = Mathf.Clamp01(t / duration);

            musicSource.volume =
                Mathf.Lerp(startVolume, 0f, progress);

            nuclearMonkeySource.volume =
                Mathf.Lerp(0f, 1f, progress);

            yield return null;
        }

        musicSource.Stop();
        musicSource.volume = startVolume;
        nuclearMonkeySource.volume = 1f;
    }
}
