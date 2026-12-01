using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Add this to any object in your scene and assign the hint prefab
/// (empty GameObject with a child Image of a cursor) plus a click sprite. Then call:
///     clickHint.Show(someRectTransform);
/// The prefab is spawned over the target, periodically swaps between the normal and
/// click sprite, and is destroyed when the target is clicked.
/// If the target has a Button, its onClick is used. Otherwise a click inside the target's rect counts.
/// The prefab needs no script of its own.
/// </summary>
public class ClickHint : MonoBehaviour
{
    [Header("Prefab: empty GameObject with a child Image (cursor)")]
    [SerializeField] private GameObject hintPrefab;

    [Header("Sprites")]
    [Tooltip("Leave empty to use whatever sprite the prefab's Image already has.")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite clickSprite;

    [Header("Timing (seconds)")]
    [SerializeField] private float normalDuration = 0.9f;  // time showing the normal sprite
    [SerializeField] private float clickDuration = 0.25f;  // time showing the click sprite

    private RectTransform target;
    private Button targetButton;
    private RectTransform instance;
    private Image cursorImage;
    private Sprite defaultSprite;
    private float timer;
    private bool showingClick;
    private string clickedEventName;

    /// <summary>Spawns the hint over the given RectTransform.</summary>
    public void Show(RectTransform targetRect)
    {
        Hide();

        if (hintPrefab == null || targetRect == null)
        {
            Debug.LogWarning("ClickHint.Show: prefab or target is null.", this);
            return;
        }

        Canvas canvas = targetRect.GetComponentInParent<Canvas>();
        Transform parent = canvas != null ? canvas.rootCanvas.transform : targetRect;

        GameObject go = Instantiate(hintPrefab, parent);
        instance = go.GetComponent<RectTransform>();
        if (instance == null) instance = go.AddComponent<RectTransform>(); // in case prefab root is a plain Transform
        instance.SetAsLastSibling(); // draw on top

        // Never block the click we're waiting for.
        foreach (Graphic g in go.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;

        cursorImage = go.GetComponentInChildren<Image>(true);
        defaultSprite = normalSprite != null ? normalSprite : (cursorImage != null ? cursorImage.sprite : null);

        target = targetRect;

        // If the target is a button, wait for its onClick.
        targetButton = targetRect.GetComponent<Button>();
        if (targetButton != null)
            targetButton.onClick.AddListener(OnTargetClicked);

        timer = 0f;
        SetClickState(false);
        FollowTarget();
    }

    public void SetClickedEventName(string name)
    {
        clickedEventName = name;
    }

    /// <summary>Removes the hint if it's showing.</summary>
    public void Hide()
    {
        if (targetButton != null)
            targetButton.onClick.RemoveListener(OnTargetClicked);
        targetButton = null;

        if (instance != null) Destroy(instance.gameObject);
        instance = null;
        cursorImage = null;
        target = null;
    }

    private void Update()
    {
        if (instance == null) return;

        if (target == null) { Hide(); return; }

        FollowTarget();
        Animate();

        // Fallback for targets with no Button: click must land inside the target rect.
        if (targetButton == null && ClickedOnTarget())
            OnTargetClicked();
    }

    private void OnTargetClicked()
    {
        Hide();
        EventsManager.Instance.TriggerCustomEvent(clickedEventName);
    }

    // Centers the hint on the target (works for Overlay and Camera canvases).
    private void FollowTarget()
    {
        instance.position = target.TransformPoint(target.rect.center);
        instance.SetAsLastSibling();
    }

    // Swaps between normal and click sprite on a repeating timer.
    private void Animate()
    {
        timer += Time.unscaledDeltaTime;
        float limit = showingClick ? clickDuration : normalDuration;

        if (timer >= limit)
        {
            timer = 0f;
            SetClickState(!showingClick);
        }
    }

    private void SetClickState(bool click)
    {
        showingClick = click;
        if (cursorImage == null) return;

        Sprite s = click && clickSprite != null ? clickSprite : defaultSprite;
        if (s != null) cursorImage.sprite = s;
    }

    private bool ClickedOnTarget()
    {
        if (!ClickedThisFrame()) return false;

#if ENABLE_INPUT_SYSTEM
        Vector2 pos = Mouse.current.position.ReadValue();
#else
        Vector2 pos = Input.mousePosition;
#endif

        Canvas canvas = target.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? canvas.worldCamera : null;

        return RectTransformUtility.RectangleContainsScreenPoint(target, pos, cam);
    }

    private static bool ClickedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private void OnDestroy() => Hide();
}