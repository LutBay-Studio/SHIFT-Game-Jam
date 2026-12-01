using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class ProfileManager : MonoBehaviour
{
    [SerializeField] private UserDatabase userDatabase;
    [SerializeField, ReadOnly] private SerializableDictionary<string, UserInfo> usersDictionary = new SerializableDictionary<string, UserInfo>();

    [SerializeField] private Button returnButton;
    [SerializeField] private Image profileImage;
    [SerializeField] private TextMeshProUGUI profileAlbumText;

    [SerializeField] private TextMeshProUGUI fullNameText;
    [SerializeField] private GameObject networkPrefab;
    [SerializeField] private RectTransform networkContentRectTransform;
    [SerializeField] private TextMeshProUGUI sloganText;
    [SerializeField] private TextMeshProUGUI birthdayHeaderText;
    [SerializeField] private TextMeshProUGUI locationHeaderText;
    [SerializeField] private TextMeshProUGUI birthdayText;
    [SerializeField] private TextMeshProUGUI locationText;

    [Header("")]
    [SerializeField] private GalleryImagesHandler galleryImagesHandler;

    private string PlayerUserName = "Player";
    private string currentProfile = "Player";
    [SerializeField] private PostManager postMgr;

    private void Start()
    {
        UpdateUsersDictionary();

        SetProfileToPlayer();

        //returnButton.onClick.AddListener(SetProfileToPlayer);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UpdateUsersDictionary();
    }
#endif

    public void ChangeProfileSideBar(string username)
    {
        UpdateProfileSidebar(usersDictionary[username]);
    }

    private void SetProfileToPlayer()
    {
        if (usersDictionary.TryGetValue(PlayerUserName, out UserInfo player))
            UpdateProfileSidebar(player);
        else
            Debug.LogWarning($"ProfileManager: no user found with the name '{PlayerUserName}'");
    }

    [ContextMenu("Update Users Dictionary")]
    private void UpdateUsersDictionary()
    {
        if (userDatabase == null)
            return;

        usersDictionary.Clear();

        foreach (UserInfo user in userDatabase.Users)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;

            if (!usersDictionary.TryAdd(user.UserName, user))
                Debug.LogWarning($"ProfileManager: duplicate user name '{user.UserName}' in UserDatabase");

            if (!user.NPCStatus) PlayerUserName = user.UserName;
        }
    }

    public void ViewCurrentProfilePosts()
    {
        postMgr.FilterPostsByUser(currentProfile);
    }

    private void UpdateProfileSidebar(UserInfo userProfile)
    {
        currentProfile = userProfile.UserName;
        profileImage.sprite = userProfile.UserIcon;
        int photoCount = userProfile.Gallery?.SpriteList?.Count ?? 0;
        profileAlbumText.text = $"Photo Album ({photoCount})";
        galleryImagesHandler.ShowGallery(userProfile.UserName);

        fullNameText.text = userProfile.RealName;

        if (userProfile.Networks.Count > 0)
        {
            sloganText.gameObject.SetActive(false);
            networkContentRectTransform.parent.gameObject.SetActive(true);

            for (int i = networkContentRectTransform.childCount - 1; i >= 0; i--)
            {
                Destroy(networkContentRectTransform.GetChild(i).gameObject);
            }

            foreach (string n in userProfile.Networks)
            {
                TextMeshProUGUI network = Instantiate(networkPrefab, networkContentRectTransform).GetComponent<TextMeshProUGUI>();
                network.text = n;
            }
            
            birthdayHeaderText.gameObject.SetActive(true);
            birthdayText.gameObject.SetActive(true);
            birthdayText.text = userProfile.Birthday;

            locationHeaderText.gameObject.SetActive(true);
            locationText.gameObject.SetActive(true);
            locationText.text = userProfile.Location;
        }
        else
        {
            sloganText.gameObject.SetActive(true);
            sloganText.text = userProfile.Note;
            
            networkContentRectTransform.parent.gameObject.SetActive(false);

            birthdayHeaderText.gameObject.SetActive(false);
            birthdayText.gameObject.SetActive(false);

            locationHeaderText.gameObject.SetActive(false);
            locationText.gameObject.SetActive(false);
        }

        
    }
}