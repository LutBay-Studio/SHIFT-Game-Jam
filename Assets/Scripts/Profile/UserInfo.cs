using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUser", menuName = "Chat/UserInfo")]
public class UserInfo : ScriptableObject
{
    #region Variables
    [Header("User Settings")]
    [SerializeField] private bool isNPC = true;
    [SerializeField] private string userName;
    [SerializeField] private Sprite userIcon;
    [SerializeField] private bool isOnline;
    public event Action<UserInfo> OnOnlineStatusChanged;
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

    /// <summary>
    /// The online status of the user.
    /// </summary>
    public bool OnlineStatus
    {
        get
        {
            return isOnline;
        }
        set
        {
            if (isOnline == value) return;

            isOnline = value;
            OnOnlineStatusChanged?.Invoke(this);
        }
    }

    /// <summary>
    /// The user is an npc or the player and broadcast when the .
    /// </summary>
    public bool NPCStatus
    {
        get
        {
            return isNPC;
        }

    }
    #endregion
}