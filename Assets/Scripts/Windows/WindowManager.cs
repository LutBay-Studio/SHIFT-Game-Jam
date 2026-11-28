using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class WindowManager : MonoBehaviour
{
    [SerializeField] List<Canvas> canvasOrder = new(); // back to front
    [SerializeField] int baseSortingOrder = 0;
    [SerializeField] bool clampToScreen = true;

    [Tooltip("Empty GameObject placed outside the screen. Closed windows are moved here.")]
    [SerializeField] Transform offscreenPoint;

    readonly List<RaycastResult> results = new();
    DesktopWindow dragging;
    DesktopWindow focused;
    Vector2 grabOffset;

    // Where closed windows go. Falls back to a far-away point if none is assigned.
    public Vector3 OffscreenPosition =>
        offscreenPoint != null ? offscreenPoint.position : new Vector3(-10000f, -10000f, 0f);

    void Start() => ApplySortingOrder();

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;

        Vector2 pos = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame) OnPress(pos);
        else if (dragging != null && pointer.press.isPressed) OnDrag(pos);

        if (pointer.press.wasReleasedThisFrame) dragging = null;
    }

    void OnPress(Vector2 screenPos)
    {
        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        results.Clear();
        EventSystem.current.RaycastAll(data, results);
        if (results.Count == 0) return;

        GameObject hit = results[0].gameObject;
        var window = hit.GetComponentInParent<DesktopWindow>();
        if (window == null || !canvasOrder.Contains(window.canvas)) return;

        BringToFront(window);

        // Drag only from the title bar, and not when a button on it was hit
        bool onTitleBar = hit.transform.IsChildOf(window.titleBar);
        if (onTitleBar && hit.GetComponentInParent<UnityEngine.UI.Selectable>() == null)
        {
            dragging = window;
            grabOffset = (Vector2)window.rect.position - screenPos;
        }
    }

    void OnDrag(Vector2 screenPos)
    {
        Vector2 target = screenPos + grabOffset;
        if (clampToScreen)
        {
            target.x = Mathf.Clamp(target.x, 0, Screen.width);
            target.y = Mathf.Clamp(target.y, 0, Screen.height);
        }
        dragging.rect.position = target;
    }

    public void BringToFront(DesktopWindow window)
    {
        if (!canvasOrder.Contains(window.canvas)) return;

        BringCanvasToFront(window.canvas);
        window.transform.SetAsLastSibling(); // order within the canvas
        SetFocused(window);
    }

    // Called by DesktopWindow when it closes/minimizes.
    public void NotifyClosed(DesktopWindow window)
    {
        if (focused == window) SetFocused(null);
    }

    public void BringCanvasToFront(Canvas canvas)
    {
        if (canvasOrder[^1] == canvas) return;
        canvasOrder.Remove(canvas);
        canvasOrder.Add(canvas);
        ApplySortingOrder();
    }

    void SetFocused(DesktopWindow window)
    {
        if (focused == window) return;

        DesktopWindow previous = focused;
        focused = window;

        if (previous != null) previous.SetFocused(false);
        if (window != null) window.SetFocused(true);
    }

    void ApplySortingOrder()
    {
        for (int i = 0; i < canvasOrder.Count; i++)
            canvasOrder[i].sortingOrder = baseSortingOrder + i;
    }
}