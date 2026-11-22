using System.Collections.Generic;
using UnityEngine;

public class InitEventListUpdated : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private PostManager postMgr;
    
    [Header("Tags")]
    [SerializeField] private DropdownOptions tagOptions;
    
    [Header("User Data")]
    [SerializeField] private List<UserInfo> usersList = new List<UserInfo>();

    [ContextMenu("Update All Events (Users + Tags)")]
    public void UpdateAllEvents()
    {
        UpdateUsernameEvent();
        UpdateTagEvent();
    }

    [ContextMenu("Update Username Event List")]
    public void UpdateUsernameEvent()
    {
        EventsManager eventsMgr = GetComponent<EventsManager>();
        if (eventsMgr == null) return;

        foreach (UserInfo user in usersList)
        {
            if (user != null) // Remove if UserInfo is a struct
            {
                // Automatically assigns loginHandler.OnUserLoggedIn in the Inspector!
                eventsMgr.AddEditorEventToList(
                    user.UserName,
                    postMgr != null ? postMgr.FilterPostsByUser : null);
            }
        }
    }

    [ContextMenu("Update Tag Event List")]
    public void UpdateTagEvent()
    {
        EventsManager eventsMgr = GetComponent<EventsManager>();
        if (eventsMgr == null || tagOptions == null) return;

        foreach (string tagOption in tagOptions.options)
        {
            eventsMgr.AddEditorEventToList(
                tagOption,
                postMgr != null ? postMgr.FilterPostsByTag : null
            );
        }
    }
#endif
}