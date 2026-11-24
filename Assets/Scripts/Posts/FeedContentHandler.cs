using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FeedContentHandler : MonoBehaviour
{
    [SerializeField, ReadOnly] private List<PostData> feedPostList = new List<PostData>();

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
    }

    public void ResetFeed()
    {
        InitFeed(feedPostList.ToArray());
    }

    public void InitFeed(PostData[] posts)
    {
        if (contentRectTransform.childCount > 0)
        {
            for (int i = 0; i < contentRectTransform.childCount; i++)
            {
                Destroy(contentRectTransform.GetChild(i).gameObject);
            }
        }

        foreach (PostData postData in posts)
        {
            PostContentHandler postContentHandler = Instantiate(postPrefab, contentRectTransform).GetComponent<PostContentHandler>();
            postContentHandler.InitPost(postData);
        }
    }
}
