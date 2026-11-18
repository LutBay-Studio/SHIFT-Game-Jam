using System;
using UnityEngine;

// Keep this file OUTSIDE any Editor folder (e.g. Assets/Scripts/ConditionalAttributes.cs),
// because your game scripts use these attributes.

[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public abstract class ConditionalAttribute : PropertyAttribute
{
    #region Variables
    public readonly string ConditionName;
    public readonly object CompareValue;
    public readonly bool HasCompareValue;
    public readonly bool Invert;
    #endregion

    #region Public API
    /// <summary>
    /// Creates a conditional attribute that checks a member by name.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    /// <param name="invert">True to invert the result of the condition.</param>
    protected ConditionalAttribute(string conditionName, bool invert)
    {
        ConditionName = conditionName;
        Invert = invert;
    }

    /// <summary>
    /// Creates a conditional attribute that compares a member's value against a given value.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    /// <param name="compareValue">The value the member is compared against.</param>
    /// <param name="invert">True to invert the result of the condition.</param>
    protected ConditionalAttribute(string conditionName, object compareValue, bool invert)
    {
        ConditionName = conditionName;
        CompareValue = compareValue;
        HasCompareValue = true;
        Invert = invert;
    }
    #endregion
}

/// <summary>Show the field only when the condition is true (or equals the given value).</summary>
public class ShowIfAttribute : ConditionalAttribute
{
    #region Public API
    /// <summary>
    /// Shows the field only when the named member evaluates to true.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    public ShowIfAttribute(string conditionName) : base(conditionName, false)
    {
    }

    /// <summary>
    /// Shows the field only when the named member equals the given value.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    /// <param name="compareValue">The value the member is compared against.</param>
    public ShowIfAttribute(string conditionName, object compareValue) : base(conditionName, compareValue, false)
    {
    }
    #endregion
}

/// <summary>Hide the field when the condition is true (or equals the given value).</summary>
public class HideIfAttribute : ConditionalAttribute
{
    #region Public API
    /// <summary>
    /// Hides the field when the named member evaluates to true.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    public HideIfAttribute(string conditionName) : base(conditionName, true)
    {
    }

    /// <summary>
    /// Hides the field when the named member equals the given value.
    /// </summary>
    /// <param name="conditionName">The name of the field, property or method to evaluate.</param>
    /// <param name="compareValue">The value the member is compared against.</param>
    public HideIfAttribute(string conditionName, object compareValue) : base(conditionName, compareValue, true)
    {
    }
    #endregion
}