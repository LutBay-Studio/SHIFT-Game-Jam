using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUserDatabase", menuName = "Data/Profile/User Database")]
public class UserDatabase : ScriptableObject
{
    [SerializeField] private List<UserInfo> users = new List<UserInfo>();

    public List<UserInfo> Users => users;
}
