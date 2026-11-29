using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Scriptable Objects/Dialogue_ScriptableObject")]
public class Dialogue_ScriptableObject : ScriptableObject
{
    public string dialogueName;

    [TextAreaAttribute(1, 5)]
    public string textBody;
}
