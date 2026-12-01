using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class DelayEvent : MonoBehaviour
{
    [Tooltip("Default delay in seconds, used by StartTimer() with no argument or when Start On Awake is on.")]
    [SerializeField] private float defaultDelay = 1f;

    [SerializeField] private bool startOnEnable = false;
    [Tooltip("If true, ignores Time.timeScale (works while the game is paused).")]
    [SerializeField] private bool useUnscaledTime = false;

    public UnityEvent onTimerComplete;

    private Coroutine timerRoutine;

    public bool IsRunning => timerRoutine != null;

    private void OnEnable()
    {
        if (startOnEnable)
            StartTimer(defaultDelay);
    }

    private void OnDisable()
    {
        CancelTimer();
    }

    // Callable from UnityEvents/buttons in the Inspector (no float param needed)
    public void StartTimer()
    {
        StartTimer(defaultDelay);
    }

    // Callable from code or from a UnityEvent with a dynamic float
    public void StartTimer(float seconds)
    {
        CancelTimer(); // restart if already running
        timerRoutine = StartCoroutine(TimerCoroutine(seconds));
    }

    public void CancelTimer()
    {
        if (timerRoutine != null)
        {
            StopCoroutine(timerRoutine);
            timerRoutine = null;
        }
    }

    private IEnumerator TimerCoroutine(float seconds)
    {
        if (useUnscaledTime)
            yield return new WaitForSecondsRealtime(seconds);
        else
            yield return new WaitForSeconds(seconds);

        timerRoutine = null;
        onTimerComplete?.Invoke();
    }
}