using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

// Put this file in a folder named "Editor" (e.g. Assets/Editor/SearchableListsEditor.cs).
// It gives every top-level List<T> / array on every MonoBehaviour a search box.
// Scripts that have their own specific custom editor keep using that editor instead.
[CanEditMultipleObjects]
[CustomEditor(typeof(MonoBehaviour), true)]
public class SearchableListsEditor : Editor
{
    #region Variables

    private readonly Dictionary<string, string> searches = new Dictionary<string, string>();

    #endregion

    #region Private Methods

    /// <summary>
    /// Draws a list or array property as a foldout with a search field, add button, and remove buttons per element.
    /// </summary>
    /// <param name="list">The serialized list or array property to draw.</param>
    private void drawSearchableList(SerializedProperty list)
    {
        drawFoldout(list);
        if (!list.isExpanded) return;

        EditorGUI.indentLevel++;

        searches.TryGetValue(list.propertyPath, out string search);
        search = EditorGUILayout.TextField(GUIContent.none, search ?? "", EditorStyles.toolbarSearchField);
        searches[list.propertyPath] = search;
        bool filtering = !string.IsNullOrEmpty(search);

        int shown = 0;
        for (int i = 0; i < list.arraySize; i++)
        {
            SerializedProperty element = list.GetArrayElementAtIndex(i);
            if (filtering && !getSearchText(element).Contains(search, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            EditorGUILayout.BeginHorizontal();
            if (element.propertyType == SerializedPropertyType.Generic)
            {
                EditorGUILayout.PropertyField(element, new GUIContent(getLabel(element, i)), true);
            }
            else
            {
                EditorGUILayout.PropertyField(element, GUIContent.none, true);
            }

            if (GUILayout.Button("-", GUILayout.Width(22)))
            {
                list.DeleteArrayElementAtIndex(i);
                EditorGUILayout.EndHorizontal();
                break;
            }
            EditorGUILayout.EndHorizontal();
            shown++;
        }

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(filtering ? $"{shown} / {list.arraySize} shown" : $"{list.arraySize} items",
            EditorStyles.miniLabel);
        if (GUILayout.Button("Add", GUILayout.Width(60)))
        {
            list.InsertArrayElementAtIndex(list.arraySize);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUI.indentLevel--;
    }

    /// <summary>
    /// Draws the foldout header for a list property, showing its display name and element count.
    /// </summary>
    /// <param name="list">The serialized list property.</param>
    private void drawFoldout(SerializedProperty list)
    {
        list.isExpanded = EditorGUILayout.Foldout(list.isExpanded, $"{list.displayName} ({list.arraySize})", true);
    }

    /// <summary>
    /// Returns a label for a struct/class element: the first non-empty string field inside, else "Element N".
    /// </summary>
    /// <param name="element">The element to inspect.</param>
    /// <param name="index">The element's index, used as a fallback label.</param>
    /// <returns>The first non-empty string field found, or "Element N".</returns>
    private static string getLabel(SerializedProperty element, int index)
    {
        SerializedProperty c = element.Copy();
        SerializedProperty end = element.GetEndProperty();
        while (c.Next(true) && !SerializedProperty.EqualContents(c, end))
        {
            if (c.propertyType == SerializedPropertyType.String && !string.IsNullOrEmpty(c.stringValue))
            {
                return c.stringValue;
            }
        }
        return $"Element {index}";
    }

    /// <summary>
    /// Builds all searchable text for an element (strings, object names, enum names), including nested fields.
    /// </summary>
    /// <param name="element">The element to inspect.</param>
    /// <returns>A concatenated string of all searchable values found on the element.</returns>
    private static string getSearchText(SerializedProperty element)
    {
        var sb = new StringBuilder();
        append(sb, element);

        if (element.propertyType == SerializedPropertyType.Generic)
        {
            SerializedProperty c = element.Copy();
            SerializedProperty end = element.GetEndProperty();
            while (c.Next(true) && !SerializedProperty.EqualContents(c, end))
            {
                append(sb, c);
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// Appends a property's searchable value to the given string builder, if it has one.
    /// </summary>
    /// <param name="sb">The string builder to append to.</param>
    /// <param name="p">The property whose value should be appended.</param>
    private static void append(StringBuilder sb, SerializedProperty p)
    {
        switch (p.propertyType)
        {
            case SerializedPropertyType.String:
                sb.Append(p.stringValue).Append(' ');
                break;
            case SerializedPropertyType.ObjectReference:
                if (p.objectReferenceValue)
                {
                    sb.Append(p.objectReferenceValue.name).Append(' ');
                }
                break;
            case SerializedPropertyType.Enum:
                if (p.enumValueIndex >= 0 && p.enumValueIndex < p.enumDisplayNames.Length)
                {
                    sb.Append(p.enumDisplayNames[p.enumValueIndex]).Append(' ');
                }
                break;
            case SerializedPropertyType.Integer:
            case SerializedPropertyType.Float:
                sb.Append(p.propertyType == SerializedPropertyType.Integer
                    ? p.intValue.ToString() : p.floatValue.ToString()).Append(' ');
                break;
        }
    }

    #endregion

    #region Public API

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty prop = serializedObject.GetIterator();
        bool enterChildren = true;
        while (prop.NextVisible(enterChildren))
        {
            enterChildren = false;

            if (prop.propertyPath == "m_Script")
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.PropertyField(prop, true);
                }
            }
            else if (prop.isArray && prop.propertyType == SerializedPropertyType.Generic)
            {
                drawSearchableList(prop);
            }
            else
            {
                EditorGUILayout.PropertyField(prop, true);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

    #endregion
}