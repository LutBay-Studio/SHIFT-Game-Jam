using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChatScrollViewHandler : MonoBehaviour
{
    private ScrollRect scrollRect;
    [SerializeField] private bool snapToBottom = true;
    private void Awake()
    {
        scrollRect = GetComponentInParent<ScrollRect>();
    }
    public void OnTransformChildrenChanged()
    {
        StartCoroutine(ScrollNextFrame());
    }

    private IEnumerator ScrollNextFrame()
    {
        // Wait until the end of the frame so Content Size Fitter updates the height
        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();

        // 1f is the top, 0f is the bottom
        scrollRect.verticalNormalizedPosition = snapToBottom ? 0f : 1.0f;
    }

}
