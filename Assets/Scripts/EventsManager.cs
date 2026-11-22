using System.Collections.Generic;
using UnityEditor.Events;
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
        if (eventDictionary.TryGetValue(eventName, out var e)) e?.Invoke(eventName);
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
    public void AddEditorEventToList(string eventName, UnityAction<string> targetMethod = null)
    {
        if (string.IsNullOrWhiteSpace(eventName)) return;

        // Prevent duplicates
        foreach (var existing in eventList)
        {
            if (existing.eventName == eventName) return;
        }

        UnityEvent<string> newEvent = new UnityEvent<string>();

        // Automatically wire up the Inspector listener if a method was provided
        if (targetMethod != null)
        {
            UnityEventTools.AddPersistentListener(newEvent, targetMethod);
        }

        eventList.Add(new CustomComputerEvents
        {
            eventName = eventName,
            CustomEvent = newEvent
        });

        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    #endregion
}