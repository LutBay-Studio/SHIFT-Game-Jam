using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#region Structs
[System.Serializable]
public struct ChatBatch
{
    public string batchID;
    public ConvoSegment convoSegment;
}
#endregion

public class ChatManager : MonoBehaviour
{
    #region Variables
    [Header("Chat Data")]
    [SerializeField] private List<ChatBatch> chatBatches = new List<ChatBatch>();
    [Header("UI References")]
    [SerializeField] private GameObject chatEntryPrefab;
    [SerializeField] private RectTransform chatRectTransform;
    [SerializeField] private TextMeshProUGUI inputText;
    private ConvoSegment currentChat;
    private bool isTypingMessage = false;
    private bool hasSentMessage = false;
    private Dictionary<string, ConvoSegment> chatDictionary = new Dictionary<string, ConvoSegment>();
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        foreach (ChatBatch b in chatBatches)
        {
            if (!chatDictionary.TryAdd(b.batchID, b.convoSegment))
            {
                Debug.LogWarning($"Duplicate Chat ID: {b.batchID}", this);
            }
        }
    }

    private void OnEnable()
    {
        ChatMessageHandler.OnTypingComplete += OnTypeAnimationComplete;
    }

    private void OnDisable()
    {
        ChatMessageHandler.OnTypingComplete -= OnTypeAnimationComplete;
    }

    private void Start()
    {
        inputText.text = string.Empty;
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Plays through every entry of the current chat, handling player input, typing delays and message spawning.
    /// </summary>
    private IEnumerator ChatSequence()
    {
        for (int i = 0; i < currentChat.ChatEntries.Count; i++)
        {
            ChatEntry chatEntry = currentChat.ChatEntries[i];
            if (chatEntry.needsPlayerInput)
            {
                hasSentMessage = false;
                inputText.text = $"{chatEntry.abbreviatedMessage}...";
                yield return new WaitUntil(() => hasSentMessage);
                inputText.text = string.Empty;
            }
            GameObject chatMessage = Instantiate(chatEntryPrefab, chatRectTransform);
            ChatMessageHandler messageHandler = chatMessage.GetComponent<ChatMessageHandler>();
            messageHandler.SetMessageInfo(chatEntry);
            if (!chatEntry.needsPlayerInput)
            {
                yield return new WaitForSeconds(chatEntry.typingStartDelay);
            }
            messageHandler.StartTypingSequence();
            isTypingMessage = true;
            yield return new WaitUntil(() => !isTypingMessage);
            yield return new WaitForSeconds(chatEntry.postMessageWait);
        }
        EventsManager.Instance.TriggerCustomEvent(currentChat.CompleteConvoEventId);
    }

    /// <summary>
    /// Marks the current message's typing animation as finished.
    /// </summary>
    private void OnTypeAnimationComplete()
    {
        isTypingMessage = false;
    }
    #endregion

    #region Public API
    /// <summary>
    /// Looks up the chat with the given ID and starts playing it.
    /// </summary>
    /// <param name="chatID">The batch ID of the chat to start.</param>
    public void StartChat(string chatID)
    {
        if (chatDictionary.TryGetValue(chatID, out var e))
        {
            currentChat = e;
        }
        else
        {
            Debug.LogWarning($"No Chats named '{chatID}'", this);
            return;
        }
        StartCoroutine(ChatSequence());
    }

    /// <summary>
    /// Signals that the player has sent their pending chat message.
    /// </summary>
    public void SendChatMessage()
    {
        hasSentMessage = true;
    }
    #endregion
}