using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PostDataGroup
{
    public List<PostData> posts;
}

public class PostManager : MonoBehaviour
{
    [SerializeField] private DropdownOptions tagOptions;
    [SerializeField] private UserDatabase userDatabase;
    [SerializeField] private PostDatabase postDatabase;
    [SerializeField] private FeedContentHandler feedContentHandler;

    [SerializeField] private Button returnButton;
    [SerializeField] private TextMeshProUGUI feedHeaderText;

    [ReadOnly][SerializeField] private SerializableDictionary<string, PostDataGroup> postGroupDictionary = new SerializableDictionary<string, PostDataGroup>();
    [ReadOnly][SerializeField] private SerializableDictionary<string, PostDataGroup> userPostGroupDictionary = new SerializableDictionary<string, PostDataGroup>();

    private void Awake()
    {
        returnButton.onClick.AddListener(ShowAllPosts);
        returnButton.gameObject.SetActive(false);
        UpdatePostDictionary();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Safe to rebuild in the editor so the ReadOnly dictionaries stay visible/up to date
        UpdatePostDictionary();
    }
#endif

    private void Start()
    {
        ShowAllPosts();
    }

    private string GetPostUserName(PostData post)
    {
        return post.MainUserName;
    }

    [ContextMenu("Update Post Dictionary")]
    private void UpdatePostDictionary()
    {
        if (postDatabase == null || userDatabase == null)
            return;

        postGroupDictionary.Clear();
        userPostGroupDictionary.Clear();

        List<PostData> posts = postDatabase.Posts;
        List<UserInfo> users = userDatabase.Users;

        if (feedContentHandler != null)
            feedContentHandler.SetPostList(posts);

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
        foreach (UserInfo user in users)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;
            userPostGroupDictionary.TryAdd(user.UserName, new PostDataGroup { posts = new List<PostData>() });
        }

        // ---- Sort posts into both dictionaries ----
        foreach (PostData post in posts)
        {
            if (post == null) continue;

            if (post.MainPostTags != null)
            {
                foreach (string t in post.MainPostTags)
                {
                    if (postGroupDictionary.TryGetValue(t, out var tagGroup))
                        tagGroup.posts.Add(post);
                }
            }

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

        feedHeaderText.text = $"Showing posts for {tag}";

        returnButton.gameObject.SetActive(true);
    }

    public void FilterPostsByUser(string userName)
    {
        if (userPostGroupDictionary.TryGetValue(userName, out var group))
            feedContentHandler.InitFeed(group.posts.ToArray());
        else
            Debug.LogWarning($"PostManager: no user group found for '{userName}'");

        if (group.posts[0].MainUserNPCStatus)
            feedHeaderText.text = $"{userName.Replace("@","")}'s Posts";
        else
            feedHeaderText.text = $"Your Posts";

        returnButton.gameObject.SetActive(true);
    }

    public void ShowAllPosts()
    {
        feedHeaderText.text = $"Home";
        returnButton.gameObject.SetActive(false);
        feedContentHandler.ResetFeed();
    }
}