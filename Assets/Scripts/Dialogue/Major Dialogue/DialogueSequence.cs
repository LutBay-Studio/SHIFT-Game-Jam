using System.Collections.Generic;

/// <summary>A named group of dialogue lines, looked up by key.</summary>
[System.Serializable]
public class DialogueSequence
{
    public string key;
    public List<Dialogue_ScriptableObject> dialogues = new List<Dialogue_ScriptableObject>();
    public string finishKey;
}
