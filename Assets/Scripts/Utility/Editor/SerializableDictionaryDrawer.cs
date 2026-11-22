using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Draws SerializableDictionary as a foldout of "key | value" rows with add/remove buttons.
/// Duplicate and null keys are tinted, since those entries are ignored at runtime.
/// Must live inside a folder named "Editor".
/// </summary>
[CustomPropertyDrawer(typeof(SerializableDictionary<,>), true)]
public class SerializableDictionaryDrawer : PropertyDrawer
{
    private const float Gap = 2f;
    private const float ButtonWidth = 22f;
    private const float AddButtonWidth = 70f;
    private const float KeyWidthRatio = 0.4f;
    private static readonly Color WarningColor = new Color(1f, 0.55f, 0.4f);

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float line = EditorGUIUtility.singleLineHeight;

        var keys = property.FindPropertyRelative("keys");
        var values = property.FindPropertyRelative("values");
        if (keys == null || values == null) return line * 3f; // room for the error box

        if (!property.isExpanded) return line;

        int count = Mathf.Min(keys.arraySize, values.arraySize);

        float height = line + Gap; // header
        for (int i = 0; i < count; i++)
            height += RowHeight(keys.GetArrayElementAtIndex(i), values.GetArrayElementAtIndex(i)) + Gap;

        return height + line; // footer with the Add button
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var keys = property.FindPropertyRelative("keys");
        var values = property.FindPropertyRelative("values");
        float line = EditorGUIUtility.singleLineHeight;

        if (keys == null || values == null)
        {
            EditorGUI.HelpBox(position,
                $"SerializableDictionaryDrawer: '{property.propertyPath}' has no serialized 'keys'/'values' " +
                $"fields (type: {property.type}). Is this a different dictionary class, or is the serialized " +
                "data stale?", MessageType.Error);
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        var headerRect = new Rect(position.x, position.y, position.width, line);
        property.isExpanded = EditorGUI.Foldout(
            headerRect, property.isExpanded, $"{label.text} ({keys.arraySize})", true);

        if (property.isExpanded)
        {
            // Keep the two lists the same length if they got out of sync somehow.
            if (values.arraySize != keys.arraySize)
                values.arraySize = keys.arraySize;

            // Indent the rows one level, then draw with manual rects.
            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel++;
            Rect area = EditorGUI.IndentedRect(position);
            EditorGUI.indentLevel = 0;

            float fieldsWidth = area.width - ButtonWidth - Gap * 2f;
            float keyWidth = fieldsWidth * KeyWidthRatio;
            float valueWidth = fieldsWidth - keyWidth;

            float y = position.y + line + Gap;
            int removeIndex = -1;

            for (int i = 0; i < keys.arraySize; i++)
            {
                var key = keys.GetArrayElementAtIndex(i);
                var value = values.GetArrayElementAtIndex(i);
                float h = RowHeight(key, value);
                bool complex = IsComplexValue(value);
                float keyH = Mathf.Max(line, EditorGUI.GetPropertyHeight(key, GUIContent.none, true));

                Rect keyRect, buttonRect;
                if (complex)
                {
                    // Key gets its own row; the value's fields are drawn underneath it.
                    keyRect = new Rect(area.x, y, area.width - ButtonWidth - Gap, keyH);
                    buttonRect = new Rect(keyRect.xMax + Gap, y, ButtonWidth, line);
                }
                else
                {
                    // Simple values sit on the same row as the key.
                    keyRect = new Rect(area.x, y, keyWidth, h);
                    var valueRect = new Rect(keyRect.xMax + Gap, y, valueWidth, h);
                    buttonRect = new Rect(valueRect.xMax + Gap, y, ButtonWidth, line);
                    EditorGUI.PropertyField(valueRect, value, GUIContent.none, true);
                }

                string problem = GetKeyProblem(keys, i);
                Color oldColor = GUI.color;
                if (problem != null) GUI.color = WarningColor;
                EditorGUI.PropertyField(keyRect, key, new GUIContent(string.Empty, problem), true);
                GUI.color = oldColor;

                if (complex)
                {
                    const float childIndent = 15f;
                    float cy = y + keyH + Gap;
                    foreach (var child in Children(value))
                    {
                        float ch = EditorGUI.GetPropertyHeight(child, true);
                        var childRect = new Rect(area.x + childIndent, cy, area.width - childIndent, ch);
                        EditorGUI.PropertyField(childRect, child, true);
                        cy += ch + Gap;
                    }
                }

                if (GUI.Button(buttonRect, "-"))
                    removeIndex = i;

                y += h + Gap;
            }

            var addRect = new Rect(area.xMax - AddButtonWidth, y, AddButtonWidth, line);
            if (GUI.Button(addRect, "+ Add"))
                AddEntry(keys, values);

            if (removeIndex >= 0)
                RemoveEntry(keys, values, removeIndex);

            EditorGUI.indentLevel = oldIndent;
        }

        EditorGUI.EndProperty();
    }

    // ---------------------------------------------------------------- helpers

