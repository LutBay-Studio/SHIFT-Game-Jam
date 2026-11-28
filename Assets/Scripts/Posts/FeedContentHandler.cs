using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FeedContentHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private List<PostData> feedPostList = new List<PostData>();
    [SerializeField, ReadOnly] private List<PostContentHandler> postHandlerList = new List<PostContentHandler>();

    [SerializeField] private GameObject postPrefab;
    [SerializeField] private RectTransform contentRectTransform;

    private void Start()
    {
        ResetFeed();
    }

    public void SetPostList(List<PostData> list)
    {
        feedPostList.Clear();
        foreach (PostData post in list)
            feedPostList.Add(post);

        // Remove handlers whose post no longer exists
        for (int i = postHandlerList.Count - 1; i >= 0; i--)
        {
            PostContentHandler handler = postHandlerList[i];

            if (handler == null)
            {
                postHandlerList.RemoveAt(i);
                continue;
            }

            bool stillExists = false;
            foreach (PostData post in feedPostList)
            {
                if (handler.ComparePost(post))
                {
                    stillExists = true;
                    break;
                }
            }

            if (!stillExists)
            {
                Destroy(handler.gameObject);
                postHandlerList.RemoveAt(i);
            }
        }
    }

    [ContextMenu("Initialize Feed")]
    public void ResetFeed()
    {
        InitFeed(feedPostList.ToArray());
    }
    
    [ContextMenu("Clean Stale Post Handler References")]
    private void CleanPostHandlerList()
    {
        postHandlerList.RemoveAll(item => item == null);
    }

    public void InitFeed(PostData[] posts)
    {
        // Spawn handlers only for posts that don't have one yet
        foreach (PostData postData in posts)
        {
            if (postHandlerList.Exists(h => h.ComparePost(postData)))
                continue;

            PostContentHandler handler = Instantiate(postPrefab, contentRectTransform).GetComponent<PostContentHandler>();
            handler.InitPost(postData);
            postHandlerList.Add(handler);
        }

        // Show handlers whose post is in the array, hide the rest
        foreach (PostContentHandler handler in postHandlerList)
        {
            bool shouldShow = false;
            foreach (PostData postData in posts)
            {
                if (handler.ComparePost(postData))
                {
                    shouldShow = true;
                    break;
                }
            }
            handler.gameObject.SetActive(shouldShow);
        }
    }
}