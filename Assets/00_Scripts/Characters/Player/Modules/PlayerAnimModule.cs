using UnityEngine;

namespace TopviewMH.Player
{
    public class PlayerAnimModule
    {
        #region Public, Serialized Fields

        #endregion

        #region Private Fields

        // 플레이어 컴포넌트 참조.
        /// <summary>
        /// 플레이어 애니메이터 컴포넌트.
        /// </summary>
        private Animator _playerAnimator = null;
        /// <summary>
        /// 플레이어 매니저 참조.
        /// </summary>
        private PlayerManager _playerManager = null;

        // 애니메이터 파라미터 해시.
        /// <summary>
        /// 이동 속도 파라미터 해시.
        /// </summary>
        private int _hashMoveSpeed = 0;

        /// <summary>
        /// 공격 파라미터 해시.
        /// </summary>
        private int _hashAttack = 0;
        #endregion

        #region Properties

        #endregion

        #region Public Methods

        public void Init(PlayerManager manager)
        {
            _playerManager = manager;
            _playerAnimator = manager.GetComponent<Animator>();

            if(_playerAnimator == null)
            {
                _playerAnimator = manager.GetComponentInChildren<Animator>();
            }

            CahceAnimatorParameters();
        }

        /// <summary>
        /// 애니메이터의 이동 속도 파라미터를 설정하는 메서드.
        /// </summary>
        /// <param name="speed">이동 속도</param>
        public void SetMoveSpeed(float speed)
        {
            _playerAnimator.SetFloat(_hashMoveSpeed, speed);
        }

        /// <summary>
        /// 공격 애니메이션을 재생하는 메서드.
        /// </summary>
        public void PlayAttackAnimation()
        {
            _playerAnimator.SetTrigger(_hashAttack);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 애니메이터 파라미터를 캐싱하는 메서드.
        /// </summary>
        private void CahceAnimatorParameters()
        {
            _hashMoveSpeed = Animator.StringToHash("MoveSpeed");
            _hashAttack = Animator.StringToHash("Attack");
        }

        #endregion

        #region Unity Callbacks

        #endregion
    }

}
