using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPostDatabase", menuName = "Data/Feed/Post Database")]
public class PostDatabase : ScriptableObject
{
    [SerializeField] private List<PostData> posts = new List<PostData>();

    public List<PostData> Posts => posts;
}