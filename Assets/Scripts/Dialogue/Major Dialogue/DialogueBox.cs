using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Text-only dialogue box. Animates its width, types text and backspaces text.
/// Knows nothing about sequences or ScriptableObjects, it only displays strings.
/// </summary>
public class DialogueBox : DialogueBoxBase
{
    [Header("References")]
    [SerializeField] private RectTransform boxRect;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;

    [Header("Box Animation")]
    [Tooltip("Final width of the box. Leave at 0 to use the width the RectTransform has in the scene.")]
    [SerializeField] private float targetWidth = 0f;
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.3f;
    [SerializeField] private AnimationCurve widthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Typing")]
    [SerializeField] private float speakerTypeSpeed = 25f;   // characters per second
    [SerializeField] private float speakerEraseSpeed = 60f;
    [SerializeField] private float bodyTypeSpeed = 40f;
    [SerializeField] private float bodyEraseSpeed = 120f;
    [SerializeField] private bool useUnscaledTime = false;

    [Header("Events")]
    public UnityEvent onOpenStarted;
    public UnityEvent onOpened;
    public UnityEvent onCloseStarted;
    public UnityEvent onClosed;
    [Tooltip("Fires for each visible character typed (hook up a typing sound here).")]
    public UnityEvent onCharacterTyped;
    [Tooltip("Fires for each character backspaced.")]
    public UnityEvent onCharacterErased;

    // Skip state
    private bool isTyping;
    private bool skipTypingRequested;
    private bool isErasing;
    private bool skipErasingRequested;

    public override bool IsTyping => isTyping;
    public override bool IsErasing => isErasing;

    public override void SkipTyping()
    {
        if (isTyping) skipTypingRequested = true;
    }

    public override void SkipErasing()
    {
        if (isErasing) skipErasingRequested = true;
    }

    private void Awake()
    {
        if (boxRect == null) boxRect = transform as RectTransform;
        if (targetWidth <= 0f) targetWidth = boxRect.rect.width;
        ResetInstant();
    }

    // ---------- Box ----------

    public override IEnumerator Open()
    {
        onOpenStarted.Invoke();
        yield return AnimateWidth(0f, targetWidth, openDuration);
        onOpened.Invoke();
    }

    public override IEnumerator Close()
    {
        onCloseStarted.Invoke();
        yield return AnimateWidth(targetWidth, 0f, closeDuration);
        onClosed.Invoke();
    }

    private IEnumerator AnimateWidth(float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            SetWidth(to);
            yield break;
        }

        float t = 0f;
        while (t < 1f)
        {
            t += DeltaTime / duration;
            SetWidth(Mathf.LerpUnclamped(from, to, widthCurve.Evaluate(Mathf.Clamp01(t))));
            yield return null;
        }
        SetWidth(to);
    }

    private void SetWidth(float width)
    {
        boxRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
    }

    // ---------- Text ----------

    public override IEnumerator TypeSpeaker(string speakerName) =>
        TypeText(speakerText, speakerName, speakerTypeSpeed);

    public override IEnumerator EraseSpeaker() =>
        EraseText(speakerText, speakerEraseSpeed);

    public override IEnumerator TypeBody(string body) =>
        TypeText(bodyText, body, bodyTypeSpeed);

    public override IEnumerator EraseBody() =>
        EraseText(bodyText, bodyEraseSpeed);

    private IEnumerator TypeText(TMP_Text target, string content, float charsPerSecond)
    {
        isTyping = true;
        skipTypingRequested = false;

        target.text = content;
        target.maxVisibleCharacters = 0;
        target.ForceMeshUpdate();

        // textInfo.characterCount ignores rich text tags, so <b>, <color> etc. are safe.
        int total = target.textInfo.characterCount;
        int shown = 0;
        float timer = 0f;

        while (shown < total)
        {
            if (skipTypingRequested) break;

            timer += DeltaTime;
            int shouldShow = Mathf.Min(total, Mathf.FloorToInt(timer * charsPerSecond));

            if (shouldShow > shown)
            {
                for (int i = shown; i < shouldShow; i++)
                    if (!char.IsWhiteSpace(target.textInfo.characterInfo[i].character))
                        onCharacterTyped.Invoke();

                shown = shouldShow;
                target.maxVisibleCharacters = shown;
            }
            yield return null;
        }

        target.maxVisibleCharacters = total;
        skipTypingRequested = false;
        isTyping = false;
    }

    private IEnumerator EraseText(TMP_Text target, float charsPerSecond)
    {
        isErasing = true;
        skipErasingRequested = false;

        target.ForceMeshUpdate();
        int shown = Mathf.Min(target.maxVisibleCharacters, target.textInfo.characterCount);
        float timer = 0f;

        while (shown > 0)
        {
            if (skipErasingRequested) break;

            timer += DeltaTime;
            int toRemove = Mathf.FloorToInt(timer * charsPerSecond);

            if (toRemove > 0)
            {
                timer -= toRemove / charsPerSecond;
                shown = Mathf.Max(0, shown - toRemove);
                target.maxVisibleCharacters = shown;
                onCharacterErased.Invoke();
            }
            yield return null;
        }

        target.text = string.Empty;
        target.maxVisibleCharacters = 0;
        skipErasingRequested = false;
        isErasing = false;
    }

    // ---------- Misc ----------

    public override void ResetInstant()
    {
        isTyping = false;
        skipTypingRequested = false;
        isErasing = false;
        skipErasingRequested = false;

        speakerText.text = string.Empty;
        bodyText.text = string.Empty;
        SetWidth(0f);
    }

    private float DeltaTime => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
}