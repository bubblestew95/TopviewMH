# Unity Input System을 이용한 입력 버퍼 구현

이 문서는 Unity의 새로운 Input System을 사용하여 입력 버퍼(Input Buffer)를 구현하는 방법을 설명합니다. 입력 버퍼는 격투 게임이나 액션 게임에서 콤보 입력을 처리하는 데 유용합니다.

## 1. InputBuffer.cs (입력 버퍼 관리 클래스)

이 스크립트는 입력된 액션들을 시간과 함께 저장하고, 특정 시간 범위 내에서 입력 시퀀스를 확인할 수 있도록 돕습니다. 이 클래스는 `MonoBehaviour`를 상속하지 않는 순수 C# 클래스입니다.

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace TopviewMH.Characters.Player
{
    public class InputBuffer
    {
        private struct BufferedInput
        {
            public string ActionName;
            public float Timestamp;

            public BufferedInput(string actionName, float timestamp)
            {
                ActionName = actionName;
                Timestamp = timestamp;
            }
        }

        private Queue<BufferedInput> _buffer = new Queue<BufferedInput>();
        private float _bufferDuration; // 버퍼에 입력이 유지되는 시간

        public InputBuffer(float bufferDuration)
        {
            _bufferDuration = bufferDuration;
        }

        /// <summary>
        /// 버퍼에 새로운 입력을 추가합니다.
        /// </summary>
        /// <param name="actionName">입력된 액션의 이름입니다.</param>
        public void AddInput(string actionName)
        {
            _buffer.Enqueue(new BufferedInput(actionName, Time.time));
            CleanBuffer(); // 오래된 입력 제거
        }

        /// <summary>
        /// 버퍼에 특정 입력 시퀀스가 존재하는지 확인합니다.
        /// </summary>
        /// <param name="sequence">확인할 액션 이름 시퀀스입니다.</param>
        /// <returns>시퀀스가 존재하면 true, 그렇지 않으면 false를 반환합니다.</returns>
        public bool CheckSequence(params string[] sequence)
        {
            CleanBuffer(); // 오래된 입력 제거

            if (_buffer.Count < sequence.Length)
            {
                return false; // 버퍼에 시퀀스 길이만큼의 입력이 없으면 false
            }

            // 큐를 배열로 변환하여 인덱싱을 쉽게 합니다.
            BufferedInput[] currentInputs = _buffer.ToArray();

            // 버퍼의 끝 부분이 시퀀스와 일치하는지 확인합니다.
            if (currentInputs.Length >= sequence.Length)
            {
                for (int i = 0; i < sequence.Length; i++)
                {
                    // 시퀀스의 i번째 요소와 버퍼의 해당 위치 요소가 다르면 false
                    if (currentInputs[currentInputs.Length - sequence.Length + i].ActionName != sequence[i])
                    {
                        return false;
                    }
                }
                return true; // 모든 요소가 일치하면 true
            }
            return false;
        }

        /// <summary>
        /// 버퍼의 모든 입력을 지웁니다.
        /// </summary>
        public void ClearBuffer()
        {
            _buffer.Clear();
        }

        /// <summary>
        /// _bufferDuration보다 오래된 입력을 버퍼에서 제거합니다.
        /// </summary>
        private void CleanBuffer()
        {
            while (_buffer.Count > 0 && Time.time - _buffer.Peek().Timestamp > _bufferDuration)
            {
                _buffer.Dequeue();
            }
        }
    }
}
```

## 2. PlayerInputHandler.cs (입력 처리 및 버퍼 사용 예시)

이 스크립트는 Unity의 Input System을 사용하여 플레이어 입력을 감지하고, 위에서 정의한 `InputBuffer`에 입력을 추가하는 방법을 보여줍니다.

```csharp
using UnityEngine;
using UnityEngine.InputSystem; // Input System 사용을 위해 필요
using TopviewMH.Characters.Player; // InputBuffer 사용을 위해 필요

