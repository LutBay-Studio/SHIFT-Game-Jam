using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatsListHandler : MonoBehaviour
{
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

    private readonly Dictionary<UserInfo, ChatStatusView> views = new();
    private readonly Dictionary<UserInfo, GameObject> chatRooms = new();

    private UserInfo currentChat;

    private void Awake()
    {
        userIconImage.sprite = playerInfo.UserIcon;
        usernameText.text = playerInfo.UserName;

        if (npcDatabase == null)
        {
            Debug.LogWarning("ChatsListHandler: npcDatabase is not assigned");
            return;
        }

        foreach (UserInfo npc in npcDatabase.Users)
        {
            if (npc == null || views.ContainsKey(npc)) continue;

            // List entry
            GameObject entry = Instantiate(chatStatusPrefab, offlineListRectTransform);
            views[npc] = entry.GetComponent<ChatStatusView>();

            // Chat room (hidden until its entry is clicked)
            GameObject room = Instantiate(chatRoomPrefab, chatRoomContainer);
            room.name = $"ChatRoom_{npc.UserName}";
            room.SetActive(false);
            chatRooms[npc] = room;

            // Click handling. The button lives on the same object as the
            // spawned entry, so it gets destroyed along with this handler.
            UserInfo captured = npc; // avoid closure surprises
            entry.GetComponentInChildren<Button>().onClick.AddListener(() => OpenChat(captured));
        }
    }

    private void OnEnable()
    {
        playerInfo.OnOnlineStatusChanged += UpdatePlayerStatus;
        UpdatePlayerStatus(playerInfo);

        // Iterate the spawned views (not the database) so we only touch NPCs
        // that actually got an entry in Awake, and subscribe/unsubscribe stay symmetrical.
        foreach (KeyValuePair<UserInfo, ChatStatusView> pair in views)
        {
            UserInfo npc = pair.Key;
            npc.OnOnlineStatusChanged += UpdateFriendsStatusList;

            pair.Value.Setup(npc, GetStatusColor(npc));
            MoveToCorrectList(npc);
        }
    }

    private void OnDisable()
    {
        playerInfo.OnOnlineStatusChanged -= UpdatePlayerStatus;

        foreach (UserInfo npc in views.Keys)
            npc.OnOnlineStatusChanged -= UpdateFriendsStatusList;
    }

    // ---------- Chat room switching ----------

    public void OpenChat(UserInfo npc)
    {
        if (npc == currentChat || !chatRooms.TryGetValue(npc, out GameObject room))
            return;

        CloseCurrentChat();

        room.SetActive(true);
        currentChat = npc;
    }

    public void CloseCurrentChat()
    {
        if (currentChat != null && chatRooms.TryGetValue(currentChat, out GameObject room))
            room.SetActive(false);

        currentChat = null;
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
        MoveToCorrectList(npc);
    }

    private void MoveToCorrectList(UserInfo npc)
    {
        RectTransform target = npc.OnlineStatus ? onlineListRectTransform : offlineListRectTransform;
        views[npc].transform.SetParent(target, false);
        views[npc].transform.SetSiblingIndex(1);
    }

    private Color GetStatusColor(UserInfo user) => user.OnlineStatus ? onlineColor : offlineColor;
}