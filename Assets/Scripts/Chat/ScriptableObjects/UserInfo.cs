using UnityEngine;

[CreateAssetMenu(fileName = "NewUser", menuName = "Chat/UserInfo")]
public class UserInfo : ScriptableObject
{
    #region Variables
    [Header("User Settings")]
    [SerializeField] private string userName;
    [SerializeField] private Sprite userIcon;
    #endregion

    #region Public API
    /// <summary>
    /// The display name of this user.
    /// </summary>
    public string UserName
    {
        get
        {
            return userName;
        }
    }

    /// <summary>
    /// The icon sprite shown next to this user's messages.
    /// </summary>
    public Sprite UserIcon
    {
        get
        {
            return userIcon;
        }
    }
    #endregion
}