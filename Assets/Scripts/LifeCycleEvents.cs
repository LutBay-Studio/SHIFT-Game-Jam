using UnityEngine;
using UnityEngine.Events;

public class LifeCycleEvents : MonoBehaviour
{
    #region Variables
    [Header("Enable Event")]
    [SerializeField] private bool hasOnEnableEvent = true;
    [ShowIf("hasOnEnableEvent")] public UnityEvent onEnableGameobject;

    [Header("Disable Event")]
    [SerializeField] private bool hasOnDisableEvent = true;
    [ShowIf("hasOnDisableEvent")] public UnityEvent onDisableGameobject;

    [Header("Awake Event")]
    [SerializeField] private bool hasOnAwakeEvent = false;
    [ShowIf("hasOnAwakeEvent")] public UnityEvent onAwakeGameobject;

    [Header("Start Event")]
    [SerializeField] private bool hasOnStartEvent = false;
    [ShowIf("hasOnStartEvent")] public UnityEvent onStartGameobject;

    [Header("Destroy Event")]
    [SerializeField] private bool hasOnDestroyEvent = false;
    [ShowIf("hasOnDestroyEvent")] public UnityEvent onDestroyGameobject;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (hasOnAwakeEvent) onAwakeGameobject?.Invoke();
    }

    private void OnEnable()
    {
        if (hasOnEnableEvent) onEnableGameobject?.Invoke();
    }

    private void OnDisable()
    {
        if (hasOnDisableEvent) onDisableGameobject?.Invoke();
    }

    private void Start()
    {
        if (hasOnStartEvent) onStartGameobject?.Invoke();
    }

    private void OnDestroy()
    {
        if (hasOnDestroyEvent) onDestroyGameobject?.Invoke();
    }
    #endregion
}