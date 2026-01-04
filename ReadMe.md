# Portfolio: Character Architecture (State Pattern)

이 프로젝트는 제가 게임에서 사용하는 **캐릭터 아키텍처**와 **코딩 스타일**을 보여주기 위해, 실제 프로젝트의 코드를 간소화하여 재구성한 포트폴리오 자료입니다.

## 1. 개요 (Overview)

게임 내의 캐릭터(`Character`)는 다양한 동작(이동, 공격, 피격, 대기 등)을 수행하며, 복잡한 상태 전이를 가집니다. 이를 효율적으로 관리하기 위해 **State Pattern (상태 패턴)**을 사용하고 있습니다.

이 구조의 핵심 목표는 다음과 같습니다:
*   **유지보수성 (Maintainability):** 각 상태 로직을 독립된 클래스로 분리하여 관리.
*   **확장성 (Extensibility):** 새로운 상태 추가 시 기존 코드를 최소한으로 수정.
*   **가독성 (Readability):** 상태 전이와 실행 로직을 명확하게 구분.

## 2. 주요 클래스 설명 (Class Description)

### [SimpleCharacter.cs](./SimpleCharacter.cs)
*   **역할:** 캐릭터의 메인 컨텍스트입니다. 공통 동작(이동, 공격, 상태 변경)을 정의합니다.
*   **기능:** `Init`, `ChangeState`, `Move`, `Attack` 등 캐릭터의 핵심 기능을 조율하고, `ChainUpdate`를 통해 상태 로직을 수행합니다.
*   **특징:** 유니티의 `Awake`, `Start`, `Update`에 의존하지 않고, `Init`과 `ChainUpdate`를 통해 실행 시점을 명시적으로 제어합니다.

### [SimpleCharacterState.cs](./SimpleCharacterState.cs)
*   **역할:** 모든 상태의 추상 기본 클래스입니다.
*   **기능:** 상태들의 공통 인터페이스(`Enter`, `ChainUpdate`, `Exit`)를 정의합니다.
*   **특징:** `ChainUpdate`를 통해 매 프레임 로직을 수행합니다.

### 상태 구현체 (Concrete States)
*   **[SimpleCharacterState_Move.cs](./SimpleCharacterState_Move.cs):** 목적지 이동 및 도착 체크 로직.
*   **[SimpleCharacterState_Attack.cs](./SimpleCharacterState_Attack.cs):** 공격 애니메이션 및 타이밍 제어.

### [SimpleCharacterData.cs](./SimpleCharacterData.cs)
*   **역할:** 캐릭터의 데이터 컨테이너(Stat, Info)입니다.
*   **기능:** 로직과 데이터를 분리하여, 데이터 변경이 로직에 영향을 주지 않도록 설계했습니다.

## 3. 상속과 확장 (Inheritance & Extensibility)

이 아키텍처는 `SimpleCharacter`를 상속받아 다양한 타입의 캐릭터(Hero, Mob, NPC)로 쉽게 확장할 수 있도록 설계되었습니다. 포트폴리오 예시로 `SimpleHero`와 `SimpleMob`을 구현하였습니다.

### [SimpleHero.cs](./SimpleHero.cs) (Player)
*   **역할:** 플레이어가 조작하는 영웅 캐릭터입니다.
*   **확장:**
    *   **입력 처리:** 마우스/키보드 입력을 받아 상태를 변경하는 로직이 추가되었습니다.
    *   **자원 관리:** `MP` 등 영웅만의 고유 스탯과 관련 메서드(`RecoverMp`)를 가집니다.

### [SimpleMob.cs](./SimpleMob.cs) (Monster)
*   **역할:** AI로 동작하는 몬스터입니다.
*   **확장:**
    *   **AI 로직:** `FixedUpdate`에서 타겟을 탐색하고 거리에 따라 추격/공격 상태를 결정하는 AI 패턴이 추가되었습니다.
    *   **상호작용:** `AggroRange` 등의 몬스터 전용 설정을 가집니다.
    *   **메서드 오버라이드:** `PerformAttack`을 재정의하여 몬스터 특유의 연출(사운드 등)을 추가하는 방식을 보여줍니다.

## 4. 코드 구조 (Code Structure)

```csharp
// 메인 루프 예시 (SimpleCharacter.cs)
// Unity Lifecycle 대신 Init, ChainUpdate, Clear를 사용하여 제어권을 확보합니다.

public virtual void Init()
{
    InitStates();
    ChangeState(State.Idle);
}

// 매 프레임 Manager 혹은 외부 스크립트에서 호출
public virtual void ChainUpdate(float deltaTime)
{
    _currentState?.ChainUpdate(this, deltaTime);
}
```

이와 같은 구조를 통해, 기본 동작은 `SimpleCharacter`에서 공유하되, 각 캐릭터 타입별로 필요한 기능을 유연하게 추가/변경할 수 있습니다.
