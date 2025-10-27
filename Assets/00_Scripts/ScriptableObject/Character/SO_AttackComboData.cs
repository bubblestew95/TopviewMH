using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "SO_AttackComboData", menuName = "Scriptable Objects/Attack Combo Data")]
public class SO_AttackComboData : ScriptableObject
{
    /// <summary>
    /// 다음 콤보 정보 구조체
    /// </summary>
    [System.Serializable]
    public struct NextCombo
    {
        /// <summary>
        /// 다음 콤보에 필요한 입력
        /// </summary>
        public InputAction.CallbackContext input;
        /// <summary>
        /// 다음 콤보 데이터
        /// </summary>
        public SO_AttackComboData nextComboData;
    }

    #region Public, Serialized Fields

    /// <summary>
    /// 애니메이션 이름
    /// </summary>
    public AnimationClip attackAnimation = null;

    /// <summary>
    /// 다음 콤보 입력 가능 시작 시간
    /// </summary>
    public float comboStartTime = 0.2f;

    /// <summary>
    /// 다음 콤보 입력 가능 종료 시간
    /// </summary>
    public float comboEndTime = 0.5f;

    /// <summary>
    /// 다음 콤보 정보 리스트
    /// </summary>
    public List<NextCombo> nextCombos = null;

    #endregion
}
