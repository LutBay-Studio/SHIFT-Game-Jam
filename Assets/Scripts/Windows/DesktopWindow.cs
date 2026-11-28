using System;
using UnityEngine;
using UnityEngine.UI;

public class DesktopWindow : MonoBehaviour
{
    public RectTransform titleBar; // drag handle, a child of this panel

    [Header("Buttons")]
    [SerializeField] private Button minimizeButton;
    [SerializeField] private Button closeButton;

    [Header("State")]
    [SerializeField] private bool startOpen = true;

    [HideInInspector] public Canvas canvas;
    [HideInInspector] public RectTransform rect;

    public bool IsOpen { get; private set; }
    public bool IsFocused { get; private set; }

    // Fires with true when the window gains focus, false when it loses it.
    public event Action<bool> OnFocusChanged;

    private Vector2 defaultPosition;   // where you placed it in the editor
    private Vector2 lastPosition;      // where it was when last closed
    private bool hasBeenOpened;
    private WindowManager manager;

    void Awake()
    {
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>(); // the canvas that groups this window
        manager = FindFirstObjectByType<WindowManager>();

        // anchoredPosition is resolution/scale independent, unlike rect.position
        defaultPosition = rect.anchoredPosition;
        lastPosition = defaultPosition;

        if (minimizeButton != null) minimizeButton.onClick.AddListener(Minimize);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    void Start()
    {
        if (startOpen)
        {
            IsOpen = true;
            hasBeenOpened = true;
        }
        else
        {
            MoveOffscreen();
        }
    }

    public void Open()
    {
        if (IsOpen)
        {
            manager?.BringToFront(this);
            return;
        }

        // First time -> default position, afterwards -> last position
        rect.anchoredPosition = hasBeenOpened ? lastPosition : defaultPosition;
        hasBeenOpened = true;
        IsOpen = true;

        manager?.BringToFront(this);
    }

    public void Close()
    {
        if (!IsOpen) return;

        lastPosition = rect.anchoredPosition;
        MoveOffscreen();
        IsOpen = false;

        manager?.NotifyClosed(this); // drops focus if this window had it
    }

    // Same behaviour as Close for now; separate so you can change it later
    // (e.g. keep a taskbar entry for minimized windows).
    public void Minimize() => Close();

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    // Called by WindowManager only.
    public void SetFocused(bool focused)
    {
        if (IsFocused == focused) return;
        IsFocused = focused;
        OnFocusChanged?.Invoke(focused);
    }

    private void MoveOffscreen()
    {
        Vector3 target = manager != null ? manager.OffscreenPosition : new Vector3(-10000f, -10000f, 0f);
        rect.position = target;
    }
}