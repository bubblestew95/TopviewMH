using UnityEngine;

using EnumTypes;

[CreateAssetMenu(fileName = "PlayerAttackState", menuName = "Scriptable Objects/States/Player/AttackState")]
public class PlayerAttackState : StateBase<PlayerStateType>
{
    private PlayerManager _playerManager = null;

    public override void OnEnterState()
    {
        base.OnEnterState();

        _playerManager = stateMachine.OwnerObject.GetComponent<PlayerManager>();
        _playerManager.AnimationModule.PlayAttackAnimation();
    }
}
