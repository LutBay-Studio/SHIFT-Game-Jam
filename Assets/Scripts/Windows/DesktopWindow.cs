using UnityEngine;

public class DesktopWindow : MonoBehaviour
{
    public RectTransform titleBar; // drag handle, a child of this panel

    [HideInInspector] public Canvas canvas;
    [HideInInspector] public RectTransform rect;

    void Awake()
    {
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>(); // the canvas that groups this window
    }
}