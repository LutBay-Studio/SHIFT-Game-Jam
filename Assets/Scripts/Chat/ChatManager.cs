using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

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
    [SerializeField] private Image npcImage;
    [SerializeField] private Image playerImage;
    [SerializeField] private Image chatStatusIndicatorImage;
    [SerializeField] private TextMeshProUGUI chatHeaderText;
    [SerializeField] private GameObject chatEntryPrefab;
    [SerializeField] private RectTransform chatRectTransform;
    [SerializeField] private Button[] optionButtons;
    private int selectedOption = -1;
    private int lastPlayerChoice = 0;
    private ConvoSegment currentChat;
    private bool isTypingMessage = false;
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
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(() => SelectOption(index));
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
        HideOptions();
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Plays through every entry of the current chat, handling player choices, typing delays and message spawning.
    /// </summary>
    private IEnumerator ChatSequence()
    {
        lastPlayerChoice = 0;
        for (int i = 0; i < currentChat.ChatEntries.Count; i++)
        {
            ChatEntry chatEntry = currentChat.ChatEntries[i];
            if (chatEntry.messageEntries == null || chatEntry.messageEntries.Length == 0)
            {
                Debug.LogWarning($"Chat entry {i} has no messages", this);
                continue;
            }
            MessageEntry messageEntry;
            if (chatEntry.needsPlayerInput)
            {
                selectedOption = -1;
                ShowOptions(chatEntry.messageEntries);
                yield return new WaitUntil(() => selectedOption >= 0);
                HideOptions();
                lastPlayerChoice = selectedOption;
                messageEntry = chatEntry.messageEntries[selectedOption];
            }
            else
            {
                messageEntry = ResolveNpcMessage(chatEntry.messageEntries);
            }
            GameObject chatMessage = Instantiate(chatEntryPrefab, chatRectTransform);
            ChatMessageHandler messageHandler = chatMessage.GetComponent<ChatMessageHandler>();
            messageHandler.SetMessageInfo(chatEntry.userInfo, messageEntry);
            if (!chatEntry.needsPlayerInput)
            {
                yield return new WaitForSeconds(chatEntry.typingStartDelay);
            }
            isTypingMessage = true; // set before starting, avoids any race with the callback
            messageHandler.StartTypingSequence();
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

    /// <summary>
    /// Picks which NPC message variant to use based on the player's last choice.
    /// </summary>
    /// <param name="entries">The message variants available for this entry.</param>
    /// <returns>The message entry matching the last player choice, clamped to the valid range.</returns>
    private MessageEntry ResolveNpcMessage(MessageEntry[] entries)
    {
        if (entries.Length == 1)
        {
            return entries[0];
        }
        if (lastPlayerChoice >= entries.Length)
        {
            Debug.LogWarning($"NPC entry has {entries.Length} variants but player chose {lastPlayerChoice}. Clamping.", this);
        }
        return entries[Mathf.Clamp(lastPlayerChoice, 0, entries.Length - 1)];
    }

    /// <summary>
    /// Enables one option button per message entry and sets each button's label.
    /// </summary>
    /// <param name="entries">The message entries to offer as options.</param>
    private void ShowOptions(MessageEntry[] entries)
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool active = i < entries.Length;
            optionButtons[i].gameObject.SetActive(active);
            if (active)
            {
                optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = entries[i].abbreviatedMessage;
            }
        }
    }

    /// <summary>
    /// Disables all option buttons.
    /// </summary>
    private void HideOptions()
    {
        foreach (Button b in optionButtons)
        {
            b.gameObject.SetActive(false);
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Sets the profile pictures straight from the NPC and player UserInfo,
    /// so they are correct even before any chat has started.
    /// </summary>
    /// <param name="npc">The NPC this chat room belongs to.</param>
    /// <param name="player">The player's info.</param>
    public void SetProfiles(UserInfo npc, UserInfo player)
    {
        if (npc != null && npcImage != null)
        {
            npcImage.sprite = npc.UserIcon;
#if UNITY_EDITOR
            EditorUtility.SetDirty(npcImage);
#endif
        }

        if (player != null && playerImage != null)
        {
            playerImage.sprite = player.UserIcon;
#if UNITY_EDITOR
            EditorUtility.SetDirty(playerImage);
#endif
        }
    }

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
    /// Records which option the player picked.
    /// </summary>
    /// <param name="index">The index of the selected option button.</param>
    public void SelectOption(int index)
    {
        selectedOption = index;
    }

    public Image GetChatIndicator()
    {
        return chatStatusIndicatorImage;
    }

    public TextMeshProUGUI GetHeaderText()
    {
        return chatHeaderText;
    }
    #endregion
}