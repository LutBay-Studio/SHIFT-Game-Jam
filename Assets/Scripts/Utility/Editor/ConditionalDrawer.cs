using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

// Put this file in a folder named "Editor" (e.g. Assets/Editor/ConditionalDrawer.cs).
// ConditionalAttributes.cs stays in your normal scripts folder (e.g. Utility).
[CustomPropertyDrawer(typeof(ConditionalAttribute), true)]
public class ConditionalDrawer : PropertyDrawer
{
    #region Variables
    private const BindingFlags flags = BindingFlags.Instance | BindingFlags.Static |
                                       BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    #endregion

    #region Private Methods
    /// <summary>
    /// Checks whether the field should currently be visible in the IMGUI inspector.
    /// </summary>
    /// <param name="property">The property being drawn.</param>
    /// <returns>True if the condition allows the field to be shown.</returns>
    private bool isVisible(SerializedProperty property)
    {
        return evaluate(property.serializedObject.targetObject, (ConditionalAttribute)attribute);
    }

    /// <summary>
    /// Evaluates the condition member on the owner and applies the invert flag.
    /// </summary>
    /// <param name="owner">The object that owns the drawn field.</param>
    /// <param name="attr">The conditional attribute holding the condition settings.</param>
    /// <returns>True if the field should be visible.</returns>
    private static bool evaluate(Object owner, ConditionalAttribute attr)
    {
        if (!tryGetMemberValue(owner, attr.ConditionName, out object value))
        {
            return true; // condition member not found -> leave the field visible
        }
        bool result;
        if (attr.HasCompareValue)
        {
            result = valuesEqual(value, attr.CompareValue);
        }
        else if (value is bool b)
        {
            result = b;
        }
        else if (value is Object uo)
        {
            result = uo != null;
        }
        else
        {
            result = value != null;
        }
        return attr.Invert ? !result : result;
    }

    /// <summary>
    /// Looks for a field, property or parameterless method by name, including on base classes.
    /// </summary>
    /// <param name="obj">The object to search.</param>
    /// <param name="name">The member name to look for.</param>
    /// <param name="value">The value read from the member, or null if none was found.</param>
    /// <returns>True if a matching member was found.</returns>
    private static bool tryGetMemberValue(object obj, string name, out object value)
    {
        value = null;
        for (System.Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            FieldInfo f = t.GetField(name, flags);
            if (f != null)
            {
                value = f.GetValue(obj);
                return true;
            }
            PropertyInfo p = t.GetProperty(name, flags);
            if (p != null && p.CanRead)
            {
                value = p.GetValue(obj);
                return true;
            }
            MethodInfo m = t.GetMethod(name, flags, null, System.Type.EmptyTypes, null);
            if (m != null)
            {
                value = m.Invoke(obj, null);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Checks whether a value is an enum or an integer type.
    /// </summary>
    /// <param name="o">The value to check.</param>
    /// <returns>True if the value is an enum or integral number.</returns>
    private static bool isIntegral(object o)
    {
        return o.GetType().IsEnum || o is int || o is long || o is short || o is byte || o is uint || o is ushort;
    }

    /// <summary>
    /// Compares two values, treating enums and integer types as numerically comparable.
    /// </summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>True if the values are considered equal.</returns>
    private static bool valuesEqual(object a, object b)
    {
        if (a == null || b == null)
        {
            return a == b;
        }
        if (isIntegral(a) && isIntegral(b))
        {
            return System.Convert.ToInt64(a) == System.Convert.ToInt64(b);
        }
        return a.Equals(b);
    }
    #endregion

    #region Public API
    /// <summary>
    /// Builds the UI Toolkit inspector element and keeps its visibility in sync with the condition.
    /// </summary>
    /// <param name="property">The property being drawn.</param>
    /// <returns>The root element containing the property field.</returns>
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        var attr = (ConditionalAttribute)attribute;
        var root = new VisualElement();
        root.Add(new PropertyField(property)); // draws the field normally (UnityEvent, list, etc.)
        Object owner = property.serializedObject.targetObject;
        void refresh()
        {
            if (owner == null)
            {
                return;
            }
            root.style.display = evaluate(owner, attr) ? DisplayStyle.Flex : DisplayStyle.None;
        }
        refresh();
        root.schedule.Execute(refresh).Every(100); // re-check a few times a second
        return root;
    }

    // ---- IMGUI path: the default inspector still uses this in many Unity versions ----

    /// <summary>
    /// Returns the IMGUI height of the property, collapsing it when hidden.
    /// </summary>
    /// <param name="property">The property being drawn.</param>
    /// <param name="label">The label of the property.</param>
    /// <returns>The height the property needs in the inspector.</returns>
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!isVisible(property))
        {
            return -EditorGUIUtility.standardVerticalSpacing; // cancels the gap Unity adds, so it takes no space
        }
        return EditorGUI.GetPropertyHeight(property, label, true);
    }

    /// <summary>
    /// Draws the property in the IMGUI inspector when the condition allows it.
    /// </summary>
    /// <param name="position">The rect to draw in.</param>
    /// <param name="property">The property being drawn.</param>
    /// <param name="label">The label of the property.</param>
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (!isVisible(property))
        {
            return;
        }
        EditorGUI.PropertyField(position, property, label, true);
    }
    #endregion
}