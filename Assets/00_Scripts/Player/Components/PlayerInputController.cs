using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    #region Public, Serialized Fields

    /// <summary>
    /// 플레이어의 이동 입력이 감지되었을 때 호출되는 이벤트
    /// </summary>
    public Action<Vector3> onMoveAction;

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
