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
    [SerializeField] private List<PostData> postList = new List<PostData>();
    [ReadOnly][SerializeField] private SerializableDictionary<string, PostDataGroup> postTagGroupDictionary = new SerializableDictionary<string, PostDataGroup>();

    [SerializeField] private FeedContentHandler feedContentHandler;

    private void OnValidate()
    {
        UpdatePostDictionary();
    }

    [ContextMenu("Update Post Dictionary")]
    private void UpdatePostDictionary()
    {
        postTagGroupDictionary.Clear();

        if (tagOptions == null || tagOptions.options == null) return;

        // One empty group per tag (TryAdd also skips duplicate tags in the options list)
        foreach (string tag in tagOptions.options)
        {
            if (string.IsNullOrEmpty(tag)) continue;
            postTagGroupDictionary.TryAdd(tag, new PostDataGroup { posts = new List<PostData>() });
        }

        // Sort each post into the groups for its tags
        foreach (PostData post in postList)
        {
            if (post == null || post.MainPostTags == null) continue;

            foreach (string t in post.MainPostTags)
            {
                if (postTagGroupDictionary.TryGetValue(t, out var group))
                    group.posts.Add(post);
                // else: the post uses a tag that isn't in tagOptions, so it's skipped
            }
        }
    }

    public void FilterPosts(string tag)
    {
        feedContentHandler.InitFeed(postTagGroupDictionary[tag].posts.ToArray());
    }
}
