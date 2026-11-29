using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Looks up dialogue sequences by key and drives a DialogueBoxBase through them.
/// Call PlayDialogueSequence("key") from code or from any UnityEvent.
/// Call Advance() from a Next button to skip typing, go to the next line, or skip erasing.
/// </summary>
public class DialogueHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogueBoxBase dialogueBox;

    [Header("Data")]
    [SerializeField] private List<DialogueSequence> sequences = new List<DialogueSequence>();
    private Dictionary<string,string> keyPairs = new Dictionary<string,string>();

    [Header("Queue")]
    [Tooltip("If off, a key that is currently playing or already waiting in the queue is not added again " +
             "(stops spam-clicking a trigger from filling the queue).")]
    [SerializeField] private bool allowDuplicatesInQueue = false;
    [Tooltip("Maximum sequences waiting in the queue. 0 = unlimited.")]
    [SerializeField] private int maxQueueSize = 0;

    [Header("Events")]
    public UnityEvent<string> onSequenceQueued;        // key (fired when added to the queue)
    public UnityEvent<string> onSequenceStarted;       // key
    public UnityEvent<string> onSequenceFinished;      // key
    public UnityEvent onSequenceStopped;               // stopped early via Stop()
    public UnityEvent<string> onSpeakerChanged;        // new speaker name
    public UnityEvent<string> onLineStarted;           // line text body
    public UnityEvent<string> onLineFinished;          // line text body (after the player clicks Next)

    /// <summary>Raw-object versions for code subscribers who want the whole ScriptableObject.</summary>
    public event System.Action<Dialogue_ScriptableObject> LineStarted;
    public event System.Action<Dialogue_ScriptableObject> LineFinished;

    private readonly Dictionary<string, List<Dialogue_ScriptableObject>> lookup = new();
    private readonly Queue<string> queue = new();
    private Coroutine running;
    private string currentKey;

    // Advance state
    private bool waitingForAdvance;
    private bool advanceRequested;

    public bool IsPlaying => running != null;
    public int QueueCount => queue.Count;

    private void Awake() => BuildLookup();

    // Optional keyboard shortcut. Uncomment if you want it.
    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space)) Advance();
    // }

    private void BuildLookup()
    {
        lookup.Clear();
        keyPairs.Clear();
        foreach (var seq in sequences)
        {
            if (string.IsNullOrEmpty(seq.key))
            {
                Debug.LogWarning("DialogueHandler: a sequence has an empty key and was skipped.", this);
                continue;
            }
            if (lookup.ContainsKey(seq.key))
            {
                Debug.LogWarning($"DialogueHandler: duplicate key '{seq.key}', ignoring the later one.", this);
                continue;
            }

            var lines = seq.dialogues.Where(d => d != null);

            lookup.Add(seq.key, lines.ToList());
            keyPairs.Add(seq.key, seq.finishKey);
        }
    }

    // ---------- Public API ----------

    public void PlayDialogueSequence(string key)
    {
        if (!lookup.TryGetValue(key, out var lines) || lines.Count == 0)
        {
            Debug.LogWarning($"DialogueHandler: no dialogue found for key '{key}'.", this);
            return;
        }

        if (!IsPlaying)
        {
            StartSequence(key, lines);
            return;
        }

        // Busy: add to the queue instead.
        if (!allowDuplicatesInQueue && (key == currentKey || queue.Contains(key))) return;
        if (maxQueueSize > 0 && queue.Count >= maxQueueSize) return;

        queue.Enqueue(key);
        onSequenceQueued.Invoke(key);
    }

    /// <summary>
    /// Hook this to the Next button.
    /// 1st click: finish typing instantly.
    /// 2nd click: go to the next line (starts the erase).
    /// 3rd click: skip the erase animation.
    /// </summary>
    public void Advance()
    {
        if (!IsPlaying) return;

        if (dialogueBox.IsTyping)
            dialogueBox.SkipTyping();
        else if (waitingForAdvance)
            advanceRequested = true;
        else if (dialogueBox.IsErasing)
            dialogueBox.SkipErasing();
    }

    /// <summary>Stops the current sequence immediately and clears the queue.</summary>
    public void Stop()
    {
        queue.Clear();
        if (!IsPlaying) return;

        StopCoroutine(running);
        running = null;
        currentKey = null;
        waitingForAdvance = false;
        advanceRequested = false;
        dialogueBox.ResetInstant();
        onSequenceStopped.Invoke();
    }

    /// <summary>Removes waiting sequences but lets the current one finish.</summary>
    public void ClearQueue() => queue.Clear();

    private void StartSequence(string key, List<Dialogue_ScriptableObject> lines)
    {
        currentKey = key;
        running = StartCoroutine(RunSequence(key, lines));
    }

    private void PlayNextInQueue()
    {
        // A listener on onSequenceFinished may have already started something; don't overlap.
        while (!IsPlaying && queue.Count > 0)
        {
            string next = queue.Dequeue();
            if (lookup.TryGetValue(next, out var lines) && lines.Count > 0)
                StartSequence(next, lines);
        }
    }

    // ---------- Flow ----------

    private IEnumerator RunSequence(string key, List<Dialogue_ScriptableObject> lines)
    {
        onSequenceStarted.Invoke(key);
        yield return dialogueBox.Open();

        string currentSpeaker = null;

        for (int i = 0; i < lines.Count; i++)
        {
            var line = lines[i];

            // Speaker: type on first line, or backspace + retype when it changes.
            if (i == 0 || line.dialogueName != currentSpeaker)
            {
                if (i > 0) yield return dialogueBox.EraseSpeaker();

                currentSpeaker = line.dialogueName;
                onSpeakerChanged.Invoke(currentSpeaker);
                yield return dialogueBox.TypeSpeaker(currentSpeaker);
            }

            onLineStarted.Invoke(line.textBody);
            LineStarted?.Invoke(line);

            yield return dialogueBox.TypeBody(line.textBody);

            // Wait for the player to click Next instead of a timer.
            advanceRequested = false;
            waitingForAdvance = true;
            yield return new WaitUntil(() => advanceRequested);
            waitingForAdvance = false;

            onLineFinished.Invoke(line.textBody);
            LineFinished?.Invoke(line);

            // Body is always backspaced before the next line (or before closing).
            yield return dialogueBox.EraseBody();
        }

        // End: body is already erased, now speaker, then box collapses.
        yield return dialogueBox.EraseSpeaker();
        yield return dialogueBox.Close();

        running = null;
        currentKey = null;

        onSequenceFinished.Invoke(keyPairs[key]);

        PlayNextInQueue();
    }
}