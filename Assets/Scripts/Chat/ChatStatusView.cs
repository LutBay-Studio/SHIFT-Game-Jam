using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatStatusView : MonoBehaviour
{
    [SerializeField] private Image profileImage;
    [SerializeField] private Image statusIndicatorImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private GameObject newMessageIndicator;

    public UserInfo User { get; private set; }

    public void Setup(UserInfo user, Color indicatorColor)
    {
        User = user;
        usernameText.text = user.UserName;
        profileImage.sprite = user.UserIcon;
        UpdateStatus(indicatorColor);
        SetUnread(false);
    }

    public void UpdateStatus(Color indicatorColor)
    {
        statusIndicatorImage.color = indicatorColor;
    }

    public void SetUnread(bool hasUnread)
    {
        if (newMessageIndicator != null)
            newMessageIndicator.SetActive(hasUnread);
    }
}