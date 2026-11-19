using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatMessageHandler : MonoBehaviour
{
    #region Variables
    public static Action OnTypingComplete;
    private TextMeshProUGUI messageText;
    private Image userIconImage;
    private string userName;
    private string message;
    #endregion

    #region Private Methods
    /// <summary>
    /// Reveals the message one character at a time, then fires OnTypingComplete and destroys this component.
    /// </summary>
    private IEnumerator TypingSequence()
    {
        messageText.maxVisibleCharacters = 0;
        messageText.text = message;
        for (int i = 0; i < messageText.text.Length; i++)
        {
            messageText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.07f);
        }
        OnTypingComplete?.Invoke();
        Destroy(this);
    }
    #endregion

    #region Public API
    /// <summary>
    /// Caches component references and shows the "is typing" placeholder for the given entry.
    /// </summary>
    /// <param name="chatEntry">The chat entry providing the user info and message text.</param>
    public void SetMessageInfo(ChatEntry chatEntry)
    {
        messageText = transform.GetComponent<TextMeshProUGUI>();
        userIconImage = transform.GetComponentInChildren<Image>();
        userName = chatEntry.userInfo.UserName;
        messageText.text = $"{userName} is typing...";
        userIconImage.sprite = chatEntry.userInfo.UserIcon;
        message = chatEntry.message;
    }

    /// <summary>
    /// Starts the typewriter animation for this message.
    /// </summary>
    public void StartTypingSequence()
    {
        StartCoroutine(TypingSequence());
    }
    #endregion
}