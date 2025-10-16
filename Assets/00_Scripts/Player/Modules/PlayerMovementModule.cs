using UnityEngine;

public class PlayerMovementModule
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    PlayerManager playerManager = null;

    #endregion

    #region Properties

    #endregion

    #region Public Methods

    public void Init(PlayerManager _manager)
    {
        playerManager = _manager;
    }

    #endregion

    #region Private Methods

    #endregion
}
