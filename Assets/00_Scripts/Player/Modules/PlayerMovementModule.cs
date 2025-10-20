using UnityEngine;

public class PlayerMovementModule
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    private PlayerManager _playerManager = null;

    private CharacterController _characterController = null;

    private Vector3 _moveDirection = Vector3.zero;

    #endregion

    #region Properties

    public Vector3 MoveDirection
    {
        get { return _moveDirection; }
        set
        {
            _moveDirection.x = value.x;
            _moveDirection.z = value.y;
        }
    }

    #endregion

    #region Public Methods

    public void Init(PlayerManager _manager)
    {
        _playerManager = _manager;
        _characterController = _playerManager.GetComponent<CharacterController>();
    }

    public void MovePlayer()
    {
        Vector3 movement = _moveDirection * _playerManager.DataModule.PlayerDefaultData.moveSpeed * Time.deltaTime;
        _characterController.Move(movement);
    }

    #endregion

    #region Private Methods



    #endregion
}
