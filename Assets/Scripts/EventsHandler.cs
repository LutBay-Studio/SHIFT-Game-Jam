using UnityEngine;

public class EventsHandler : MonoBehaviour
{
    public string eventName;

    public void TriggerEvent()
    {
        TriggerEventOverride(eventName);
    }
    public void TriggerEventOverride(string eventName)
    {
        EventsManager.Instance.TriggerCustomEvent(eventName);
    }
}