namespace TopviewMH.Characters.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private float _inputBufferDuration = 0.5f; // 입력 버퍼 유지 시간 (초)
        private InputBuffer _inputBuffer;
        private InputSystem_Actions _inputActions; // Input Action Asset 참조

        private void Awake()
        {
            _inputBuffer = new InputBuffer(_inputBufferDuration);
            _inputActions = new InputSystem_Actions(); // Input Action Asset 인스턴스 생성

            // Input Action Asset의 각 액션에 대한 콜백 등록
            _inputActions.Player.Attack.performed += ctx => OnAttack(ctx);
            _inputActions.Player.Skill1.performed += ctx => OnSkill1(ctx);
            _inputActions.Player.Skill2.performed += ctx => OnSkill2(ctx);
            // 필요한 다른 액션들도 여기에 등록합니다.
        }

        private void OnEnable()
        {
            _inputActions.Enable(); // Input Action Asset 활성화
        }

        private void OnDisable()
        {
            _inputActions.Disable(); // Input Action Asset 비활성화
        }

        private void Update()
        {
            // 예시: 특정 콤보 시퀀스 확인
            if (_inputBuffer.CheckSequence("Attack", "Attack", "Skill1"))
            {
                Debug.Log("콤보: 공격 -> 공격 -> 스킬1 발동!");
                // 콤보가 성공했으므로 버퍼를 비워 다음 콤보를 준비합니다.
                _inputBuffer.ClearBuffer();
                // 여기에 콤보 발동 로직을 추가합니다.
            }
            else if (_inputBuffer.CheckSequence("Skill1", "Skill2"))
            {
                Debug.Log("콤보: 스킬1 -> 스킬2 발동!");
                _inputBuffer.ClearBuffer();
            }
            // 다른 콤보 시퀀스들을 여기에 추가할 수 있습니다.
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            _inputBuffer.AddInput("Attack"); // "Attack" 액션이 수행되면 버퍼에 추가
            Debug.Log("Attack 입력됨");
        }

        private void OnSkill1(InputAction.CallbackContext context)
        {
            _inputBuffer.AddInput("Skill1"); // "Skill1" 액션이 수행되면 버퍼에 추가
            Debug.Log("Skill1 입력됨");
        }

        private void OnSkill2(InputAction.CallbackContext context)
        {
            _inputBuffer.AddInput("Skill2"); // "Skill2" 액션이 수행되면 버퍼에 추가
            Debug.Log("Skill2 입력됨");
        }
    }
}
```

## 3. 사용 방법

1.  **Input Action Asset 설정**:
    *   `Assets/InputSystem_Actions.inputactions` 파일을 엽니다.
    *   `Player` Action Map에 `Attack`, `Skill1`, `Skill2` 등의 액션이 정의되어 있는지 확인하고, 없다면 추가합니다.
    *   각 액션에 적절한 바인딩(키보드, 마우스, 게임패드 등)을 설정합니다.

2.  **스크립트 생성**:
    *   위의 코드들을 프로젝트의 적절한 경로(예: `Assets/00_Scripts/Characters/Player/`)에 각각 `InputBuffer.cs`와 `PlayerInputHandler.cs`로 저장합니다.

3.  **GameObject에 추가**:
    *   씬(Scene)에 플레이어 역할을 하는 GameObject를 생성하거나 선택합니다.
    *   `PlayerInputHandler.cs` 스크립트를 해당 GameObject에 컴포넌트로 추가합니다.
    *   인스펙터(Inspector)에서 `Input Buffer Duration` 값을 조절하여 입력이 버퍼에 유지되는 시간을 설정할 수 있습니다.

4.  **테스트**:
    *   게임을 실행하고 설정한 키를 순서대로 눌러봅니다.
    *   Unity 콘솔 창에 `Debug.Log` 메시지가 출력되어 입력이 버퍼에 추가되고 콤보 시퀀스가 감지되는 것을 확인할 수 있습니다.
