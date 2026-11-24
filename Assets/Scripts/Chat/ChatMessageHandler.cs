using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ChatMessageHandler : MonoBehaviour
{
    #region Variables
    public static Action OnTypingComplete;
    private TextMeshProUGUI messageText;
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
        string totalMessage = $"<b>{userName}: </b>{message}";
        messageText.text = totalMessage;
        int usernameCharacterCount = userName.Length + 2;
        messageText.maxVisibleCharacters = usernameCharacterCount;
        messageText.ForceMeshUpdate();
        int total = messageText.textInfo.characterCount;
        for (int i = usernameCharacterCount; i <= total; i++)
        {
            messageText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.07f);
        }
        messageText.maxVisibleCharacters = int.MaxValue;
        OnTypingComplete?.Invoke();
        Destroy(this);
    }
    #endregion

    #region Public API
    /// <summary>
    /// Caches component references and shows the "is typing" placeholder for the given entry.
    /// </summary>
    /// <param name="userInfo">The user whose name and icon are displayed.</param>
    /// <param name="messageEntry">The message entry providing the message text.</param>
    public void SetMessageInfo(UserInfo userInfo, MessageEntry messageEntry)
    {
        messageText = GetComponent<TextMeshProUGUI>();
        userName = userInfo.UserName;
        messageText.text = $"<b>{userName}</b><i> is typing...</i>";
        message = messageEntry.message;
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