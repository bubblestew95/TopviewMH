using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class PlayerManager : MonoBehaviour
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    // 플레이어 데이터 로드용 핸들
    private AsyncOperationHandle<SO_PlayerData> playerDataHandle;

    // 플레이어 기본 데이터
    private SO_PlayerData playerDefaultData = null;

    #endregion

    #region Properties
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods

    private async void LoadPlayerData()
    {
        playerDataHandle = Addressables.LoadAssetAsync<SO_PlayerData>("PlayerDefaultData");

        await playerDataHandle.Task;

        if (playerDataHandle.Status == AsyncOperationStatus.Succeeded)
        {
            playerDefaultData = playerDataHandle.Result;

            Debug.Log($"Player Health: {playerDefaultData.maxHealth}");
        }
        else
        {
            Debug.LogError("Failed to load PlayerDefaultData");
        }
    }

    #endregion

    #region Unity Callbacks

    private void Awake()
    {
    }

    private void Start()
    {
        LoadPlayerData();
    }
    #endregion
}
