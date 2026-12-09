using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class KeyboardNavigation : MonoBehaviour
{
    public enum NavigationContext { Menu, Pause, EndingDialogue }

    [Header("Context")]
    [SerializeField] private NavigationContext context;
    [Header("Navigation Order")]
    [SerializeField] private Selectable[] controls;
    [SerializeField] private Selectable defaultControl;
    [Header("Back Action")]
    [SerializeField] private UnityEvent onBack;
    [Header("Slider Settings")]
    [SerializeField, Range(0.01f, 1f)] private float sliderStep = 0.05f;
    [Header("Focus Appearance")]
    [SerializeField] private bool showFocusFrame = true;
    [SerializeField] private Color focusColor = Color.yellow;
    [SerializeField, Min(1f)] private float frameThickness = 3f;

    public static bool IsKeyboardMode { get; private set; }
    public static int LastUIInputFrame { get; private set; } = -1;

    private static KeyboardNavigation activeNavigation;
    private readonly List<Selectable> available = new List<Selectable>();
    private EventSystem ownedEventSystem;
    private bool previousSendNavigationEvents;
    private RectTransform focusFrame;
    private Selectable focusedControl;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        IsKeyboardMode = false;
        LastUIInputFrame = -1;
        activeNavigation = null;
    }

    internal static void MarkKeyboardInput()
    {
        IsKeyboardMode = true;
        LastUIInputFrame = Time.frameCount;
    }

    internal static bool ConfirmPressed(Keyboard keyboard) =>
        keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
        keyboard.spaceKey.wasPressedThisFrame;

    private bool CanNavigate()
    {
        if (SceneLoader.IsLoading || !Application.isFocused)
            return false;

        return context switch
        {
            NavigationContext.Pause => PauseManager.IsPaused,
            NavigationContext.EndingDialogue => !PauseManager.IsPaused &&
                GameManager.Instance != null && GameManager.Instance.IsLevelEnding,
            _ => !PauseManager.IsPaused
        };
    }

    private void Update()
    {
        EventSystem system = EventSystem.current;
        if (system == null || !CanNavigate())
        {
            ReleaseNavigation();
            return;
        }

        RefreshAvailableControls();
        AcquireNavigation(system);

        Mouse mouse = Mouse.current;
        if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0.01f || mouse.leftButton.wasPressedThisFrame))
            IsKeyboardMode = false;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && LastUIInputFrame != Time.frameCount)
            HandleKeyboard(keyboard, system);

        if (ownedEventSystem == system)
            UpdateFocusFrame(GetCurrentControl(system));
    }

    private void HandleKeyboard(Keyboard keyboard, EventSystem system)
    {
        if (context == NavigationContext.Menu && keyboard.escapeKey.wasPressedThisFrame)
        {
            MarkKeyboardInput();
            onBack?.Invoke();
            return;
        }

        bool left = keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame;
        bool right = keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame;
        bool up = keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame;
        bool down = keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame;
        bool tab = keyboard.tabKey.wasPressedThisFrame;
        bool submit = ConfirmPressed(keyboard);
        if (available.Count == 0 || !(left || right || up || down || tab || submit))
            return;

        MarkKeyboardInput();
        Selectable current = GetCurrentControl(system);
        if (current == null)
        {
            SelectDefault(system);
            return;
        }

        if (submit)
            ExecuteEvents.Execute(current.gameObject, new BaseEventData(system), ExecuteEvents.submitHandler);
        else if (tab)
            MoveSequential(current, keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed ? -1 : 1, system);
        else if (current is Slider slider && (left || right))
        {
            float step = slider.wholeNumbers ? 1f : (slider.maxValue - slider.minValue) * sliderStep;
            slider.value += right ? step : -step;
        }
        else
            MoveSpatial(current, left ? Vector2.left : right ? Vector2.right : up ? Vector2.up : Vector2.down, system);
    }

    private void RefreshAvailableControls()
    {
        available.Clear();
        if (controls == null)
            return;

        foreach (Selectable control in controls)
        {
            if (control != null && control.isActiveAndEnabled && control.IsInteractable() && !available.Contains(control))
                available.Add(control);
        }
    }

    private void AcquireNavigation(EventSystem system)
    {
        if (activeNavigation == this && ownedEventSystem == system)
            return;

        activeNavigation?.ReleaseNavigation();
        activeNavigation = this;
        ownedEventSystem = system;
        previousSendNavigationEvents = system.sendNavigationEvents;
        system.sendNavigationEvents = false;
        if (GetCurrentControl(system) == null)
            SelectDefault(system);
    }

    private void ReleaseNavigation()
    {
        if (focusFrame != null)
            focusFrame.gameObject.SetActive(false);

        if (ownedEventSystem != null)
        {
            ownedEventSystem.sendNavigationEvents = previousSendNavigationEvents;
            if (GetCurrentControl(ownedEventSystem) != null)
                ownedEventSystem.SetSelectedGameObject(null);
        }

        if (activeNavigation == this)
            activeNavigation = null;

        ownedEventSystem = null;
    }

    private Selectable GetCurrentControl(EventSystem system)
    {
        GameObject selected = system.currentSelectedGameObject;
        if (selected != null && selected.TryGetComponent(out Selectable selectable) && available.Contains(selectable))
            return selectable;

        return null;
    }

    private void SelectDefault(EventSystem system)
    {
        if (available.Count == 0)
            return;

        Selectable target = available.Contains(defaultControl) ? defaultControl : available[0];
        system.SetSelectedGameObject(target.gameObject);
    }

    private void MoveSequential(Selectable current, int step, EventSystem system)
    {
        int index = (available.IndexOf(current) + step + available.Count) % available.Count;
        system.SetSelectedGameObject(available[index].gameObject);
    }

    private void MoveSpatial(Selectable current, Vector2 direction, EventSystem system)
    {
        Vector2 origin = GetScreenCenter(current);
        Selectable best = null;
        float bestScore = float.PositiveInfinity;
        foreach (Selectable candidate in available)
        {
            if (candidate == current)
                continue;

            Vector2 delta = GetScreenCenter(candidate) - origin;
            float forward = Vector2.Dot(delta, direction);
            if (forward <= 1f)
                continue;

            float sideways = Mathf.Abs(delta.x * direction.y - delta.y * direction.x);
            float score = forward + sideways * 3f;
            if (score < bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }

        if (best != null)
            system.SetSelectedGameObject(best.gameObject);
        else
            MoveSequential(current, direction.x > 0f || direction.y < 0f ? 1 : -1, system);
    }

    private static Vector2 GetScreenCenter(Selectable control)
    {
        RectTransform rect = (RectTransform)control.transform;
        Canvas canvas = control.GetComponentInParent<Canvas>();
        Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        return RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
    }

    private void UpdateFocusFrame(Selectable target)
    {
        if (!showFocusFrame || !IsKeyboardMode || target == null)
        {
            if (focusFrame != null)
                focusFrame.gameObject.SetActive(false);
            return;
        }

        if (focusFrame == null)
        {
            focusFrame = new GameObject("KeyboardFocusFrame", typeof(RectTransform)).GetComponent<RectTransform>();
            CreateBorder(Vector2.up);
            CreateBorder(Vector2.down);
            CreateBorder(Vector2.left);
            CreateBorder(Vector2.right);
        }

        if (focusedControl != target)
        {
            focusedControl = target;
            focusFrame.SetParent(target.transform, false);
            focusFrame.anchorMin = Vector2.zero;
            focusFrame.anchorMax = Vector2.one;
            focusFrame.offsetMin = -Vector2.one * 4f;
            focusFrame.offsetMax = Vector2.one * 4f;
            focusFrame.SetAsLastSibling();
        }

        focusFrame.gameObject.SetActive(true);
    }

    private void CreateBorder(Vector2 edge)
    {
        Image image = new GameObject("Border", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        RectTransform rect = image.rectTransform;
        rect.SetParent(focusFrame, false);
        image.color = focusColor;
        image.raycastTarget = false;

        bool horizontal = edge.y != 0f;
        float anchor = edge.x > 0f || edge.y > 0f ? 1f : 0f;
        rect.anchorMin = horizontal ? new Vector2(0f, anchor) : new Vector2(anchor, 0f);
        rect.anchorMax = horizontal ? new Vector2(1f, anchor) : new Vector2(anchor, 1f);
        rect.sizeDelta = horizontal ? new Vector2(0f, frameThickness) : new Vector2(frameThickness, 0f);
        rect.anchoredPosition = Vector2.zero;
    }

    private void OnDisable() => ReleaseNavigation();

    private void OnDestroy()
    {
        if (focusFrame != null)
            Destroy(focusFrame.gameObject);
    }
}
