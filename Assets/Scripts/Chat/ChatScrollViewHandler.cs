using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChatScrollViewHandler : MonoBehaviour
{
    private ScrollRect scrollRect;
    [SerializeField] private bool snapToBottom = true;

    private int lastActiveChildCount;
    private Coroutine scrollRoutine;

    private void Awake()
    {
        scrollRect = GetComponentInParent<ScrollRect>();
        lastActiveChildCount = CountActiveChildren();
    }

    // Fires when children are added/removed/reparented
    private void OnTransformChildrenChanged()
    {
        RequestScroll();
    }

    // Catches children being enabled/disabled via SetActive
    private void LateUpdate()
    {
        int current = CountActiveChildren();
        if (current != lastActiveChildCount)
        {
            lastActiveChildCount = current;
            RequestScroll();
        }
    }

    private int CountActiveChildren()
    {
        int count = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
                count++;
        }
        return count;
    }

    private void RequestScroll()
    {
        if (!isActiveAndEnabled) return;

        // Avoid stacking multiple coroutines when many children change at once
        if (scrollRoutine != null)
            StopCoroutine(scrollRoutine);

        scrollRoutine = StartCoroutine(ScrollNextFrame());
    }

    private IEnumerator ScrollNextFrame()
    {
        // Wait until the end of the frame so Content Size Fitter updates the height
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();

        // 1f is the top, 0f is the bottom
        float target = snapToBottom ? 0f : 1f;

        // Guard: only set the position if we're not already there
        if (!Mathf.Approximately(scrollRect.verticalNormalizedPosition, target))
        {
            scrollRect.verticalNormalizedPosition = target;
        }

        scrollRoutine = null;
    }
}