using System.Collections.Generic;
using UnityEngine;

using TopviewMH.Utility.StateMachine;

namespace TopviewMH.Player
{
    /// <summary>
    /// 플레이어의 기본 데이터를 저장하는 스크립터블 오브젝트.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_PlayerDefaultData", menuName = "Scriptable Objects/PlayerDefaultData")]
    public class SO_PlayerDefaultData : ScriptableObject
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

}
