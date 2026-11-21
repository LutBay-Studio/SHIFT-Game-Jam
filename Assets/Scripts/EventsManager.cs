using System.Collections.Generic;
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

    private Dictionary<string, UnityEvent<string>> eventDictionary = new Dictionary<string, UnityEvent<string>>();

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
                Debug.LogWarning($"Duplicate event name: {e.eventName}", this); ;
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

    #endregion
}