using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    #region Public, Serialized Fields

    #endregion

    #region Private Fields

    /// <summary>
    /// 플레이어의 데이터를 관리하는 모듈
    /// </summary>
    private PlayerDataModule playerDataModule = null;

    private PlayerStatusModule playerStatusModule = null;

    #endregion

    #region Properties

    public PlayerDataModule DataModule
    {
        get { return DataModule; }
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
        playerStatusModule.Init(this);
    }

    private void InitializeComponents()
    {
        
    }

    /// <summary>
    /// 플레이어의 입력 이벤트를 바인딩하는 메서드
    /// </summary>
    private void InitializeInputActions()
    {
        PlayerInputController inputController = GetComponent<PlayerInputController>();

        if (inputController == null)
        {
            Debug.LogError($"PlayerInputController is Null");
            return;
        }

        inputController.onMoveAction += (moveDir) =>
        {
            Debug.Log($"Move Dir : {moveDir}");
        };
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
