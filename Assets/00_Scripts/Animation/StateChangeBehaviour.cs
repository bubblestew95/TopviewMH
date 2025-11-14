using UnityEngine;
using UnityEngine.Animations;

using EnumTypes;

/// <summary>
/// 애니메이터 상태 종료 시 플레이어 상태 머신의 상태를 변경하는 Behaviour
/// </summary>
public class StateChangeBehaviour : StateMachineBehaviour
{
    public PlayerStateType targetStateType = PlayerStateType.None;

    private PlayerManager _playerManager = null;

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);

        _playerManager = animator.GetComponentInParent<PlayerManager>();

        if (_playerManager == null)
        {
            Debug.LogError($"StateChangeBehaviour: PlayerManager component not found in parent of {animator.gameObject.name}");
            return;
        }

        _playerManager.StateMachine.ChangeState(targetStateType);
    }
}
