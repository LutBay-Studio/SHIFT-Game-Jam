using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[ExecuteAlways]
public class HyperlinkTextUpdateHandler : MonoBehaviour
{
    #region Variables
    [Header("Link Style")]
    [SerializeField] private Color linkColor = new Color32(0x33, 0x99, 0xFF, 255);
    [SerializeField] private bool addUnderline = true;
    private TMP_Text textObject;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        textObject = GetComponent<TMP_Text>();
        StyleLinks();
    }
    #endregion

    #region Public API
    /// <summary>
    /// Wraps the contents of every link tag in the text with the configured color and optional underline.
    /// </summary>
    public void StyleLinks()
    {
        if (textObject == null)
        {
            return;
        }
        string hexColor = ColorUtility.ToHtmlStringRGB(linkColor);
        string openStyle = $"<color=#{hexColor}>" + (addUnderline ? "<u>" : "");
        string closeStyle = (addUnderline ? "</u>" : "") + "</color>";
        string pattern = @"(<link\b[^>]*>)(.*?)(</link>)";
        textObject.text = Regex.Replace(
            textObject.text,
            pattern,
            $"$1{openStyle}$2{closeStyle}$3",
            RegexOptions.Singleline | RegexOptions.IgnoreCase
        );
    }
    #endregion
}