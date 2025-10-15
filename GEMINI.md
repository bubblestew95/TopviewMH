# MercRoguelike 프로젝트

이 문서는 Unity 게임 개발 프로젝트에서 Gemini cli를 효과적으로 활용하기 위한 지침을 담고 있습니다.

## 1. 기본 원칙

### **역할 명확화**
    Gemini는 **보조 개발자(Assistant Developer)** 역할을 수행합니다. 최종 코드의 품질과 적용 여부는 항상 **인간 개발자(Human Developer)**가 검토하고 결정해야 합니다.
### **보안 주의**
    프로젝트의 민감한 정보(API 키, 개인 데이터 등)는 절대로 Gemini CLI에 직접 입력하지 않습니다.
### **목표 설정**
    Gemini를 사용하여 **생산성을 높이고**, **창의적인 아이디어를 탐색**하며, **반복적인 작업을 자동화**하는 것을 목표로 합니다.

## 2. 스크립트 폴더 구조

이 프로젝트는 아래의 규칙에 따라 스크립트 폴더를 관리합니다.

### `스크립트 폴더 링크`
*   **역할**: 해당 폴더 내의 스크립트의 역할
*   **키워드**: 스크립트 클래스 이름에 들어갈 키워드
*   **예시**: 이름 예시

### `Assets/00_Scripts/Prototyping`
*   **역할**: 프로토 타이핑 시 간단한 기능들을 빠르게 구현하는 스크립트.
*   **키워드**: `PT_`
*   **예시**: `PT_PlayerMove.cs`

### `Assets/00_Scripts/Core`
*   **역할**: 게임의 핵심 로직, 관리자(Manager) 클래스, 싱글톤 등 프로젝트 전반에 영향을 미치는 스크립트.
*   **키워드**: `Manager`, `Core`, `System`, `Service`, `Singleton`, `Game`
*   **예시**: `GameManager.cs`, `AudioManager.cs`, `SceneLoader.cs`

### `Assets/00_Scripts/Player`
*   **역할**: 플레이어 캐릭터의 조작, 상태, 인벤토리 등 플레이어와 직접적으로 관련된 모든 스크립트.
*   **키워드**: `Player`, `Character`, `Controller`, `Input`, `Movement`
*   **예시**: `PlayerController.cs`, `PlayerHealth.cs`, `PlayerAttack.cs`

### `Assets/00_Scripts/Enemy`
*   **역할**: 적 캐릭터의 AI, 행동 패턴, 상태 등 모든 적 관련 스크립트.
*   **키워드**: `Enemy`, `Monster`, `AI`, `Boss`
*   **예시**: `EnemyAI.cs`, `SlimeController.cs`, `BossPattern.cs`

### `Assets/00_Scripts/UI`
*   **역할**: UI 요소(버튼, 슬라이더, 텍스트 등)의 동작, 상호작용, 데이터 표시를 담당하는 스크립트.
*   **키워드**: `UI`, `Button`, `Menu`, `HUD`, `Panel`, `Window`
*   **예시**: `MainMenu.cs`, `HealthBarUI.cs`, `SettingsWindow.cs`

### `Assets/00_Scripts/Utils`
*   **역할**: 특정 기능에 종속되지 않고 여러 곳에서 사용될 수 있는 유틸리티, 헬퍼, 확장 메소드 등.
*   **키워드**: `Util`, `Helper`, `Extension`, `Common`
*   **예시**: `TransformExtensions.cs`, `JsonHelper.cs`

## 3. 프로젝트 환경
*   **Unity Version**: `6000.2.7f2`