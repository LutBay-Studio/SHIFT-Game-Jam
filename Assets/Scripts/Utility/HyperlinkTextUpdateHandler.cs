using System.Text.RegularExpressions;
using UnityEngine;

public class HyperlinkTextUpdateHandler : MonoBehaviour
{
    [Header("Link Style")]
    [SerializeField] private Color linkColor = new Color32(0x33, 0x99, 0xFF, 255);
    [SerializeField] private bool addUnderline = true;

    private static readonly Regex LinkRegex = new Regex(
        @"(<link\b[^>]*>)(.*?)(</link>)",
        RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Returns the input string with the contents of every link tag wrapped in the
    /// configured color and optional underline. Does not touch any TMP component.
    /// </summary>
    public string StyleLinks(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        string hex = ColorUtility.ToHtmlStringRGB(linkColor);
        string open = $"<color=#{hex}>" + (addUnderline ? "<u>" : "");
        string close = (addUnderline ? "</u>" : "") + "</color>";

        return LinkRegex.Replace(input, $"$1{open}$2{close}$3");
    }
}