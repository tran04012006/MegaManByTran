using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TypewriterText : MonoBehaviour
{
    public GameObject nuclearDisappear;
    public GameObject enemy2;

    [Header("Character")]
    public GameObject player;
    public GameObject enemy;
    public SpriteRenderer[] playerPicture;

    [Header("Buttons")]
    public Button finish;
    [SerializeField] private Button exitButton;

    public SpriteRenderer dialogue;
    public static TypewriterText Instance;

    public string[] sentence =
    {
        "Nuclear Monkey! Stop this madness before it's too late!",
        "Too late, Mega Man. Soon, this entire world will belong to me!",
        "Then I'll stop you here and now!",
        "Hahahaaaa"
    };

    [Header("External Audio Source")]
    public AudioSource TypingSource;

    private Type _type;
    private bool next;
    private bool isLeaving;

    private void Start()
    {
        if (isLeaving)
            return;

        Instance = this;
        _type = GetComponent<Type>();

        player.SetActive(false);
        enemy.SetActive(true);
        finish.gameObject.SetActive(false);

        StartCoroutine(Dialogue());
    }

    private IEnumerator Dialogue()
    {
        dialogue.enabled = true;

        // Let Type.Start configure its audio source before typing begins.
        yield return null;

        foreach (string line in sentence)
        {
            next = false;
            player.SetActive(!player.activeSelf);
            enemy.SetActive(!enemy.activeSelf);

            yield return StartCoroutine(_type.TypeSentence(line));
            yield return new WaitUntil(() => next);
        }

        finish.gameObject.SetActive(true);

        if (nuclearDisappear != null && enemy != null)
            Instantiate(nuclearDisappear, enemy.transform.position, Quaternion.identity);

        if (nuclearDisappear != null && enemy2 != null)
            Instantiate(nuclearDisappear, enemy2.transform.position, Quaternion.identity);

        yield return new WaitForSeconds(0.1f);

        if (enemy != null)
            Destroy(enemy);

        if (enemy2 != null)
            Destroy(enemy2);
    }

    public void Next()
    {
        if (isLeaving || SceneLoader.IsLoading)
            return;

        SoundManager.Instance?.PlayButtonClick();
        next = true;
    }

    public void Finish() => EnterLevelOne();

    public void Exit() => EnterLevelOne();

    private void EnterLevelOne()
    {
        if (isLeaving || SceneLoader.IsLoading)
            return;

        isLeaving = true;
        SoundManager.Instance?.PlayButtonClick();
        GameManager.LoadLevel(0);

        if (!SceneLoader.IsLoading)
        {
            isLeaving = false;
            return;
        }

        StopAllCoroutines();
        StopTypingSound();

        if (finish != null)
            finish.interactable = false;

        if (exitButton != null)
            exitButton.interactable = false;
    }

    private void StopTypingSound()
    {
        if (TypingSource != null)
            TypingSource.Stop();

        if (_type == null)
            return;

        if (_type.TypingSource != null && _type.TypingSource != TypingSource)
            _type.TypingSource.Stop();

        _type.finish = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopTypingSound();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
