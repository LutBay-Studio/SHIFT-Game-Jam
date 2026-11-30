using System;
using TMPro;
using UnityEngine;

public class ClockUIHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI clockText;
    [SerializeField] private string timeFormat = "h:mm tt";

    private int lastMinute = -1;

    private void Awake()
    {
        // Auto-grab the TMP component if you attach this to the same object
        if (clockText == null)
            clockText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        DateTime now = DateTime.Now;

        // Only rebuild the string when the minute changes (avoids garbage every frame)
        if (now.Minute == lastMinute) return;
        lastMinute = now.Minute;

        clockText.text = now.ToString(timeFormat, System.Globalization.CultureInfo.InvariantCulture);
    }
}
