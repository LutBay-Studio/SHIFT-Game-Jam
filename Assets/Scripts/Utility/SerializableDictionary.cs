using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A Dictionary that Unity can serialize and show in the Inspector.
/// Use it directly as a field type, e.g.
///     public SerializableDictionary&lt;string, GameObject&gt; prefabs;
/// Works in MonoBehaviours, ScriptableObjects and [Serializable] classes.
/// </summary>
[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
    // Names are referenced by the PropertyDrawer. Keep them as "keys" and "values".
    [SerializeField] private List<TKey> keys = new List<TKey>();
    [SerializeField] private List<TValue> values = new List<TValue>();

    public SerializableDictionary() { }

    public SerializableDictionary(IDictionary<TKey, TValue> source) : base(source) { }

    public void OnBeforeSerialize()
    {
        // The lists are the source of truth while you edit in the Inspector.
        // Only rewrite them if the dictionary was changed from code, otherwise
        // duplicate or half-finished entries would vanish while you type.
        if (ListsMatchDictionary()) return;

        keys.Clear();
        values.Clear();
        foreach (var pair in this)
        {
            keys.Add(pair.Key);
            values.Add(pair.Value);
        }
    }

    public void OnAfterDeserialize()
    {
        Clear();
        int count = Math.Min(keys.Count, values.Count);
        for (int i = 0; i < count; i++)
        {
            var key = keys[i];
            if (key == null) continue; // null keys are not allowed in a Dictionary
            TryAdd(key, values[i]);    // first entry wins, duplicates are ignored
        }
    }

    /// <summary>
    /// True if the serialized lists describe exactly the same content as the dictionary
    /// (ignoring null keys and later duplicates, which never make it into the dictionary).
    /// </summary>
    private bool ListsMatchDictionary()
    {
        if (keys.Count != values.Count) return false;

        var valueComparer = EqualityComparer<TValue>.Default;
        var seen = new HashSet<TKey>(Comparer);

        for (int i = 0; i < keys.Count; i++)
        {
            var key = keys[i];
            if (key == null || !seen.Add(key)) continue;

            if (!TryGetValue(key, out var existing) || !valueComparer.Equals(existing, values[i]))
                return false;
        }

        return seen.Count == Count;
    }
}
