using UnityEngine;

using TopviewMH.Utility.StateMachine;

namespace TopviewMH.Player
{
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
            
        }

        public override void OnFixedUpdateState()
        {
            _playerManager.HandleMovement();
        }

        #endregion

        #region Private Methods

        #endregion
    }
}

