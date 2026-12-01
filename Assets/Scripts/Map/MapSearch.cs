using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSearch : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown houseNumDropdown;
    [SerializeField] private TMP_Dropdown streetNameDropdown;
    [SerializeField] private TMP_Dropdown cityNameDropdown;
    [SerializeField] private Button searchButton;
    [SerializeField] private string correctAddress;

    [Header("")]
    [SerializeField] private MapFocus mapFocus;

    [Header("")]
    [SerializeField]
    private SerializableDictionary<string, RectTransform> addressFocusPointDictionary
        = new SerializableDictionary<string, RectTransform>();

    private static string BuildAddress(string house, string street, string city)
        => $"{house} {street} {city}";

    private static string GetText(TMP_Dropdown d)
        => d.options.Count > 0 ? d.options[d.value].text : string.Empty;

    private string CurrentAddress()
        => BuildAddress(GetText(houseNumDropdown), GetText(streetNameDropdown), GetText(cityNameDropdown));

    [ContextMenu("Update Address Dictionary")]
    private void PopulateAddress()
    {
        // Keep any waypoints already assigned in the inspector
        var old = new Dictionary<string, RectTransform>();
        foreach (var kvp in addressFocusPointDictionary)
            old[kvp.Key] = kvp.Value;

        addressFocusPointDictionary.Clear();

        foreach (var house in houseNumDropdown.options)
            foreach (var street in streetNameDropdown.options)
                foreach (var city in cityNameDropdown.options)
                {
                    string key = BuildAddress(house.text, street.text, city.text);
                    old.TryGetValue(key, out RectTransform existing);
                    addressFocusPointDictionary[key] = existing; // null if new, assign in inspector
                }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    private void OnEnable()
    {
        searchButton.onClick.AddListener(SearchWaypoint);
    }
    private void OnDisable()
    {
        searchButton?.onClick.RemoveListener(SearchWaypoint);
    }

    

    public void SearchWaypoint()
    {
        string address = CurrentAddress();

        if (addressFocusPointDictionary.TryGetValue(address, out RectTransform point) && point != null)
            mapFocus.FocusOn(point);
        else
        {
            Debug.LogWarning($"No waypoint assigned for address: '{address}'", this);


        }

        if (address != correctAddress)
        {
            EventsManager.Instance.TriggerCustomEvent("Wrong Address Dialogue");
        }
        else
        {
            EventsManager.Instance.TriggerCustomEvent("Correct Address Dialogue");
        }

    }
}