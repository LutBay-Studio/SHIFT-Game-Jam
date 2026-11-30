using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class PostContentHandler : MonoBehaviour
{
    [ReadOnly][SerializeField] private PostData postData;

    [SerializeField] private Image userIconImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI postDateText;
    [SerializeField] private TextMeshProUGUI postContentText;
    [SerializeField] private Image postImage;

    [SerializeField] private TextMeshProUGUI likeText;

    [SerializeField] private GameObject commentPrefab;
    [SerializeField] private RectTransform commentsPanelRectTransform;

    private static readonly Regex TagRegex = new Regex(@"(?<!\S)[@#]\w+", RegexOptions.Compiled);

    public static string LinkifyTags(string input) => TagRegex.Replace(input, "<link=\"$0\">$0</link>");

    [ContextMenu("Update Post")]
    private void UpdatePost()
    {
        UpdatePostUI();
    }

    public void InitPost(PostData postData)
    {
        this.postData = postData;

        UpdatePostUI();
    }

    private void UpdatePostUI()
    {
        if (!gameObject.name.Contains($"[{postData.name}]"))
            gameObject.name = $"[{postData.name}] {gameObject.name}";

        userIconImage.sprite = postData.MainUserIcon;
        usernameText.text = $"<link=\"{postData.MainUserName}\">{postData.MainUserName}</link> ";
        postDateText.text = postData.PostDate;

        string contentText = $"{postData.MainPostContentText}";

        //foreach (string s in postData.MainPostTags)
        //{
        //    contentText += s;
        //}
        contentText = LinkifyTags(contentText);   

        // Style the links in the string first, then assign once.
        if (postContentText.TryGetComponent(out HyperlinkTextUpdateHandler linkStyler))
            contentText = linkStyler.StyleLinks(contentText);

        postContentText.text = contentText;

        if (postData.MainPostSprite != null)
            postImage.sprite = postData.MainPostSprite;
        else
            postImage.gameObject.SetActive(false);

        List<string> likeList = postData.LikeNames;
        int count = likeList?.Count ?? 0;

        likeText.text = count switch
        {
            0 => "Be the first to like this!",
            1 => $"<link=\"{likeList[0]}\">{likeList[0]}</link> liked this!",
            2 => $"<link=\"{likeList[0]}\">{likeList[0]}</link> and <link=\"{likeList[1]}\">{likeList[1]}</link> liked this!",
            _ => $"<link=\"{likeList[0]}\">{likeList[0]}</link>, <link=\"{likeList[1]}\">{likeList[1]}</link> and {count - 2} others liked this!"
        };

        for (int i = 0; i < commentsPanelRectTransform.childCount; i++)
            DestroyImmediate(commentsPanelRectTransform.GetChild(i).gameObject);

        for (int i = 0; i < postData.CommentsListCount; i++)
        {
            CommentContentHandler comment = Instantiate(commentPrefab, commentsPanelRectTransform)
                .GetComponent<CommentContentHandler>();

            comment.InitComment(
                postData.CommentUserIcon(i),
                postData.CommentUserName(i),
                postData.CommentContentText(i),
                postData.CommentTags(i));
        }
    }

    public bool ComparePost(PostData postData)
    {
        return postData == this.postData;
    }
}