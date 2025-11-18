using System;
using UnityEngine;
using UnityEngine.InputSystem;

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
        #endregion

        #region Private Fields

        private PlayerInput _playerInput = null;

        #endregion

        #region Properties

        #endregion

        #region Public Methods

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

}
