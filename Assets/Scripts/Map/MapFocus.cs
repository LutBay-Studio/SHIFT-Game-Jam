using System.Collections;
using System.Drawing;
using UnityEngine;

public class MapFocus : MonoBehaviour
{
    [SerializeField] private RectTransform viewport; // the visible area (usually has a Mask / RectMask2D)
    [SerializeField] private RectTransform map;     // the big map, child of viewport
    [SerializeField] private float focusDuration = 0.5f;
    [SerializeField] private bool clampToBounds = true;
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Coroutine moveRoutine;

    private void Awake()
    {
        foreach (RectTransform p in map)
            if (p != null) p.gameObject.SetActive(false);
    }

    // Call this with any point (a child of the map)
    public void FocusOn(RectTransform point, bool instant = false)
    {
        foreach (RectTransform p in map)
            if (p != null) p.gameObject.SetActive(p == point);


        // Point position in the map's local space
        Vector2 pointInMap = (Vector2)map.InverseTransformPoint(point.position);

        // Local position the map needs so that point sits at the viewport center.
        // Accounts for scale, so zooming the map still works.
        Vector2 target = -Vector2.Scale(pointInMap, map.localScale)
                         + GetPivotOffset();

        if (clampToBounds)
            target = ClampPosition(target);

        if (moveRoutine != null) StopCoroutine(moveRoutine);

        if (instant || focusDuration <= 0f)
            map.anchoredPosition = target;
        else
            moveRoutine = StartCoroutine(MoveTo(target));
    }

    // Offset so we're measuring relative to the map's pivot, not its center
    private Vector2 GetPivotOffset()
    {
        // Map's anchoredPosition is relative to its anchor inside the viewport.
        // This assumes map anchors are centered (0.5, 0.5) and pivot is (0.5, 0.5).
        return Vector2.zero;
    }

    private Vector2 ClampPosition(Vector2 pos)
    {
        Vector2 mapSize = Vector2.Scale(map.rect.size, map.localScale);
        Vector2 viewSize = viewport.rect.size;

        // How far the map can move from center before an edge shows
        Vector2 maxOffset = (mapSize - viewSize) * 0.5f;
        maxOffset.x = Mathf.Max(0, maxOffset.x); // if map is smaller than viewport, lock to center
        maxOffset.y = Mathf.Max(0, maxOffset.y);

        pos.x = Mathf.Clamp(pos.x, -maxOffset.x, maxOffset.x);
        pos.y = Mathf.Clamp(pos.y, -maxOffset.y, maxOffset.y);
        return pos;
    }

    private IEnumerator MoveTo(Vector2 target)
    {
        Vector2 start = map.anchoredPosition;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / focusDuration; // unscaled so it works while paused
            map.anchoredPosition = Vector2.LerpUnclamped(start, target, ease.Evaluate(Mathf.Clamp01(t)));
            yield return null;
        }
        map.anchoredPosition = target;
        moveRoutine = null;
    }
}