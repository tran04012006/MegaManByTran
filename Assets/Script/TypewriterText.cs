using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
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
    private EventSystem storyEventSystem;
    private bool previousSendNavigationEvents;

    private void Start()
    {
        if (isLeaving)
            return;

        Instance = this;
        _type = GetComponent<Type>();
        storyEventSystem = EventSystem.current;
        if (storyEventSystem != null)
        {
            previousSendNavigationEvents = storyEventSystem.sendNavigationEvents;
            storyEventSystem.sendNavigationEvents = false;
        }

        player.SetActive(false);
        enemy.SetActive(true);
        finish.gameObject.SetActive(false);

        StartCoroutine(Dialogue());
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (isLeaving || SceneLoader.IsLoading || !Application.isFocused ||
            Instance != this || keyboard == null || KeyboardNavigation.LastUIInputFrame == Time.frameCount)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            KeyboardNavigation.MarkKeyboardInput();
            Exit();
        }
        else if (KeyboardNavigation.ConfirmPressed(keyboard))
        {
            KeyboardNavigation.MarkKeyboardInput();
            if (finish != null && finish.gameObject.activeInHierarchy)
                Finish();
            else
                Next();
        }
    }

   private IEnumerator Dialogue()
{
    if (dialogue != null)
        dialogue.enabled = true;

    yield return null;

    foreach (string line in sentence)
    {
        next = false;

        player.SetActive(!player.activeSelf);
        enemy.SetActive(!enemy.activeSelf);

        // Start typing without waiting for completion
        Coroutine typingCoroutine =
            StartCoroutine(_type.TypeSentence(line));

        // Wait for the player to press Next
        yield return new WaitUntil(() => next);

        // Stop typing the current sentence
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        // Stop the current typing sound
        StopTypingSound();
    }

    finish.gameObject.SetActive(true);

    if (nuclearDisappear != null && enemy != null)
    {
        Instantiate(
            nuclearDisappear,
            enemy.transform.position,
            Quaternion.identity
        );
    }

    if (nuclearDisappear != null && enemy2 != null)
    {
        Instantiate(
            nuclearDisappear,
            enemy2.transform.position,
            Quaternion.identity
        );
    }

    yield return new WaitForSeconds(0.1f);

    if (enemy != null)
        Destroy(enemy);

    if (enemy2 != null)
        Destroy(enemy2);
}

    public void Next()
    {
        Debug.Log($"NEXT CLICKED: isLeaving={isLeaving}, IsLoading={SceneLoader.IsLoading}, TimeScale={Time.timeScale}");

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
        if (storyEventSystem != null)
            storyEventSystem.sendNavigationEvents = previousSendNavigationEvents;

        StopAllCoroutines();
        StopTypingSound();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
