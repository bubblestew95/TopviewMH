using UnityEngine;

namespace TopviewMH.Player
{
    /// <summary>
    /// 플레이어의 전투 관련 기능을 담당하는 모듈.
    /// </summary>
    public class PlayerCombatModule : MonoBehaviour
    {
        #region Public, Serialized Fields

        #endregion

        #region Private Fields

        private PlayerManager _playerManager = null;

        #endregion

        #region Properties

        #endregion

        #region Public Methods

        public void Init(PlayerManager _manager)
        {
            _playerManager = _manager;
        }

        #endregion

        #region Private Methods

        #endregion
    }
}

