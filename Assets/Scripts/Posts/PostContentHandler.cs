using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PostContentHandler : MonoBehaviour
{
    [ReadOnly][SerializeField] private PostData postData;

    [SerializeField] private Image userIconImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI postContentText;
    [SerializeField] private Image postImage;

    [SerializeField] private GameObject commentPrefab;
    [SerializeField] private RectTransform commentsPanelRectTransform;

    public void InitPost(PostData postData)
    {
        this.postData = postData;
        
        userIconImage.sprite = postData.MainUserIcon;
        usernameText.text = postData.MainUserName;

        string contentText = $"{postData.MainPostContentText}\n";

        foreach (string s in postData.MainPostTags)
        {
            contentText += $"<link=\"{s}\">#{s}</link> ";
        }

        postContentText.text = contentText;
        postContentText.transform.GetComponent<HyperlinkTextUpdateHandler>().StyleLinks();

        if (postData.MainPostSprite != null)
            postImage.sprite = postData.MainPostSprite;
        else
            postImage.gameObject.SetActive(false);

        for(int i = 0; i < postData.CommentsListCount; i++)
        {
            CommentContentHandler comment = Instantiate(commentPrefab, commentsPanelRectTransform).GetComponent<CommentContentHandler>();
            comment.InitComment(postData.CommentSprite(i), postData.CommentUserName(i), postData.CommentContentText(i),postData.CommentTags(i));
        }
    }
}