    private static float RowHeight(SerializedProperty key, SerializedProperty value)
    {
        float line = EditorGUIUtility.singleLineHeight;
        float k = EditorGUI.GetPropertyHeight(key, GUIContent.none, true);

        if (IsComplexValue(value))
        {
            // Key row, then each of the value's fields stacked below it.
            float total = Mathf.Max(line, k);
            foreach (var child in Children(value))
                total += Gap + EditorGUI.GetPropertyHeight(child, true);
            return total;
        }

        float v = EditorGUI.GetPropertyHeight(value, GUIContent.none, true);
        return Mathf.Max(line, k, v);
    }

    /// <summary>True for [Serializable] classes/structs, which are drawn flattened under the key.</summary>
    private static bool IsComplexValue(SerializedProperty value)
    {
        return value.propertyType == SerializedPropertyType.Generic && !value.isArray;
    }

    /// <summary>The direct child fields of a property.</summary>
    private static IEnumerable<SerializedProperty> Children(SerializedProperty parent)
    {
        var it = parent.Copy();
        var end = parent.GetEndProperty();
        bool enter = true;
        while (it.NextVisible(enter) && !SerializedProperty.EqualContents(it, end))
        {
            enter = false;
            yield return it.Copy();
        }
    }

    private static void AddEntry(SerializedProperty keys, SerializedProperty values)
    {
        int index = keys.arraySize;
        keys.arraySize++;
        values.arraySize++;

        ResetKey(keys, index);
        ResetToDefault(values.GetArrayElementAtIndex(index));
    }

    private static void RemoveEntry(SerializedProperty keys, SerializedProperty values, int index)
    {
        // DeleteArrayElementAtIndex only nulls a non-null object reference on the first call
        // (and doesn't remove the element), so clear references first.
        ClearObjectReference(keys.GetArrayElementAtIndex(index));
        ClearObjectReference(values.GetArrayElementAtIndex(index));

        keys.DeleteArrayElementAtIndex(index);
        values.DeleteArrayElementAtIndex(index);
    }

    private static void ClearObjectReference(SerializedProperty p)
    {
        if (p.propertyType == SerializedPropertyType.ObjectReference)
            p.objectReferenceValue = null;
    }

    /// <summary>Gives a freshly added key a sensible, preferably unused, value.</summary>
    private static void ResetKey(SerializedProperty keys, int index)
    {
        var key = keys.GetArrayElementAtIndex(index);

        if (key.propertyType == SerializedPropertyType.Integer)
        {
            long max = -1;
            for (int j = 0; j < index; j++)
                max = Math.Max(max, keys.GetArrayElementAtIndex(j).longValue);
            key.longValue = max + 1;
        }
        else if (key.propertyType == SerializedPropertyType.Enum)
        {
            int enumCount = key.enumNames.Length;
            int pick = 0;
            for (int candidate = 0; candidate < enumCount; candidate++)
            {
                bool used = false;
                for (int j = 0; j < index && !used; j++)
                    used = keys.GetArrayElementAtIndex(j).enumValueIndex == candidate;

                if (!used) { pick = candidate; break; }
            }
            key.enumValueIndex = pick;
        }
        else
        {
            ResetToDefault(key);
        }
    }

    /// <summary>
    /// Resets simple types so a new row doesn't inherit the previous row's data.
    /// Complex types (nested serializable classes) are left as Unity initialises them.
    /// </summary>
    private static void ResetToDefault(SerializedProperty p)
    {
        switch (p.propertyType)
        {
            case SerializedPropertyType.Integer: p.longValue = 0; break;
            case SerializedPropertyType.Boolean: p.boolValue = false; break;
            case SerializedPropertyType.Float: p.floatValue = 0f; break;
            case SerializedPropertyType.String: p.stringValue = string.Empty; break;
            case SerializedPropertyType.ObjectReference: p.objectReferenceValue = null; break;
            case SerializedPropertyType.Enum: p.enumValueIndex = 0; break;
            case SerializedPropertyType.Vector2: p.vector2Value = Vector2.zero; break;
            case SerializedPropertyType.Vector3: p.vector3Value = Vector3.zero; break;
        }
    }

    private static string GetKeyProblem(SerializedProperty keys, int index)
    {
        var key = keys.GetArrayElementAtIndex(index);

        if (key.propertyType == SerializedPropertyType.ObjectReference && key.objectReferenceValue == null)
            return "Null key: this entry is ignored.";

        for (int j = 0; j < index; j++)
        {
            if (KeyEquals(keys.GetArrayElementAtIndex(j), key))
                return "Duplicate key: this entry is ignored (the first one wins).";
        }

        return null;
    }

    private static bool KeyEquals(SerializedProperty a, SerializedProperty b)
    {
        if (a.propertyType != b.propertyType) return false;

        switch (a.propertyType)
        {
            case SerializedPropertyType.String: return a.stringValue == b.stringValue;
            case SerializedPropertyType.Integer: return a.longValue == b.longValue;
            case SerializedPropertyType.Enum: return a.enumValueIndex == b.enumValueIndex;
            case SerializedPropertyType.Boolean: return a.boolValue == b.boolValue;
            case SerializedPropertyType.ObjectReference: return a.objectReferenceValue == b.objectReferenceValue;
            default:
                try { return Equals(a.boxedValue, b.boxedValue); } // Unity 2022.1+
                catch { return false; }
        }
    }
}