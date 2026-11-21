using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Dropdown Options")]
public class DropdownOptions : ScriptableObject
{
    public List<string> options = new List<string>();
}