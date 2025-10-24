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

    public void LookAt(Vector3 lookDirection)
    {
        if (lookDirection.sqrMagnitude > 0.01f)
        {
            Vector3 lookDir = new Vector3(lookDirection.x, 0f, lookDirection.z);
            // Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            _playerManager.transform.rotation = Quaternion.LookRotation(lookDir);
            // _playerManager.transform.rotation = Quaternion.Slerp(_playerManager.transform.rotation, targetRotation, 0.2f);
        }
    }

    #endregion

    #region Private Methods



    #endregion
}
