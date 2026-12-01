using System.Collections.Generic;
# if UNITY_EDITOR
using UnityEditor.Events;
#endif
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct CustomComputerEvents
{
    public string eventName;
    public UnityEvent<string> CustomEvent;
}

public class EventsManager : MonoBehaviour
{
    #region Variables

    public static EventsManager Instance { get; private set; }

    [SerializeField] private List<CustomComputerEvents> eventList = new List<CustomComputerEvents>();

    [ReadOnly, SerializeField] private SerializableDictionary<string, UnityEvent<string>> eventDictionary = new SerializableDictionary<string, UnityEvent<string>>();

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        foreach (CustomComputerEvents e in eventList)
            if (!eventDictionary.TryAdd(e.eventName, e.CustomEvent))
                Debug.LogWarning($"Duplicate event name: {e.eventName}", this);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Invokes the custom UnityEvent registered under the given event name, if one exists.
    /// </summary>
    /// <param name="eventName">The key used to look up the event in the event dictionary.</param>
    public void TriggerCustomEvent(string eventName)
    {
        if (eventDictionary.TryGetValue(eventName, out var e))
        {print("Event: " + eventName);
            e?.Invoke(eventName);
        }
        else Debug.LogWarning($"No event named '{eventName}'", this);
    }

    public void AddEvent(string eventName, UnityAction<string> callback)
    {
        if (!eventDictionary.TryGetValue(eventName, out UnityEvent<string> existingEvent))
        {
            existingEvent = new UnityEvent<string>();
            eventDictionary.Add(eventName, existingEvent);
        }

        existingEvent.AddListener(callback);
    }

    public void RemoveEvent(string eventName, UnityAction<string> callback)
    {
        if (eventDictionary.TryGetValue(eventName, out UnityEvent<string> existingEvent))
        {
            existingEvent.RemoveListener(callback);
        }
    }

#if UNITY_EDITOR
    //public void AddEditorEventToList(string eventName, UnityAction<string> targetMethod = null)
    //{
    //    if (string.IsNullOrWhiteSpace(eventName)) return;

    //    // Prevent duplicates
    //    foreach (var existing in eventList)
    //    {
    //        if (existing.eventName == eventName) return;
    //    }

    //    UnityEvent<string> newEvent = new UnityEvent<string>();

    //    // Automatically wire up the Inspector listener if a method was provided
    //    if (targetMethod != null)
    //    {
    //        UnityEventTools.AddPersistentListener(newEvent, targetMethod);
    //    }

    //    eventList.Add(new CustomComputerEvents
    //    {
    //        eventName = eventName,
    //        CustomEvent = newEvent
    //    });

    //    UnityEditor.EditorUtility.SetDirty(this);
    //}
    public void AddEditorEventToList(string eventName, UnityAction<string> targetMethod = null)
    {
        if (string.IsNullOrWhiteSpace(eventName)) return;

        int existingIndex = -1;

        // 1. Find existing event entry by name
        for (int i = 0; i < eventList.Count; i++)
        {
            if (eventList[i].eventName == eventName)
            {
                existingIndex = i;
                break;
            }
        }

        // 2. Get the existing struct or create a new one
        CustomComputerEvents targetEntry = existingIndex >= 0
            ? eventList[existingIndex]
            : new CustomComputerEvents
            {
                eventName = eventName,
                CustomEvent = new UnityEvent<string>()
            };

        // 3. Add the listener only if it isn't already registered
        if (targetMethod != null)
        {
            if (targetEntry.CustomEvent == null)
                targetEntry.CustomEvent = new UnityEvent<string>();

            if (!IsPersistentListenerAlreadyAdded(targetEntry.CustomEvent, targetMethod))
            {
                UnityEventTools.AddPersistentListener(targetEntry.CustomEvent, targetMethod);
            }
        }

        // 4. Write the struct back to the list (or add it if new)
        if (existingIndex >= 0)
            eventList[existingIndex] = targetEntry;
        else
            eventList.Add(targetEntry);

        UnityEditor.EditorUtility.SetDirty(this);
    }

    private bool IsPersistentListenerAlreadyAdded(UnityEventBase unityEvent, UnityAction<string> targetMethod)
    {
        Object targetObj = targetMethod.Target as Object;
        string methodName = targetMethod.Method.Name;

        int count = unityEvent.GetPersistentEventCount();
        for (int i = 0; i < count; i++)
        {
            if (unityEvent.GetPersistentTarget(i) == targetObj &&
                unityEvent.GetPersistentMethodName(i) == methodName)
            {
                return true;
            }
        }

        return false;
    }

#endif

    #endregion
}