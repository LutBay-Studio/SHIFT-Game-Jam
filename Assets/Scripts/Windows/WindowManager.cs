using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class WindowManager : MonoBehaviour
{
    [SerializeField] List<Canvas> canvasOrder = new(); // back to front
    [SerializeField] int baseSortingOrder = 0;
    [SerializeField] bool clampToScreen = true;

    readonly List<RaycastResult> results = new();
    DesktopWindow dragging;
    Vector2 grabOffset;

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

        BringCanvasToFront(window.canvas);
        window.transform.SetAsLastSibling(); // order within the canvas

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

    public void BringCanvasToFront(Canvas canvas)
    {
        if (canvasOrder[^1] == canvas) return;
        canvasOrder.Remove(canvas);
        canvasOrder.Add(canvas);
        ApplySortingOrder();
    }

    void ApplySortingOrder()
    {
        for (int i = 0; i < canvasOrder.Count; i++)
            canvasOrder[i].sortingOrder = baseSortingOrder + i;
    }
}