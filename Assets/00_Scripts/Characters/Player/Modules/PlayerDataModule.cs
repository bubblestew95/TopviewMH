using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TopviewMH.Player
{
    public class PlayerDataModule
    {
        #region Public, Serialized Fields

        /// <summary>
        /// 플레이어 데이터가 로드되었을 때 호출되는 이벤트
        /// </summary>
        public Action OnPlayerDefaultDataLoaded;

        /// <summary>
        /// 플레이어 상태 데이터가 로드되었을 때 호출되는 이벤트
        /// </summary>
        public Action OnPlayerStateDataLoaded;

        #endregion

        #region Private Fields

        /// <summary>
        /// 플레이어 데이터 로드용 핸들
        /// </summary>
        private AsyncOperationHandle<SO_PlayerDefaultData> playerDataHandle;

        /// <summary>
        /// 플레이어 기본 데이터
        /// </summary>
        private SO_PlayerDefaultData playerDefaultData = null;

        private PlayerManager playerManager = null;
        
        #endregion

        #region Properties

        public SO_PlayerDefaultData PlayerDefaultData
        {
            get { return playerDefaultData; }
        }

        #endregion

        #region Public Methods

        public void Init(PlayerManager _manager)
        {
            playerManager = _manager;
            LoadPlayerData();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 플레이어 데이터를 비동기적으로 로드하는 메서드
        /// </summary>
        /// <returns></returns>
        private async void LoadPlayerData()
        {
            playerDataHandle = Addressables.LoadAssetAsync<SO_PlayerDefaultData>("PlayerDefaultData");

            await playerDataHandle.Task;

            if (playerDataHandle.Status == AsyncOperationStatus.Succeeded)
            {
                playerDefaultData = playerDataHandle.Result;

                OnPlayerDefaultDataLoaded?.Invoke();
                
                Debug.Log($"Player Default Data Loaded: Max Health = {playerDefaultData.maxHealth}");
            }
            else
            {
                Debug.LogError("Failed to load PlayerDefaultData");
            }

            Addressables.Release(playerDataHandle);
        }

        #endregion
    }

}
