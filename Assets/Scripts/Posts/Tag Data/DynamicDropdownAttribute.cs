using UnityEngine;

public class DynamicDropdownAttribute : PropertyAttribute
{
    public string optionsAssetField;

    // Name of a field on the same script that holds the DropdownOptions asset
    public DynamicDropdownAttribute(string optionsAssetField)
    {
        this.optionsAssetField = optionsAssetField;
    }
}