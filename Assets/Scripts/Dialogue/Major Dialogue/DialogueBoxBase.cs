using System.Collections;
using UnityEngine;

/// <summary>
/// Contract between DialogueHandler and any dialogue box implementation.
/// Every step is a coroutine so the handler can simply "yield return" it
/// and wait for the animation to finish.
/// </summary>
public abstract class DialogueBoxBase : MonoBehaviour
{
    /// <summary>Box grows from zero width to full width.</summary>
    public abstract IEnumerator Open();

    /// <summary>Box shrinks from full width back to zero.</summary>
    public abstract IEnumerator Close();

    public abstract IEnumerator TypeSpeaker(string speakerName);
    public abstract IEnumerator EraseSpeaker();

    public abstract IEnumerator TypeBody(string body);
    public abstract IEnumerator EraseBody();

    /// <summary>True while a speaker or body string is being typed.</summary>
    public abstract bool IsTyping { get; }

    /// <summary>Instantly reveals the text currently being typed. Does nothing if not typing.</summary>
    public abstract void SkipTyping();

    /// <summary>True while a speaker or body string is being backspaced.</summary>
    public abstract bool IsErasing { get; }

    /// <summary>Instantly clears the text currently being erased. Does nothing if not erasing.</summary>
    public abstract void SkipErasing();

    /// <summary>Instantly clears everything and collapses the box (used when a sequence is stopped).</summary>
    public abstract void ResetInstant();
}