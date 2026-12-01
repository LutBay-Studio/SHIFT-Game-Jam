using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ChatMessageHandler : MonoBehaviour
{
    #region Variables
    public static Action OnTypingComplete;
    private TextMeshProUGUI messageText;
    private string userName;
    private string message;
    private Color usernameColor = Color.black;
    private ChatScrollViewHandler scrollViewHandler;
    #endregion

    #region Private Methods
    /// <summary>
    /// Reveals the message one character at a time, then fires OnTypingComplete and destroys this component.
    /// </summary>
    private IEnumerator TypingSequence()
    {
        messageText.maxVisibleCharacters = 0;
        string totalMessage = $"<b><color=#{usernameColor.ToHexString()}>{userName}: </color></b>{message}";
        messageText.text = totalMessage;
        int usernameCharacterCount = userName.Length + 2;
        messageText.maxVisibleCharacters = usernameCharacterCount;
        messageText.ForceMeshUpdate();

        scrollViewHandler.RequestScroll();

        int total = messageText.textInfo.characterCount;
        for (int i = usernameCharacterCount; i <= total; i++)
        {
            messageText.maxVisibleCharacters = i;
#if !UNITY_EDITOR
            yield return new WaitForSeconds(0.02f);
#else
            yield return null;
#endif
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
    public void SetMessageInfo(UserInfo userInfo, MessageEntry messageEntry, ChatScrollViewHandler scroll)
    {
        messageText = GetComponent<TextMeshProUGUI>();
        userName = userInfo.UserName;
        usernameColor = userInfo.CustomTextColor;  
        messageText.text = $"<b><color=#{usernameColor.ToHexString()}>{userName}: </color></b><i> is typing...</i>";
        message = messageEntry.message;
        scrollViewHandler = scroll;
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