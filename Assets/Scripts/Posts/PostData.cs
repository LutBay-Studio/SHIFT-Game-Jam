using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public struct PostContent
{
    public UserInfo userInfo;
    public string postDate;
    [TextArea(3, 10)]
    public string postText;
    [SerializeField] private DropdownOptions tagOptions;

    [DynamicDropdown("tagOptions")]
    public string[] postTags;
    [Tooltip("IMPORTANT!\nComment: postSprite is not used. Can leave empty.\n\nMainPost: Can leave empty for a text only post")]
    public Sprite postSprite;
}

[Serializable]
[CreateAssetMenu(fileName = "NewPost", menuName = "Data/Feed/Post")]
public class PostData : ScriptableObject
{
    [SerializeField] private PostContent mainPost;
    [SerializeField] private List<UserInfo> postLikes = new List<UserInfo>();

    [SerializeField] private List<PostContent> commentsList = new List<PostContent>();

    public string MainUserName { get { return mainPost.userInfo.UserName; } }
    public Sprite MainUserIcon { get { return mainPost.userInfo.UserIcon; } }
    public string PostDate { get { return mainPost.postDate; } }
    public string MainPostContentText { get { return mainPost.postText; } }
    public string[] MainPostTags { get { return mainPost.postTags; } }
    public Sprite MainPostSprite { get { return mainPost.postSprite; } }
    public bool MainUserNPCStatus { get { return mainPost.userInfo.NPCStatus; } }
    public List<string> LikeNames 
    { 
        get 
        { 
            List<string> list = new List<string>();
            foreach (var item in postLikes)
                list.Add(item.UserName);
            return list;
        } 
    }

    public int CommentsListCount { get { return commentsList.Count; } }
    public string CommentUserName(int index) { return commentsList[index].userInfo.UserName; }
    public Sprite CommentUserIcon(int index) {  return commentsList[index].userInfo.UserIcon; } 
    public string CommentContentText(int index) { return commentsList[index].postText; }
    public string[] CommentTags(int index) { return commentsList[index].postTags; }
    public Sprite CommentSprite(int index) { return commentsList[index].postSprite; }


    [ContextMenu("Add Tags to Post Content Text")]
    private void AddTagsToText()
    {
        foreach (string s in mainPost.postTags)
        {
            mainPost.postText += s + " ";
        }
    }

}
