using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class ChatsListHandler : MonoBehaviour
{
    [Serializable]
    private class ChatEntry
    {
        public UserInfo npc;
        public ChatStatusView view;
        public ChatManager room;
    }

    [Header("Player")]
    [SerializeField] private UserInfo playerInfo;
    [SerializeField] private Image userIconImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image statusIndicatorImage;

    [Header("NPCs")]
    [SerializeField] private UserDatabase npcDatabase;

    [Header("Chat list")]
    [SerializeField] private RectTransform onlineListRectTransform;
    [SerializeField] private RectTransform offlineListRectTransform;
    [SerializeField] private GameObject chatStatusPrefab;
    [SerializeField] private Color onlineColor = Color.green;
    [SerializeField] private Color offlineColor = Color.red;

    [Header("Chat rooms")]
    [SerializeField] private GameObject chatRoomPrefab;
    [SerializeField] private RectTransform chatRoomContainer;

    [Header("Generated (do not edit by hand)")]
    [SerializeField] private List<ChatEntry> entries = new();

    private readonly Dictionary<UserInfo, ChatStatusView> views = new();
    private readonly Dictionary<UserInfo, DesktopWindow> chatWindows = new();

    private void Awake()
    {
        userIconImage.sprite = playerInfo.UserIcon;
        usernameText.text = playerInfo.UserName;

        foreach (ChatEntry entry in entries)
        {
            if (entry.npc == null || entry.view == null || entry.room == null) continue;

            DesktopWindow window = entry.room.GetComponent<DesktopWindow>();
            if (window == null)
            {
                Debug.LogWarning($"Chat room prefab for {entry.npc.UserName} has no DesktopWindow.", entry.room);
                continue;
            }

            views[entry.npc] = entry.view;
            chatWindows[entry.npc] = window;

            // Generated rooms are saved inactive in the editor. They must be active
            // so the window can run; DesktopWindow (Start Open = false) hides it off screen.
            entry.room.gameObject.SetActive(true);

            // Always sync name/icon/color/profile pictures from the UserInfo
            // so editor changes never require regenerating.
            ApplyNpcVisuals(entry);

            // Show/hide the unread badge on the list entry
            entry.room.OnUnreadChanged += entry.view.SetUnread;

            UserInfo captured = entry.npc;
            entry.view.GetComponentInChildren<Button>().onClick.AddListener(() => OpenChat(captured));
        }
    }

    private void OnEnable()
    {
        playerInfo.OnOnlineStatusChanged += UpdatePlayerStatus;
        UpdatePlayerStatus(playerInfo);

        foreach (KeyValuePair<UserInfo, ChatStatusView> pair in views)
        {
            pair.Key.OnOnlineStatusChanged += UpdateFriendsStatusList;
            MoveToCorrectList(pair.Key);
        }
    }

    private void OnDisable()
    {
        playerInfo.OnOnlineStatusChanged -= UpdatePlayerStatus;

        foreach (UserInfo npc in views.Keys)
            npc.OnOnlineStatusChanged -= UpdateFriendsStatusList;
    }

    // ---------- Chat windows ----------

    // Opens the chat window. First time -> default position, afterwards -> last position.
    // If it's already open, DesktopWindow just brings it to the front.
    // Closing is handled by each window's own close/minimize buttons.
    public void OpenChat(UserInfo npc)
    {
        if (chatWindows.TryGetValue(npc, out DesktopWindow window))
            window.Open();
    }

    // ---------- Status handling ----------

    private void UpdatePlayerStatus(UserInfo user)
    {
        statusText.text = user.OnlineStatus ? "Online" : "Offline";
        statusIndicatorImage.color = GetStatusColor(user);
    }

    private void UpdateFriendsStatusList(UserInfo npc)
    {
        views[npc].UpdateStatus(GetStatusColor(npc));
        chatWindows[npc].GetComponent<ChatManager>().GetChatIndicator().color = GetStatusColor(npc);
        if(npc.OnlineStatus == false)chatWindows[npc].GetComponent<ChatManager>().SpawnOfflineMessage();
        MoveToCorrectList(npc);
    }

    private void MoveToCorrectList(UserInfo npc)
    {
        RectTransform target = npc.OnlineStatus ? onlineListRectTransform : offlineListRectTransform;
        views[npc].transform.SetParent(target, false);
        views[npc].transform.SetSiblingIndex(1);
    }

    private Color GetStatusColor(UserInfo user) => user.OnlineStatus ? onlineColor : offlineColor;

    // Applies everything that comes from the UserInfo to the spawned objects.
    private void ApplyNpcVisuals(ChatEntry entry)
    {
        Color color = GetStatusColor(entry.npc);

        entry.view.Setup(entry.npc, color);

        entry.room.GetHeaderText().text = entry.npc.UserName;
        entry.room.GetChatIndicator().color = color;
        entry.room.SetProfiles(entry.npc, playerInfo);
    }

#if UNITY_EDITOR
    // ---------- Editor tools (right-click the component header) ----------

    [ContextMenu("Generate Chats")]
    private void GenerateChats()
    {
        if (npcDatabase == null || chatStatusPrefab == null || chatRoomPrefab == null)
        {
            Debug.LogWarning("ChatsListHandler: assign npcDatabase and both prefabs first.", this);
            return;
        }

        Undo.RegisterCompleteObjectUndo(this, "Generate Chats");

        ClearGenerated();

        // Player header preview
        if (playerInfo != null)
        {
            userIconImage.sprite = playerInfo.UserIcon;
            usernameText.text = playerInfo.UserName;
            statusText.text = playerInfo.OnlineStatus ? "Online" : "Offline";
            statusIndicatorImage.color = GetStatusColor(playerInfo);
            EditorUtility.SetDirty(userIconImage);
            EditorUtility.SetDirty(usernameText);
            EditorUtility.SetDirty(statusText);
            EditorUtility.SetDirty(statusIndicatorImage);
        }

        foreach (UserInfo npc in npcDatabase.Users)
        {
            if (npc == null) continue;

            RectTransform listParent = npc.OnlineStatus ? onlineListRectTransform : offlineListRectTransform;

            // Status view
            GameObject viewObj = (GameObject)PrefabUtility.InstantiatePrefab(chatStatusPrefab, listParent);
            Undo.RegisterCreatedObjectUndo(viewObj, "Generate Chats");
            viewObj.name = $"ChatStatus_{npc.UserName}";
            viewObj.transform.SetSiblingIndex(1);

            // Chat room
            GameObject roomObj = (GameObject)PrefabUtility.InstantiatePrefab(chatRoomPrefab, chatRoomContainer);
            Undo.RegisterCreatedObjectUndo(roomObj, "Generate Chats");
            roomObj.name = $"ChatRoom_{npc.UserName}";

            ChatEntry entry = new ChatEntry
            {
                npc = npc,
                view = viewObj.GetComponent<ChatStatusView>(),
                room = roomObj.GetComponent<ChatManager>()
            };

            ApplyNpcVisuals(entry);
            MarkEntryDirty(entry);

            // Only keeps the editor tidy. Awake re-activates it at runtime.
            roomObj.SetActive(false);

            entries.Add(entry);
        }

        EditorUtility.SetDirty(this);
        if (!Application.isPlaying)
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    [ContextMenu("Refresh Chats")]
    private void RefreshChats()
    {
        foreach (ChatEntry entry in entries)
        {
            if (entry.npc == null || entry.view == null || entry.room == null) continue;

            ApplyNpcVisuals(entry);
            entry.view.name = $"ChatStatus_{entry.npc.UserName}";
            entry.room.name = $"ChatRoom_{entry.npc.UserName}";
            MarkEntryDirty(entry);
        }

        if (!Application.isPlaying)
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    [ContextMenu("Clear Generated Chats")]
    private void ClearGenerated()
    {
        foreach (ChatEntry entry in entries)
        {
            if (entry.view != null) Undo.DestroyObjectImmediate(entry.view.gameObject);
            if (entry.room != null) Undo.DestroyObjectImmediate(entry.room.gameObject);
        }
        entries.Clear();
    }

    private static void MarkEntryDirty(ChatEntry entry)
    {
        EditorUtility.SetDirty(entry.view);
        EditorUtility.SetDirty(entry.room);
        EditorUtility.SetDirty(entry.room.GetHeaderText());
        EditorUtility.SetDirty(entry.room.GetChatIndicator());
    }
#endif
}