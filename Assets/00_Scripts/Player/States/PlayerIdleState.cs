using UnityEngine;

using EnumTypes;

[CreateAssetMenu(fileName = "PlayerIdleState", menuName = "Scriptable Objects/States/Player/IdleState")]
public class PlayerIdleState : StateBase<PlayerStateType>
{
    private PlayerManager _playerManager = null;

    #region State Methods

    public override void OnEnterState()
    {
        _playerManager = stateMachine.OwnerObject.GetComponent<PlayerManager>();
    }

    public override void OnExitState()
    {

    }

    public override void OnUpdateState()
    {
        HandleMovement();
    }

    #endregion

    #region Private Methods

    private void HandleMovement()
    {
        if (_playerManager == null)
        {
            Debug.LogError("PlayerManager is null in PlayerIdleState.");
            return;
        }

        _playerManager.MovementModule.MovePlayer();
        _playerManager.AnimationModule.SetMoveSpeed(_playerManager.MovementModule.MoveDirection.magnitude);
        _playerManager.MovementModule.LookAt(_playerManager.MovementModule.MoveDirection);
    }

    #endregion
}
