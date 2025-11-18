using System.Collections.Generic;
using UnityEngine;

using TopviewMH.Utility.StateMachine;

namespace TopviewMH.Player
{
    public enum PlayerStateType
    {
        None = 0,
        Idle,
        Move,
        Attack,
        Action,
        Damaged,
        Dead
    }

    public class PlayerManager : MonoBehaviour
    {
        #region Public, Serialized Fields

        #endregion

        #region Private Fields

        // 모듈
        private PlayerDataModule playerDataModule = null;

        private PlayerStatusModule playerStatusModule = null;

        private PlayerMovementModule playerMovementModule = null;

        private StateMachineBase<PlayerStateType> playerStateMachine = null;

        private PlayerAnimModule playerAnimModule = null;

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

        public StateMachineBase<PlayerStateType> StateMachine
        {
            get { return playerStateMachine; }
        }

        public PlayerAnimModule AnimationModule
        {
            get { return playerAnimModule; }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 플레이어 이동 시 필요한 각 메서드들을 일괄적으로 호출하는 메서드.
        /// </summary>
        public void HandleMovement()
        {
            // 플레이어 이동
            MovementModule.MovePlayer();
            // 플레이어 애니메이션 이동 속도 파라미터 설정
            AnimationModule.SetMoveSpeed(MovementModule.MoveDirection.magnitude);
            // 플레이어 이동 방향 바라보기
            MovementModule.LookAt(MovementModule.MoveDirection);
        }

        public void HandleAttack()
        {
            // 공격 애니메이션 재생
            StateMachine.ChangeState(PlayerStateType.Attack);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 각종 모듈을 동적 할당하고 초기화하는 메서드
        /// </summary>
        private void InitializeModules()
        {
            // 데이터 모듈 초기화
            playerDataModule = new PlayerDataModule();
            playerDataModule.Init(this);

            // 스탯 모듈 초기화
            playerStatusModule = new PlayerStatusModule();
            playerStatusModule.InitManager(this);

            // 이동 모듈 초기화
            playerMovementModule = new PlayerMovementModule();
            playerMovementModule.Init(this);

            // 애니메이션 모듈 초기화
            playerAnimModule = new PlayerAnimModule();
            playerAnimModule.Init(this);

            // 상태 머신 초기화
            playerStateMachine = new StateMachineBase<PlayerStateType>();
            playerStateMachine.OwnerObject = this.gameObject;

            // 플레이어 기본 데이터 로드 완료 이벤트에 필요한 모듈들의 초기화 메서드 등록.
            playerDataModule.OnPlayerDefaultDataLoaded += playerStatusModule.InitValues;
            playerDataModule.OnPlayerDefaultDataLoaded += InitializeStates;
        }

        private void InitializeComponents()
        {

        }

        /// <summary>
        /// 플레이어의 상태를 데이터 모듈에서 불러와 상태 머신에 등록하는 메서드
        /// </summary>
        private void InitializeStates()
        {
            foreach (var state in playerDataModule.PlayerDefaultData.playerStates)
            {
                playerStateMachine.AddState(state.stateType, state.stateInstance);
            }

            // 초기 상태를 Idle 상태로 설정
            playerStateMachine.ChangeState(PlayerStateType.Idle);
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

                    playerMovementModule.MoveDirection = moveDir;
                };
            }

            // 공격 입력 이벤트 바인딩
            {
                playerInputController.onAttackAction += () =>
                {
                    Debug.Log($"Attack Input Received");

                    HandleAttack();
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

        private void Update()
        {
            // 상태 머신 업데이트 루틴 수행.
            playerStateMachine.UpdateState();
        }

        private void FixedUpdate()
        {
            // 상태 머신의 고정 업데이트 루틴 수행.
            playerStateMachine.FixedUpdateState();
        }

        #endregion
    }
}

