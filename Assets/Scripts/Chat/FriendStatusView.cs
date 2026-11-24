using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendStatusView : MonoBehaviour
{
    [SerializeField] private Image profileImage;
    [SerializeField] private Image statusIndicatorImage;
    [SerializeField] private TextMeshProUGUI usernameText;

    public UserInfo User { get; private set; }

    public void Setup(UserInfo user, Color indicatorColor)
    {
        User = user;
        usernameText.text = user.UserName;
        profileImage.sprite = user.UserIcon;
        UpdateStatus(indicatorColor);
    }

    public void UpdateStatus(Color indicatorColor)
    {
        statusIndicatorImage.color = indicatorColor;
    }
}