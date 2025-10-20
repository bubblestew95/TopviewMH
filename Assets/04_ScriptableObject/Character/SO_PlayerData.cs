using System.Collections.Generic;

using UnityEngine;

using EnumTypes;

[CreateAssetMenu(fileName = "SO_PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class SO_PlayerData : ScriptableObject
{
    [System.Serializable]
    public struct PlayerStateEntry
    {
        public PlayerStateType stateType;

        public StateBase<PlayerStateType> stateInstance;
    }

    #region Public, Serialized Fields

    [Header("Player Stats")]

    public float maxHealth = 100f;
    public float maxStamina = 100f;
    public float moveSpeed = 5f;

    [Header("Player States")]
    public List<PlayerStateEntry> playerStates = null;

    #endregion
}
