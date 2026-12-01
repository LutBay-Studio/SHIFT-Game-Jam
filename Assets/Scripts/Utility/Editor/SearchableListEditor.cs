using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

// Put this file in a folder named "Editor" (e.g. Assets/Editor/SearchableListsEditor.cs).
// It gives every top-level List<T> / array on every MonoBehaviour a search box.
// Lists of Unity objects (prefabs, assets, components...) also accept drag and drop, including multiple objects at once.
// Scripts that have their own specific custom editor keep using that editor instead.
[CanEditMultipleObjects]
[CustomEditor(typeof(MonoBehaviour), true)]
public class SearchableListsEditor : Editor
{
    #region Variables

    private readonly Dictionary<string, string> searches = new Dictionary<string, string>();
    private readonly Dictionary<string, Rect> listRects = new Dictionary<string, Rect>();
    private static readonly Dictionary<string, Type> objectTypeCache = new Dictionary<string, Type>();
    private readonly Dictionary<string, Dictionary<int, Rect>> rowRects = new Dictionary<string, Dictionary<int, Rect>>();

    private string draggedListPath;
    private int draggedIndex = -1;
    private int dropIndex = -1;

    #endregion

    #region Private Methods

    /// <summary>
    /// Draws a list or array property and makes the whole list area a drag and drop target.
    /// </summary>
    /// <param name="list">The serialized list or array property to draw.</param>
    private void drawSearchableList(SerializedProperty list)
    {
        // Handled before drawing so drops over individual elements add to the list instead of replacing one element
        handleDrop(list);

        Rect area = EditorGUILayout.BeginVertical();
        drawListContents(list);
        EditorGUILayout.EndVertical();

        if (Event.current.type == EventType.Repaint)
        {
            listRects[list.propertyPath] = area;
        }
    }

