using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommentContentHandler : MonoBehaviour
{
    [SerializeField] private Image userIconImage;
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI commentContentText;

    public void InitComment(Sprite icon, string username, string commentContent, string[] tags)
    {
        userIconImage.sprite = icon;
        usernameText.text = username;

        string content = commentContent;
        foreach (string s in tags)
        {
            content += $" <link=\"{s}\">{s}</link>";
        }

        // If the comment text has a HyperlinkTextUpdateHandler, style the links before assigning.
        // Otherwise the links are left unstyled.
        if (commentContentText.TryGetComponent(out HyperlinkTextUpdateHandler linkStyler))
            content = linkStyler.StyleLinks(content);

        commentContentText.text = content;
    }
}