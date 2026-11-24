using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PostDataGroup
{
    public List<PostData> posts;
}

public class PostManager : MonoBehaviour
{
    [SerializeField] private DropdownOptions tagOptions;
    [SerializeField] private List<UserInfo> userList = new List<UserInfo>();
    [SerializeField] private List<PostData> postList = new List<PostData>();

    [ReadOnly][SerializeField] private SerializableDictionary<string, PostDataGroup> postGroupDictionary = new SerializableDictionary<string, PostDataGroup>();
    [ReadOnly][SerializeField] private SerializableDictionary<string, PostDataGroup> userPostGroupDictionary = new SerializableDictionary<string, PostDataGroup>();

    [SerializeField] private FeedContentHandler feedContentHandler;

    private void OnValidate()
    {
        UpdatePostDictionary();
    }

    // Adjust this to match how PostData references its author
    private string GetPostUserName(PostData post)
    {
        return post.MainUserName != null ? post.MainUserName : null;
    }

    [ContextMenu("Update Post Dictionary")]
    private void UpdatePostDictionary()
    {
        postGroupDictionary.Clear();
        userPostGroupDictionary.Clear();

        feedContentHandler.SetPostList(postList);

        // ---- Empty groups for tags ----
        if (tagOptions != null && tagOptions.options != null)
        {
            foreach (string tag in tagOptions.options)
            {
                if (string.IsNullOrEmpty(tag)) continue;
                postGroupDictionary.TryAdd(tag, new PostDataGroup { posts = new List<PostData>() });
            }
        }

        // ---- Empty groups for users ----
        foreach (UserInfo user in userList)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;
            userPostGroupDictionary.TryAdd(user.UserName, new PostDataGroup { posts = new List<PostData>() });
        }

        // ---- Sort posts into both dictionaries ----
        foreach (PostData post in postList)
        {
            if (post == null) continue;

            // By tag
            if (post.MainPostTags != null)
            {
                foreach (string t in post.MainPostTags)
                {
                    if (postGroupDictionary.TryGetValue(t, out var tagGroup))
                        tagGroup.posts.Add(post);
                }
            }

            // By user
            string userName = GetPostUserName(post);
            if (!string.IsNullOrEmpty(userName) &&
                userPostGroupDictionary.TryGetValue(userName, out var userGroup))
            {
                userGroup.posts.Add(post);
            }
        }
    }

    public void FilterPostsByTag(string tag)
    {
        if (postGroupDictionary.TryGetValue(tag, out var group))
            feedContentHandler.InitFeed(group.posts.ToArray());
        else
            Debug.LogWarning($"PostManager: no tag group found for '{tag}'");
    }

    public void FilterPostsByUser(string userName)
    {
        if (userPostGroupDictionary.TryGetValue(userName, out var group))
            feedContentHandler.InitFeed(group.posts.ToArray());
        else
            Debug.LogWarning($"PostManager: no user group found for '{userName}'");
    }
}