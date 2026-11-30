using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
[RequireComponent(typeof(HyperlinkTextUpdateHandler))]
public class TMPLinkHandler : MonoBehaviour, IPointerClickHandler
{
    #region Variables
    private TMP_Text textMeshPro;
    private Canvas canvas;
    private Camera targetCamera;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        textMeshPro = GetComponent<TMP_Text>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            targetCamera = canvas.worldCamera;
        }
        else
        {
            targetCamera = null;
        }
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Logs the clicked link ID and forwards it to the EventsManager as a custom event.
    /// </summary>
    /// <param name="id">The ID of the clicked link tag.</param>
    private void HandleLinkClick(string id)
    {
        Debug.Log($"Clicked link with ID: {id}");
        EventsManager.Instance.TriggerCustomEvent(id);
    }
    #endregion

    #region Public API
    /// <summary>
    /// Checks whether the click intersected a link tag and handles it if so.
    /// </summary>
    /// <param name="eventData">The pointer event data for the click.</param>
    public void OnPointerClick(PointerEventData eventData)
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(textMeshPro, eventData.position, targetCamera);
        if (linkIndex != -1)
        {
            TMP_LinkInfo linkInfo = textMeshPro.textInfo.linkInfo[linkIndex];
            string linkID = linkInfo.GetLinkID();
            HandleLinkClick(linkID);
        }
    }
    #endregion
}