using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendsListHandler : MonoBehaviour
{
    [SerializeField] private UserInfo playerInfo;
    [SerializeField] private Image userIconImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image statusIndicatorImage;

    [SerializeField] private List<UserInfo> npcInfoList = new();

    [SerializeField] private RectTransform onlineListRectTransform;
    [SerializeField] private RectTransform offlineListRectTransform;

    [SerializeField] private GameObject friendStatusPrefab;
    [SerializeField] private Color onlineColor = Color.green;
    [SerializeField] private Color offlineColor = Color.red;

    private readonly Dictionary<UserInfo, FriendStatusView> views = new();

    private void Awake()
    {
        userIconImage.sprite = playerInfo.UserIcon;
        usernameText.text = playerInfo.UserName;

        foreach (UserInfo npc in npcInfoList)
        {
            views[npc] = Instantiate(friendStatusPrefab, offlineListRectTransform).GetComponent<FriendStatusView>();
        }  
    }

    private void OnEnable()
    {
        playerInfo.OnOnlineStatusChanged += UpdatePlayerStatus;
        foreach (UserInfo item in npcInfoList)
            item.OnOnlineStatusChanged += UpdateFriendsStatusList;

        UpdatePlayerStatus(playerInfo);

        foreach (UserInfo item in npcInfoList)
        {
            views[item].Setup(item, GetStatusColor(item));
            MoveToCorrectList(item);
        }
    }

    private void OnDisable()
    {
        playerInfo.OnOnlineStatusChanged -= UpdatePlayerStatus;
        foreach (UserInfo item in npcInfoList)
            item.OnOnlineStatusChanged -= UpdateFriendsStatusList;
    }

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