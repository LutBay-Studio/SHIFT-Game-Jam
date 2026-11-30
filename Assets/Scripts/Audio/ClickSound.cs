using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class ClickSound : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    void OnEnable()
    {
        clickAction.action.performed += OnClick;
        clickAction.action.Enable();
    }

    void OnDisable()
    {
        clickAction.action.performed -= OnClick;
    }

    void OnClick(InputAction.CallbackContext ctx)
    {
        // Pass-Through fires on press AND release, so only react to press
        if (ctx.ReadValueAsButton()) AudioManager.Instance.PlayOneShot("Mouse");
    }
    //void Update()
    //{
    //    var mouse = Mouse.current;
    //    if (mouse == null) return;

    //    if (mouse.leftButton.wasPressedThisFrame)
    //        AudioManager.Instance.PlayOneShot("Mouse");
    //}
}
