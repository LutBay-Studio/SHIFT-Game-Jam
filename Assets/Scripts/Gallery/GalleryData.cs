using System.Collections.Generic;
using UnityEngine;

public class GalleryData : ScriptableObject
{
    [SerializeField] private List<Sprite> spriteGalleryList = new List<Sprite>();

    public List<Sprite> SpriteList { get { return spriteGalleryList; } }
}
