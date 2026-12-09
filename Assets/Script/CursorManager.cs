using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance
    {
        get;
        private set;
    }

    [Header("Mouse Prefabs")]
    [SerializeField] private GameObject mouseDefault;
    [SerializeField] private GameObject mouseHover;
    [SerializeField] private GameObject mouseClick;
    [SerializeField] private GameObject mouseLoading;
    [SerializeField] private GameObject mouseBlock;

    [Header("Cursor Settings")]
    [SerializeField, Min(1f)]
    private float cursorSize = 32f;

    [Header("Hotspots")]
    [SerializeField]
    private Vector2 defaultHotspot =
        new Vector2(0f, 1f);

    [SerializeField]
    private Vector2 hoverHotspot =
        new Vector2(0.5f, 1f);

    [SerializeField]
    private Vector2 clickHotspot =
        new Vector2(0.5f, 0.5f);

    [SerializeField]
    private Vector2 loadingHotspot =
        new Vector2(0.5f, 0.5f);

    [SerializeField]
    private Vector2 blockHotspot =
        new Vector2(0.5f, 0.5f);

    private Sprite defaultSprite;
    private Sprite hoverSprite;
    private Sprite clickSprite;
    private Sprite loadingSprite;
    private Sprite blockSprite;

    private RectTransform canvasRect;
    private Image cursorImage;
    private RectTransform cursorRect;

    private EventSystem pointerSystem;
    private PointerEventData pointerData;

    private readonly List<RaycastResult> results =
        new List<RaycastResult>();

    private enum CursorState
    {
        Default,
        Hover,
        Click,
        Loading,
        Block
    }

    private CursorState? currentState;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject prefab =
            Resources.Load<GameObject>("CursorManager");

        if (prefab != null)
            Instantiate(prefab);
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

        defaultSprite = GetSprite(mouseDefault);
        hoverSprite = GetSprite(mouseHover);
        clickSprite = GetSprite(mouseClick);
        loadingSprite = GetSprite(mouseLoading);
        blockSprite = GetSprite(mouseBlock);

        if (defaultSprite == null)
        {
            Debug.LogWarning(
                "Default cursor is missing.",
                this
            );

            enabled = false;
            return;
        }

        Canvas canvas = GetComponent<Canvas>();

        canvasRect =
            (RectTransform)canvas.transform;

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = short.MaxValue;

        GameObject imageObject = new GameObject(
            "CursorImage",
            typeof(RectTransform),
            typeof(Image)
        );

        imageObject.transform.SetParent(
            canvasRect,
            false
        );

        cursorImage =
            imageObject.GetComponent<Image>();

        cursorImage.enabled = false;
        cursorImage.raycastTarget = false;
        cursorImage.maskable = false;

        cursorRect = cursorImage.rectTransform;

        SetCursor(CursorState.Default);
    }

    private static Sprite GetSprite(GameObject prefab)
    {
        if (prefab != null &&
            prefab.TryGetComponent(
                out SpriteRenderer renderer))
        {
            return renderer.sprite;
        }

        return null;
    }

    private void LateUpdate()
    {
        if (cursorImage == null)
            return;

        Mouse mouse = Mouse.current;

        if (mouse == null ||
            !Application.isFocused ||
            Cursor.lockState != CursorLockMode.None)
        {
            SetCursorVisibility(false);
            return;
        }

        Vector2 position =
            mouse.position.ReadValue();

        if (position.x < 0f ||
            position.y < 0f ||
            position.x >= Screen.width ||
            position.y >= Screen.height ||
            !RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    position,
                    null,
                    out Vector2 localPosition))
        {
            SetCursorVisibility(false);
            return;
        }

        UpdateCursorState(
            position,
            mouse.leftButton.isPressed
        );

        cursorRect.localPosition = localPosition;

        SetCursorVisibility(true);
    }

    private void UpdateCursorState(
        Vector2 position,
        bool leftButtonPressed)
    {
        // Highest priority: scene loading
        if (SceneLoader.IsLoading)
        {
            SetCursor(CursorState.Loading);
            return;
        }

        Selectable selectable =
            GetHoveredSelectable(position);

        // Disabled button: show blocked cursor
        if (selectable != null &&
            !selectable.IsInteractable())
        {
            SetCursor(CursorState.Block);
            return;
        }

        if (leftButtonPressed)
        {
            SetCursor(CursorState.Click);
            return;
        }

        if (selectable != null)
        {
            SetCursor(CursorState.Hover);
            return;
        }

        SetCursor(CursorState.Default);
    }

    private Selectable GetHoveredSelectable(
        Vector2 position)
    {
        EventSystem eventSystem =
            EventSystem.current;

        if (eventSystem == null)
            return null;

        if (pointerData == null ||
            pointerSystem != eventSystem)
        {
            pointerSystem = eventSystem;

            pointerData =
                new PointerEventData(eventSystem);
        }

        pointerData.Reset();
        pointerData.position = position;

        results.Clear();

        eventSystem.RaycastAll(
            pointerData,
            results
        );

        foreach (RaycastResult result in results)
        {
            if (result.module is not GraphicRaycaster)
                continue;

            Selectable selectable =
                result.gameObject
                    .GetComponentInParent<Selectable>();

            return selectable != null &&
                   selectable.isActiveAndEnabled
                ? selectable
                : null;
        }

        return null;
    }

    private void SetCursor(CursorState state)
    {
        if (currentState == state)
            return;

        currentState = state;

        (Sprite sprite, Vector2 hotspot) =
            state switch
            {
                CursorState.Hover =>
                    (hoverSprite, hoverHotspot),

                CursorState.Click =>
                    (clickSprite, clickHotspot),

                CursorState.Loading =>
                    (loadingSprite, loadingHotspot),

                CursorState.Block =>
                    (blockSprite, blockHotspot),

                _ =>
                    (defaultSprite, defaultHotspot)
            };

        if (sprite == null)
        {
            sprite = defaultSprite;
            hotspot = defaultHotspot;
        }

        cursorImage.sprite = sprite;
        cursorRect.pivot = hotspot;

        Vector2 dimensions = sprite.rect.size;

        float scale = cursorSize /
            Mathf.Max(
                1f,
                Mathf.Max(
                    dimensions.x,
                    dimensions.y
                )
            );

        cursorRect.sizeDelta =
            dimensions * scale;
    }

    private void SetCursorVisibility(
        bool softwareVisible)
    {
        if (cursorImage != null)
            cursorImage.enabled = softwareVisible;

        bool systemVisible = !softwareVisible;

        if (Cursor.visible != systemVisible)
            Cursor.visible = systemVisible;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused && Instance == this)
            SetCursorVisibility(false);
    }

    private void OnDisable()
    {
        if (Instance == this)
            SetCursorVisibility(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}