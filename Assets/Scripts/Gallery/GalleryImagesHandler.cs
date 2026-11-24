using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GalleryImagesHandler : MonoBehaviour
{
    private GalleryData galleryData;

    [SerializeField] private RectTransform galleryContentRectTransform;
    [SerializeField] private GameObject galleryContainer;

    public void UpdateGallery(GalleryData data)
    {
        if (galleryData == data) return;

        foreach (Sprite g in data.SpriteList)
            Instantiate(galleryContainer, galleryContentRectTransform).GetComponentsInChildren<Image>()[1].sprite = g;
    }
}
