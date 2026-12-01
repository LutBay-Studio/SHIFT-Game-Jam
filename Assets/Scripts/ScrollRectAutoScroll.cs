using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Scrolls a ScrollRect so a given UI element is fully inside the viewport.
/// Attach to the same GameObject as the ScrollRect.
///
/// Usage:
///   - Call ScrollToTarget(rectTransform) / ScrollToTarget(gameObject) from code, or
///   - Enable "Follow Selection" to auto-scroll when keyboard/gamepad navigation
///     selects a child of the content.
/// </summary>
[RequireComponent(typeof(ScrollRect))]
public class ScrollRectAutoScroll : MonoBehaviour
{
    [Header("Behaviour")]
    [Tooltip("Extra space (in UI units) kept between the target and the viewport edge.")]
    [SerializeField] private Vector2 padding = new Vector2(16f, 16f);

    [Tooltip("0 = instant. Otherwise the time in seconds the scroll takes.")]
    [SerializeField] private float scrollDuration = 0.2f;

    [Tooltip("Scroll even if the target is already fully visible, centering it.")]
    [SerializeField] private bool alwaysCenter = false;

    [Header("Selection Following (keyboard / gamepad)")]
    [SerializeField] private bool followSelection = true;

    [SerializeField] private string finishScrollEventName;


    private ScrollRect scrollRect;
    private RectTransform viewport;
    private RectTransform content;
    private GameObject lastSelected;
    private Coroutine scrollRoutine;

    private static readonly Vector3[] corners = new Vector3[4];

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        content = scrollRect.content;
        viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : (RectTransform)scrollRect.transform;
    }

    private void Update()
    {
        if (!followSelection || EventSystem.current == null) return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == lastSelected) return;
        lastSelected = selected;

        if (selected != null && selected.transform.IsChildOf(content))
            ScrollToTarget(selected);
    }

    public void ScrollToTarget(GameObject target)
    {
        if (target != null && target.transform is RectTransform rt)
            ScrollToTarget(rt);
    }

    public void ScrollToTarget(RectTransform target)
    {
        if (target == null || content == null) return;

        // Make sure layout groups / content size fitters are up to date.
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        Rect targetRect = GetRectInContentSpace(target);
        Rect viewRect = GetRectInContentSpace(viewport);

        Vector2 delta = Vector2.zero;

        if (alwaysCenter)
        {
            delta = targetRect.center - viewRect.center;
        }
        else
        {
            // Shrink the viewport by padding so the target isn't flush to the edge.
            float padX = Mathf.Min(padding.x, viewRect.width * 0.5f);
            float padY = Mathf.Min(padding.y, viewRect.height * 0.5f);
            float viewMinX = viewRect.xMin + padX;
            float viewMaxX = viewRect.xMax - padX;
            float viewMinY = viewRect.yMin + padY;
            float viewMaxY = viewRect.yMax - padY;

            if (scrollRect.horizontal)
            {
                if (targetRect.xMin < viewMinX) delta.x = targetRect.xMin - viewMinX;
                else if (targetRect.xMax > viewMaxX) delta.x = targetRect.xMax - viewMaxX;
            }

            if (scrollRect.vertical)
            {
                if (targetRect.yMin < viewMinY) delta.y = targetRect.yMin - viewMinY;
                else if (targetRect.yMax > viewMaxY) delta.y = targetRect.yMax - viewMaxY;
            }
        }

        if (!scrollRect.horizontal) delta.x = 0f;
        if (!scrollRect.vertical) delta.y = 0f;
        if (delta == Vector2.zero)
        {
            // Already visible, nothing to scroll.
            FinishScroll(target);
            return;
        }

        // delta is in content-local units; convert to parent space and invert
        // (moving content opposite to the offset brings the target into view).
        Vector3 scale = content.localScale;
        Vector2 destination = content.anchoredPosition - new Vector2(delta.x * scale.x, delta.y * scale.y);

        if (scrollRoutine != null) StopCoroutine(scrollRoutine);

        if (scrollDuration <= 0f || !isActiveAndEnabled)
        {
            scrollRect.StopMovement();
            content.anchoredPosition = destination;
            FinishScroll(target);
        }
        else
        {
            scrollRoutine = StartCoroutine(AnimateTo(destination, target));
        }
    }

    private IEnumerator AnimateTo(Vector2 destination, RectTransform target)
    {
        scrollRect.StopMovement();
        Vector2 start = content.anchoredPosition;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / scrollDuration;
            float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            content.anchoredPosition = Vector2.LerpUnclamped(start, destination, eased);
            yield return null;
        }

        content.anchoredPosition = destination;
        scrollRoutine = null;
        FinishScroll(target);
    }

    private void FinishScroll(RectTransform target)
    {
        EventsManager.Instance.TriggerCustomEvent(finishScrollEventName);
    }

    /// <summary>Returns the bounding rect of a RectTransform expressed in the content's local space.</summary>
    private Rect GetRectInContentSpace(RectTransform rt)
    {
        rt.GetWorldCorners(corners);

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < 4; i++)
        {
            Vector3 local = content.InverseTransformPoint(corners[i]);
            min = Vector2.Min(min, local);
            max = Vector2.Max(max, local);
        }

        return new Rect(min, max - min);
    }
}