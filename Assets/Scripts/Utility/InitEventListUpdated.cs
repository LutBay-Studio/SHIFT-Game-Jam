using UnityEngine;

public class InitEventListUpdated : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private PostManager postMgr;
    [SerializeField] private ProfileManager profileMgr;

    [Header("Tags")]
    [SerializeField] private DropdownOptions tagOptions;

    [Header("User Data")]
    [SerializeField] private UserDatabase userDatabase;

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
        if (eventsMgr == null || userDatabase == null) return;

        foreach (UserInfo user in userDatabase.Users)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;

            eventsMgr.AddEditorEventToList(
                user.UserName,
                postMgr != null ? postMgr.FilterPostsByUser : null);

            eventsMgr.AddEditorEventToList(
                user.UserName, 
                profileMgr.ChangeProfileSideBar);
        }
    }

    [ContextMenu("Update Tag Event List")]
    public void UpdateTagEvent()
    {
        EventsManager eventsMgr = GetComponent<EventsManager>();
        if (eventsMgr == null || tagOptions == null || tagOptions.options == null) return;

        foreach (string tagOption in tagOptions.options)
        {
            if (string.IsNullOrEmpty(tagOption)) continue;

            eventsMgr.AddEditorEventToList(
                tagOption,
                postMgr != null ? postMgr.FilterPostsByTag : null);
        }
    }
#endif
}