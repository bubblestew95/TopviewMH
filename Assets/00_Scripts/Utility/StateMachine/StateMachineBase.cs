using System.Collections.Generic;

using UnityEngine;

namespace TopviewMH.Utility.StateMachine
{
    /// <summary>
    /// 상태 머신의 기본 클래스
    /// </summary>
    /// <typeparam name="T">어떤 대상의 상태인지 지정하는 열거형</typeparam>
    public class StateMachineBase<T> where T : System.Enum
    {
        #region Private Fields

        /// <summary>
        /// 현재 상태
        /// </summary>
        private StateBase<T> _currentState = null;

        /// <summary>
        /// 현재 상태의 타입
        /// </summary>
        private T _currentStateType;

        private GameObject _ownerObject = null;

        /// <summary>
        /// 상태 타입과 상태 인스턴스의 매핑 딕셔너리
        /// </summary>
        /// <returns></returns>
        private Dictionary<T, StateBase<T>> _stateMap = new Dictionary<T, StateBase<T>>();

        #endregion

        #region Properties

        /// <summary>
        /// 현재 상태
        /// </summary>
        /// <value></value>
        public StateBase<T> CurrentState
        {
            get { return _currentState; }
        }

        /// <summary>
        /// 현재 상태 타입
        /// </summary>
        /// <value></value>
        public T CurrentStateType
        {
            get { return _currentStateType; }
        }

        public GameObject OwnerObject
        {
            get { return _ownerObject; }
            set { _ownerObject = value; }
        }

        #endregion

        #region Public Methods
        
        /// <summary>
        /// 상태 타입에 해당하는 상태 인스턴스를 상태 맵에서 검색한 후 가져온다.
        /// 만약 해당 타입의 상태가 존재하지 않는다면 null을 반환한다.
        /// </summary>
        /// <param name="_stateType">가져오고자 하는 상태 인스턴스의 타입</param>
        /// <returns></returns>
        public StateBase<T> GetState(T _stateType)
        {
            if (_stateMap.TryGetValue(_stateType, out StateBase<T> state))
            {
                return state;
            }

            return null;
        }

        /// <summary>
        /// 상태 맵에 상태 타입 - 상태 인스턴스 를 추가한다.
        /// </summary>
        /// <param name="_stateType">추가하고자 하는 상태의 타입</param>
        /// <param name="_state">추가하고자 하는 상태</param>
        public void AddState(T _stateType, StateBase<T> _state)
        {
            if(_stateMap.TryAdd(_stateType, _state))
            {
                _state.StateMachine = this;
            }
        }

        /// <summary>
        /// 상태 맵에서 특정 상태 타입에 해당하는 상태를 삭제한다.
        /// </summary>
        /// <param name="_stateType">삭제하고자 하는 상태의 타입</param>
        public void DeleteState(T _stateType)
        {
            _stateMap.Remove(_stateType);
        }

        /// <summary>
        /// 상태 머신의 현재 상태를 변화시킨다.
        /// </summary>
        /// <param name="_stateType">변화하고자 하는 상태 타입</param>
        public void ChangeState(T _stateType)
        {
            StateBase<T> nextState = GetState(_stateType);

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
                _currentState.OnExitState();

            // 다음 상태로 전환.
            if (nextState != null)
            {
                _currentState = nextState;
                _currentStateType = _stateType;
                _currentState.OnEnterState();
            }
        }

        /// <summary>
        /// 현재 상태의 업데이트 루틴을 수행한다.
        /// </summary>
        public void UpdateState()
        {
            if (_currentState != null)
                _currentState.OnUpdateState();
        }

        public void FixedUpdateState()
        {
            if (_currentState != null)
                _currentState.OnFixedUpdateState();
        }

        #endregion
    }
}