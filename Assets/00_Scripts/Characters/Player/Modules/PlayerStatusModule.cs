using UnityEngine;

namespace TopviewMH.Player
{
    public class PlayerStatusModule
    {
        #region Public, Serialized Fields

        #endregion

        public const float ABSOLUTE_MAX_HEALTH = 150f;

        public const float ABSOLUTE_MAX_STAMINA = 150f;

        #region Private Fields

        private PlayerManager playerManager = null;

        // 체력
        private float currentHealth = 100f;
        private float maxHealth = 100f;

        // 스태미너
        private float currentStamina = 100f;
        private float maxStamina = 100f;

        // 이동 속도
        private float moveSpeed = 5f;

        #endregion

        #region Properties

        public float CurrentHealth
        {
            get { return currentHealth; }
        }

        public float MaxHealth
        {
            get { return maxHealth; }
        }

        public float CurrentStamina
        {
            get { return currentStamina; }
        }

        public float MaxStamina
        {
            get { return maxStamina; }
        }

        public float MoveSpeed
        {
            get { return moveSpeed; }
        }

        #endregion

        #region Public Methods

        public void InitManager(PlayerManager _manager)
        {
            playerManager = _manager;

            
        }
        
        public void InitValues()
        {
            if (playerManager == null || playerManager.DataModule.PlayerDefaultData == null)
            {
                Debug.LogError("PlayerStatusModule: PlayerManager or PlayerDefaultData is null. Cannot initialize values.");
                return;
            }
            
            maxHealth = playerManager.DataModule.PlayerDefaultData.maxHealth;
            maxStamina = playerManager.DataModule.PlayerDefaultData.maxStamina;
            moveSpeed = playerManager.DataModule.PlayerDefaultData.moveSpeed;

            currentHealth = maxHealth;
            currentStamina = maxStamina;
        }

        #endregion

        #region Private Methods

        #endregion

        #region Unity Callbacks

        #endregion
    }

}