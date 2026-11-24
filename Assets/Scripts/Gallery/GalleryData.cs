using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewGallery", menuName = "Data/Feed/GalleryData")]
public class GalleryData : ScriptableObject
{
    [SerializeField] private List<Sprite> spriteGalleryList = new List<Sprite>();

    public List<Sprite> SpriteList { get { return spriteGalleryList; } }
}
