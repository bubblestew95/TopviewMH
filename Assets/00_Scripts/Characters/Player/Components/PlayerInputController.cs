using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

using TopviewMH.Input;

namespace TopviewMH.Player
{
    /// <summary>
    /// 플레이어 입력을 처리하는 컨트롤러 컴포넌트.
    /// </summary>
    public class PlayerInputController : MonoBehaviour
    {
        #region Public, Serialized Fields

        /// <summary>
        /// 플레이어의 이동 입력이 감지되었을 때 호출되는 이벤트
        /// </summary>
        public Action<Vector3> onMoveAction;

        /// <summary>
        /// 플레이어의 공격 입력이 감지되었을 때 호출되는 이벤트
        /// </summary>
        public Action onAttackAction;

        [SerializeField]
        [Tooltip("입력을 버퍼에 유지할 시간")]
        private float bufferTime = 0.2f;

        #endregion

        #region Private Fields

        private PlayerInput _playerInput = null;

        #endregion

        #region Properties

        #endregion

        #region Public Methods
        
        // Input Events

        public void OnMove(InputAction.CallbackContext _context)
        {
            onMoveAction?.Invoke(_context.ReadValue<Vector2>());
        }

        public void OnAttack(InputAction.CallbackContext _context)
        {
            if (_context.performed)
            {
                onAttackAction?.Invoke();
            }
        }

        

        #endregion

        #region Private Methods

        #endregion

        #region Unity Callbacks

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        #endregion
    }

    /// <summary>
    /// 다중 입력을 지원하기 위한 입력 버퍼 클래스.
    /// </summary>
    public class InputBuffer
    {
        private struct BufferedInput
        {
            public EInputTypes InputType;
            public float Timestamp;

            public BufferedInput(EInputTypes inputType, float timestamp)
            {
                InputType = inputType;
                Timestamp = timestamp;
            }
        }

        private Queue<BufferedInput> _buffer = new Queue<BufferedInput>();

        /// <summary>
        /// 버퍼에 입력이 유지되는 시간
        /// </summary>
        private float _bufferDuration;

        public InputBuffer(float bufferDuration)
        {
            _bufferDuration = bufferDuration;
        }

        /// <summary>
        /// 버퍼에 새로운 입력을 추가합니다.
        /// </summary>
        /// <param name="inputType">입력된 액션의 이름입니다.</param>
        public void AddInput(EInputTypes inputType)
        {
            _buffer.Enqueue(new BufferedInput(inputType, Time.time));
            CleanBuffer(); // 오래된 입력 제거
        }

        /// <summary>
        /// 버퍼에 특정 입력 시퀀스가 존재하는지 확인합니다.
        /// </summary>
        /// <param name="sequence">확인할 액션 이름 시퀀스입니다.</param>
        /// <returns>시퀀스가 존재하면 true, 그렇지 않으면 false를 반환합니다.</returns>
        public bool CheckSequence(params EInputTypes[] sequence)
        {
            CleanBuffer(); // 오래된 입력 제거

            if (_buffer.Count < sequence.Length)
            {
                return false; // 버퍼에 시퀀스 길이만큼의 입력이 없으면 false
            }

            // 큐를 배열로 변환하여 인덱싱을 쉽게 합니다.
            BufferedInput[] currentInputs = _buffer.ToArray();

            // 버퍼의 끝 부분이 시퀀스와 일치하는지 확인합니다.
            if (currentInputs.Length >= sequence.Length)
            {
                for (int i = 0; i < sequence.Length; i++)
                {
                    // 시퀀스의 i번째 요소와 버퍼의 해당 위치 요소가 다르면 false
                    if (currentInputs[currentInputs.Length - sequence.Length + i].InputType != sequence[i])
                    {
                        return false;
                    }
                }
                return true; // 모든 요소가 일치하면 true
            }
            return false;
        }

        /// <summary>
        /// 버퍼의 모든 입력을 지웁니다.
        /// </summary>
        public void ClearBuffer()
        {
            _buffer.Clear();
        }

        /// <summary>
        /// bufferDuration보다 오래된 입력을 버퍼에서 제거합니다.
        /// </summary>
        private void CleanBuffer()
        {
            while (_buffer.Count > 0 && Time.time - _buffer.Peek().Timestamp > _bufferDuration)
            {
                _buffer.Dequeue();
            }
        }
    }
}
