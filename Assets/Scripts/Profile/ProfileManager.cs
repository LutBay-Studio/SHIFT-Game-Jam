using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileManager : MonoBehaviour
{
    [SerializeField] private List<UserInfo> usersList = new List<UserInfo>();
    [SerializeField, ReadOnly] private SerializableDictionary<string,UserInfo> usersDictionary = new SerializableDictionary<string, UserInfo>();

    [SerializeField] private Image profileImage;
    [SerializeField] private TextMeshProUGUI profileAlbumText;
    [SerializeField] private GameObject networkPrefab;
    [SerializeField] private RectTransform networkContentRectTransform;
    [SerializeField] private TextMeshProUGUI birthdayText;
    [SerializeField] private TextMeshProUGUI locationText;

    [Header("")]
    [SerializeField] private GalleryImagesHandler galleryImagesHandler;

    public void Start()
    {
        foreach (UserInfo user in usersList)
        {
            usersDictionary.Add(user.UserName, user);
        }
        UpdateProfileSidebar(usersDictionary["Player"]);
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
