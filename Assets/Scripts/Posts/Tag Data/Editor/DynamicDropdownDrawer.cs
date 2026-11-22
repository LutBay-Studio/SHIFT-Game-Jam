using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(DynamicDropdownAttribute))]
public class DynamicDropdownDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var attr = (DynamicDropdownAttribute)attribute;

        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "Use with string fields only");
            return;
        }

        var optionsProp = FindSibling(property, attr.optionsAssetField);
        var asset = optionsProp != null ? optionsProp.objectReferenceValue as DropdownOptions : null;

        if (asset == null || asset.options.Count == 0)
        {
            EditorGUI.PropertyField(position, property, label); // plain text fallback
            return;
        }

        string[] opts = asset.options.ToArray();
        int index = System.Array.IndexOf(opts, property.stringValue);
        if (index < 0) index = 0;

        EditorGUI.BeginProperty(position, label, property);
        int newIndex = EditorGUI.Popup(position, label.text, index, opts);
        property.stringValue = opts[newIndex];
        EditorGUI.EndProperty();
    }

    // Finds a field that lives next to the decorated field, including
    // when the decorated field is an array element inside a struct/class.
    static SerializedProperty FindSibling(SerializedProperty property, string siblingName)
    {
        string path = property.propertyPath;

        // Only strip a trailing array-element suffix, e.g.
        // "commentsList.Array.data[0].postTags.Array.data[1]"
        //   -> "commentsList.Array.data[0].postTags"
        if (path.EndsWith("]"))
        {
            int arrayIdx = path.LastIndexOf(".Array.data[");
            if (arrayIdx >= 0) path = path.Substring(0, arrayIdx);
        }

        // "commentsList.Array.data[0].postTags" -> "commentsList.Array.data[0]."
        int lastDot = path.LastIndexOf('.');
        string parentPath = lastDot >= 0 ? path.Substring(0, lastDot + 1) : "";

        return property.serializedObject.FindProperty(parentPath + siblingName);
    }
}