    /// <summary>
    /// Draws a list as a foldout with a search field, add button, and remove buttons per element.
    /// </summary>
    /// <param name="list">The serialized list or array property to draw.</param>
    private void drawListContents(SerializedProperty list)
    {
        drawFoldout(list);
        if (!list.isExpanded) return;

        EditorGUI.indentLevel++;

        searches.TryGetValue(list.propertyPath, out string search);
        search = EditorGUILayout.TextField(GUIContent.none, search ?? "", EditorStyles.toolbarSearchField);
        searches[list.propertyPath] = search;
        bool filtering = !string.IsNullOrEmpty(search);

        if (!rowRects.TryGetValue(list.propertyPath, out Dictionary<int, Rect> rows))
        {
            rows = new Dictionary<int, Rect>();
            rowRects[list.propertyPath] = rows;
        }
        if (Event.current.type == EventType.Repaint)
        {
            rows.Clear();
        }

        bool draggingThisList = draggedListPath == list.propertyPath;
        int moveFrom = -1;
        int moveTo = -1;

        int shown = 0;
        for (int i = 0; i < list.arraySize; i++)
        {
            SerializedProperty element = list.GetArrayElementAtIndex(i);
            if (filtering && !getSearchText(element).Contains(search, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            Rect row = EditorGUILayout.BeginHorizontal();
            if (Event.current.type == EventType.Repaint)
            {
                rows[i] = row;
            }

            drawDragHandle(list, i, rows, ref moveFrom, ref moveTo);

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

            if (draggingThisList && Event.current.type == EventType.Repaint && i == dropIndex && dropIndex != draggedIndex)
            {
                float y = dropIndex < draggedIndex ? row.yMin : row.yMax;
                EditorGUI.DrawRect(new Rect(row.x, y - 1f, row.width, 2f), new Color(0.24f, 0.48f, 0.9f));
            }
            shown++;
        }

        // Applied after the loop so the array is not reordered while it is still being drawn
        if (moveFrom >= 0 && moveTo >= 0)
        {
            list.MoveArrayElement(moveFrom, moveTo);
            GUI.changed = true;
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
    /// Adds dragged objects to the list when they are dropped anywhere on it, even while it is collapsed.
    /// </summary>
    /// <param name="list">The serialized list or array property that may receive the drop.</param>
    private void handleDrop(SerializedProperty list)
    {
        Event e = Event.current;
        if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return;
        if (!listRects.TryGetValue(list.propertyPath, out Rect area) || !area.Contains(e.mousePosition)) return;

        Type elementType = getObjectElementType(list);
        if (elementType == null) return;

        var accepted = new List<UnityEngine.Object>();
        foreach (UnityEngine.Object dropped in DragAndDrop.objectReferences)
        {
            UnityEngine.Object resolved = resolveDropped(dropped, elementType);
            if (resolved != null)
            {
                accepted.Add(resolved);
            }
        }

        if (accepted.Count == 0)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
            return;
        }

        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

        if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();
            foreach (UnityEngine.Object obj in accepted)
            {
                list.InsertArrayElementAtIndex(list.arraySize);
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = obj;
            }
            GUI.changed = true;
        }

        e.Use();
    }

    /// <summary>
    /// Draws a grab handle for one list element and handles click-and-drag reordering with it.
    /// </summary>
    /// <param name="list">The serialized list the element belongs to.</param>
    /// <param name="index">The element's index in the list.</param>
    /// <param name="rows">The row rectangles recorded during the last repaint, keyed by element index.</param>
    /// <param name="moveFrom">Set to the dragged element's index when a drag finishes.</param>
    /// <param name="moveTo">Set to the index the element should move to when a drag finishes.</param>
    private void drawDragHandle(SerializedProperty list, int index, Dictionary<int, Rect> rows, ref int moveFrom, ref int moveTo)
    {
        Rect handle = GUILayoutUtility.GetRect(16f, EditorGUIUtility.singleLineHeight, GUILayout.Width(16f));
        int id = GUIUtility.GetControlID(FocusType.Passive, handle);
        Event e = Event.current;

        switch (e.GetTypeForControl(id))
        {
            case EventType.Repaint:
                var color = new Color(0.55f, 0.55f, 0.55f);
                float centerY = handle.center.y;
                for (int line = -1; line <= 1; line++)
                {
                    EditorGUI.DrawRect(new Rect(handle.x + 3f, centerY + line * 4f - 1f, 10f, 2f), color);
                }
                EditorGUIUtility.AddCursorRect(handle, MouseCursor.MoveArrow);
                break;

            case EventType.MouseDown:
                if (e.button == 0 && handle.Contains(e.mousePosition))
                {
                    GUIUtility.hotControl = id;
                    draggedListPath = list.propertyPath;
                    draggedIndex = index;
                    dropIndex = index;
                    e.Use();
                }
                break;

            case EventType.MouseDrag:
                if (GUIUtility.hotControl == id)
                {
                    dropIndex = getNearestRow(rows, e.mousePosition.y, dropIndex);
                    e.Use();
                    Repaint();
                }
                break;

            case EventType.MouseUp:
                if (GUIUtility.hotControl == id)
                {
                    GUIUtility.hotControl = 0;
                    if (dropIndex >= 0 && dropIndex != index)
                    {
                        moveFrom = index;
                        moveTo = dropIndex;
                    }
                    draggedListPath = null;
                    draggedIndex = -1;
                    dropIndex = -1;
                    e.Use();
                    Repaint();
                }
                break;
        }
    }

    /// <summary>
    /// Finds which visible row is closest to a vertical mouse position.
    /// </summary>
    /// <param name="rows">The row rectangles keyed by element index.</param>
    /// <param name="mouseY">The mouse's vertical position.</param>
    /// <param name="fallback">The index to return if there are no rows.</param>
    /// <returns>The element index of the closest row.</returns>
    private static int getNearestRow(Dictionary<int, Rect> rows, float mouseY, int fallback)
    {
        int best = fallback;
        float bestDistance = float.MaxValue;
        foreach (KeyValuePair<int, Rect> pair in rows)
        {
            Rect r = pair.Value;
            float distance = mouseY < r.yMin ? r.yMin - mouseY : mouseY > r.yMax ? mouseY - r.yMax : 0f;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = pair.Key;
            }
        }
        return best;
    }

    /// <summary>
    /// Finds the Unity object type a list holds, or null if the list is not a list of object references.
    /// </summary>
    /// <param name="list">The serialized list or array property.</param>
    /// <returns>The element type, or null if the list does not hold object references.</returns>
    private static Type getObjectElementType(SerializedProperty list)
    {
        string typeName = list.arrayElementType; // looks like "PPtr<$Sprite>" for object references
        if (!typeName.StartsWith("PPtr<$")) return null;

        string name = typeName.Substring(6, typeName.Length - 7);
        if (objectTypeCache.TryGetValue(name, out Type cached))
        {
            return cached;
        }

        Type found = name == "Object" ? typeof(UnityEngine.Object) : null;
        if (found == null)
        {
            foreach (Type type in TypeCache.GetTypesDerivedFrom<UnityEngine.Object>())
            {
                if (type.Name == name)
                {
                    found = type;
                    break;
                }
            }
        }

        objectTypeCache[name] = found;
        return found;
    }

    /// <summary>
    /// Converts a dragged object into something the list can hold, e.g. a GameObject into one of its components.
    /// </summary>
    /// <param name="dropped">The object that was dragged.</param>
    /// <param name="elementType">The type the list holds.</param>
    /// <returns>The object to add, or null if the dragged object does not fit.</returns>
    private static UnityEngine.Object resolveDropped(UnityEngine.Object dropped, Type elementType)
    {
        if (elementType.IsInstanceOfType(dropped))
        {
            return dropped;
        }

        if (typeof(Component).IsAssignableFrom(elementType))
        {
            if (dropped is GameObject go)
            {
                return go.GetComponent(elementType);
            }
            if (dropped is Component component)
            {
                return component.GetComponent(elementType);
            }
        }

        if (elementType == typeof(GameObject) && dropped is Component source)
        {
            return source.gameObject;
        }

        return null;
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