using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class SO_PlayerData : ScriptableObject
{
    #region Public, Serialized Fields

    [Header("Player Stats")]

    public float maxHealth = 100f;
    public float maxStamina = 100f;
    public float moveSpeed = 5f;

    #endregion
}
