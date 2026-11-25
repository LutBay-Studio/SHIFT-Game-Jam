using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileManager : MonoBehaviour
{
    [SerializeField] private UserDatabase userDatabase;
    [SerializeField, ReadOnly] private SerializableDictionary<string, UserInfo> usersDictionary = new SerializableDictionary<string, UserInfo>();

    [SerializeField] private Image profileImage;
    [SerializeField] private TextMeshProUGUI profileAlbumText;
    [SerializeField] private GameObject networkPrefab;
    [SerializeField] private RectTransform networkContentRectTransform;
    [SerializeField] private TextMeshProUGUI birthdayText;
    [SerializeField] private TextMeshProUGUI locationText;

    [Header("")]
    [SerializeField] private GalleryImagesHandler galleryImagesHandler;

    private const string PlayerUserName = "Player";

    private void Start()
    {
        UpdateUsersDictionary();

        if (usersDictionary.TryGetValue(PlayerUserName, out UserInfo player))
            UpdateProfileSidebar(player);
        else
            Debug.LogWarning($"ProfileManager: no user found with the name '{PlayerUserName}'");
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UpdateUsersDictionary();
    }
#endif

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
        }
    }

    private void UpdateProfileSidebar(UserInfo userProfile)
    {
        profileImage.sprite = userProfile.UserIcon;
        profileAlbumText.text = $"Photo Album ({userProfile.Gallery.SpriteList.Count})";

        for (int i = networkContentRectTransform.childCount - 1; i >= 0; i--)
        {
            Destroy(networkContentRectTransform.GetChild(i).gameObject);
        }

        foreach (string n in userProfile.Networks)
        {
            TextMeshProUGUI network = Instantiate(networkPrefab, networkContentRectTransform).GetComponent<TextMeshProUGUI>();
            network.text = n;
        }

        birthdayText.text = userProfile.Birthday;
        locationText.text = userProfile.Location;

        galleryImagesHandler.UpdateGallery(userProfile.Gallery);
    }
}