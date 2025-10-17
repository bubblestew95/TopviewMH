using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    // 모듈
    private PlayerDataModule playerDataModule = null;

    private PlayerStatusModule playerStatusModule = null;

    private PlayerMovementModule playerMovementModule = null;

    // 컴포넌트
    private PlayerInputController playerInputController = null;

    #endregion

    #region Properties

    public PlayerDataModule DataModule
    {
        get { return playerDataModule; }
    }

    public PlayerStatusModule StatusModule
    {
        get { return playerStatusModule; }
    }

    public PlayerMovementModule MovementModule
    {
        get { return playerMovementModule; }
    }

    #endregion

    #region Public Methods

    #endregion

    #region Private Methods

    /// <summary>
    /// 각종 모듈을 동적 할당하고 초기화하는 메서드
    /// </summary>
    private void InitializeModules()
    {
        playerDataModule = new PlayerDataModule();
        playerDataModule.Init(this);

        playerStatusModule = new PlayerStatusModule();
        playerStatusModule.InitManager(this);

        playerMovementModule = new PlayerMovementModule();
        playerMovementModule.Init(this);

        playerDataModule.OnPlayerDataLoaded += playerStatusModule.InitValues;
    }

    private void InitializeComponents()
    {
        
    }

    /// <summary>
    /// 플레이어의 입력 이벤트를 바인딩하는 메서드
    /// </summary>
    private void InitializeInputActions()
    {
        playerInputController = GetComponent<PlayerInputController>();
        
        if (playerInputController == null)
        {
            Debug.LogError($"PlayerInputController is Null");
            return;
        }

        // 이동 입력 이벤트 바인딩
        {
            playerInputController.onMoveAction += (moveDir) =>
            {
                Debug.Log($"Move Dir : {moveDir}");
                
                playerMovementModule.MoveToDirection(moveDir);
            };
        }

    }

    #endregion

    #region Unity Callbacks

    private void Awake()
    {
        InitializeModules();
    }

    private void Start()
    {
        InitializeInputActions();
    }

    #endregion
}
