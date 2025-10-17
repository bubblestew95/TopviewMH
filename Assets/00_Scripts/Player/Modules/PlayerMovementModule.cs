using UnityEngine;

public class PlayerMovementModule
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    private PlayerManager playerManager = null;

    private CharacterController characterController = null;

    #endregion

    #region Properties

    #endregion

    #region Public Methods

    public void Init(PlayerManager _manager)
    {
        playerManager = _manager;
        characterController = playerManager.GetComponent<CharacterController>();
    }

    public void MoveToDirection(Vector2 _direction)
    {
        if (playerManager == null)
            return;

        Vector3 moveDirection = new Vector3(_direction.x, 0f, _direction.y).normalized;
        characterController.Move(moveDirection * playerManager.StatusModule.MoveSpeed * Time.deltaTime);
    }

    #endregion

    #region Private Methods



    #endregion
}
