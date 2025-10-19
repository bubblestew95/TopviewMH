using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using EnumTypes;

/// <summary>
/// 상태 머신의 기본 클래스
/// </summary>
/// <typeparam name="T">어떤 대상의 상태인지 지정하는 열거형</typeparam>
public class StateMachineBase<T> where T : System.Enum
{
    private StateBase currentState = null;

    private Dictionary<T, StateBase> stateMap = new Dictionary<T, StateBase>();

    public StateBase CurrentState
    {
        get { return currentState; }
    }

    public StateBase GetState(T _stateType)
    {
        if (stateMap.TryGetValue(_stateType, out StateBase state))
        {
            return state;
        }

        return null;
    }

    public void AddState(T _stateType, StateBase _state)
    {
        stateMap.TryAdd(_stateType, _state);
    }

    public void DeleteState(T _stateType)
    {
        stateMap.Remove(_stateType);
    }

    /// <summary>
    /// 상태 머신의 상태를 변화시킨다.
    /// </summary>
    /// <param name="_stateType">변화하고자 하는 상태 타입</param>
    public void ChangeState(T _stateType)
    {
        StateBase nextState = GetState(_stateType);

        if(nextState == null)
        {
            Debug.LogWarning($"StateMachineBase: ChangeState - 상태 타입 {_stateType}에 해당하는 상태가 존재하지 않습니다.");
            return;
        }

        // 만약 바꾸려는 상태가 현재 상태와 동일한 상태라면 아무 행동도 안 하고 리턴.
        if (nextState == CurrentState)
            return;

        // 먼저 현재 상태를 종료함.
        if (CurrentState != null)
            currentState.OnExitState();

        // 다음 상태로 전환.
        if (nextState != null)
        {
            currentState = nextState;
            currentState.OnEnterState();
        }
    }

    public void UpdateState()
    {
        if (currentState != null)
            currentState.OnUpdateState();
    }
}
