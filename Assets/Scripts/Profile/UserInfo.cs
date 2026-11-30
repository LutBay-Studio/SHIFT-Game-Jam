using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUser", menuName = "Data/Profile/UserInfo")]
public class UserInfo : ScriptableObject
{
    #region Variables
    [Header("User Settings")]
    [SerializeField] private bool isNPC = true;
    [SerializeField] private string userName;
    [SerializeField] private string realName;
    [SerializeField] private string profileNote;
    [SerializeField] private Sprite userIcon;
    [SerializeField] private bool isOnline;
    public event Action<UserInfo> OnOnlineStatusChanged;

    [SerializeField] private List<string> networksList = new List<string>();
    [SerializeField] private string birthdayDate;
    [SerializeField] private string location;

    [SerializeField] private GalleryData galleryData;

    [SerializeField] private Color customTextColor = Color.black;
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
    public Color CustomTextColor
    {
        get
        {
            return customTextColor;
        }
    }
    /// <summary>
    /// The display real name of this user.
    /// </summary>
    public string RealName
    {
        get
        {
            return realName;
        }
    }
    /// <summary>
    /// The display profile note of this user.
    /// </summary>
    public string Note
    {
        get
        {
            return profileNote;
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
    
    public List<string> Networks
    {
        get
        {
            return networksList;
        }

    }

    public string Birthday
    {
        get
        {
            return birthdayDate;
        }

    }

    public string Location
    {
        get
        {
            return location;
        }

    }

    public GalleryData Gallery
    {
        get
        {
            return galleryData;
        }

    }
    #endregion
}