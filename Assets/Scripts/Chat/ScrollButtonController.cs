using UnityEngine;
using UnityEngine.UI;

public class ScrollButtonController : MonoBehaviour
{
    public ScrollRect scrollRect;
    [Range(0.01f, 1f)]
    public float scrollStep = 0.1f; // How far to scroll per click (10% of total height)

    public void ScrollUp()
    {
        if (scrollRect != null)
        {
            // Clamp ensures the value stays between 0 (bottom) and 1 (top)
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition + scrollStep);
        }
    }

    public void ScrollDown()
    {
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition - scrollStep);
        }
    }
}
