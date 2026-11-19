using System.Collections.Generic;
using UnityEngine;

#region Structs
[System.Serializable]
public struct ChatEntry
{
    public UserInfo userInfo;
    public bool needsPlayerInput;
    public string abbreviatedMessage;
    [TextArea(3, 10)]
    public string message;
    public float typingStartDelay;
    public float postMessageWait;
}
#endregion

[CreateAssetMenu(fileName = "NewChat", menuName = "Chat/ChatSegment")]
public class ConvoSegment : ScriptableObject
{
    #region Variables
    [Header("Conversation Data")]
    [SerializeField] private List<ChatEntry> chatEntries = new List<ChatEntry>();
    [SerializeField] private string completeConvoEventId;
    #endregion

    #region Public API
    /// <summary>
    /// The ordered list of chat entries in this conversation segment.
    /// </summary>
    public List<ChatEntry> ChatEntries
    {
        get
        {
            return chatEntries;
        }
    }

    /// <summary>
    /// The event ID triggered when this conversation segment completes.
    /// </summary>
    public string CompleteConvoEventId
    {
        get
        {
            return completeConvoEventId;
        }
    }
    #endregion
}