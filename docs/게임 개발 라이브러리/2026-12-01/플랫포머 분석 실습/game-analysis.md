<!--
  게임 분석 템플릿
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
  - 채운 예시: ../example-tetris/tetris-analysis.md
-->

# 게임 분석: (게임 제목)

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | 슈퍼 마리오 |
| 출시 연도 · 개발 | 202612 |
| 장르 | 플랫포머 |
| 분석한 판 (버전 · 플랫폼) | PC |
| 분석한 사람 | 유동한 |
| 분석 날짜 | 2026-12-01 |

> **한 줄 요약:** (플레이어가 이 게임에서 반복하는 일을 한 문장으로)

---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. (어떤 장면인지 한 줄 설명) · 출처: (직접 캡처 / 가져온 곳)*

<!-- 분석할 요소가 한 화면에 다 보이는 장면을 고릅니다. 장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다. -->

### 1-2. 화면에서 찾은 요소

<!-- 화면에 보이는 것마다 한 줄씩. '바뀌는 값'은 게임이 기억해야 하는 상태입니다. 마지막 열은 2장의 클래스 이름과 맞춥니다. 화면 밖(키 입력 등)도 적어도 됩니다. -->

| 화면 요소 | 하는 일 | 바뀌는 값 (상태) | 맡을 클래스 |
| --- | --- | --- | --- |
| A, D | 이동 | 플레이어의 위치 x | Player |
| Space | 점프 | 플레이어의 위치 y | Player |
| | | | |

### 1-3. 관찰한 규칙

<!-- 직접 플레이하며 확인한 규칙. 코드로 옮길 수 있게 "언제 → 무엇이 → 어떻게"로 씁니다. -->

- 
- 
- 

---

## 2. 클래스 설계

### 2-1. 클래스 다이어그램

![클래스 다이어그램](images/class-diagram.svg)

*그림 2. (게임 제목) 클래스 다이어그램 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 추상 클래스: 이름을 기울여 쓰거나 «abstract», 인터페이스: «interface»
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함 (전체가 부분을 만들고 가진다)
  - 실선 화살표 = 연관 (필드로 가리킨다), 점선 화살표 = 사용 · 생성
-->

### 2-2. 클래스 설명

<!-- 종류: 클래스 / 추상 클래스 / 인터페이스 / 열거형. 상속·구현하면 "(부모 상속)"처럼 함께 씁니다. -->

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| --- | --- | --- | --- | --- |
| `GameManager` | 클래스 | `score`, `stageIndex`, `state` | `LoadStage(index)`, `Update(dt)`, `Draw()`, `ResetGame()` | 전체 게임 진행 상태, 점수, 스테이지 전환을 한곳에서 조율하기 위해 분리했습니다. |
| `Player` | 클래스 | `x`, `y`, `vx`, `vy`, `onGround`, `coyoteTime` (0.10초), `coyoteTimer` | `Update(dt, input)`, `UpdateCoyoteTime(dt)`, `CanJump()`, `TryJump()`, `ApplyGravity(dt)`, `ResolveCollisions(platforms)`, `Draw(ctx)` | 이동·중력·충돌과 함께 발판 이탈 직후 100ms 점프를 허용하는 코요테 타임 로직을 캡슐화하기 위해 독립시켰습니다. |
| `InputState` | 클래스 | `left`, `right`, `jumpPressed` | `ConsumeJump()`, `Reset()` | 키보드/터치 입력 상태를 보관하고 점프 입력을 한 번만 소비하도록 관리해 프레임 중복 점프를 막기 위해 나눴습니다. |
| `Level` | 클래스 | `spawn`, `goal`, `platforms` | `GetPlatforms()`, `IsGoalReached(player)` | 스테이지별 시작 위치, 목표 깃발, 발판 데이터를 묶어 스테이지 교체와 클리어 판정을 단순화했습니다. |
| `Platform` | 클래스 | `x`, `y`, `w`, `h`, `topY` | `Intersects(rect)`, `Draw(ctx)` | 개별 발판의 영역과 윗면 좌표를 기준으로 충돌 판정과 렌더링을 담당하도록 분리했습니다. |
| `Renderer` | 클래스 | `ctx` | `Clear()`, `RenderScene(level, player)` | 캔버스 화면 초기화와 장면 그리기를 전담시켜 게임 로직(`Update`)과 렌더링(`Draw`)의 책임을 나누었습니다. |
| `GameState` | 열거형 | `Playing`, `StageClear`, `GameOver`, `Victory` | - | 게임 진행 상태를 문자열 대신 명확한 열거형 값으로 제한해 상태 오타와 예외를 줄이기 위해 정의했습니다. |

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| A → B | 상속 / 구현 / 포함 / 연관 / 사용 | |
| | | |

### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:** (공통 구현이 있는가?)
- **인터페이스로 만든 것과 이유:** 플레이어의 점프는 재미를 추가하기 위해서 추가 기능인 코요테 점프 인터페이스를 추가했다. enemy도 점프할 수도 있는데, 입력지연? 약속으로 만든 것.
- **고민했지만 따로 만들지 않은 클래스와 이유:** 

---

## 3. 자료구조와 알고리즘

<!-- 항목이 더 있으면 ① 블록을 통째로 복사해 번호와 그림 파일 이름(ds-3.png, algo-3.png …)을 바꿉니다. -->

### 3-1. 알고리즘

#### ① (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 1](images/algo-1.svg)

*그림 5. (그림 설명)*

- **문제:** 플레이어가 발판(`Platform`)에서 떨어진 직후 최대 `100ms`(`0.10초`) 동안은 공중에 떠 있더라도 점프 입력을 허용해 조작감을 개선해야 할 때, 현재 남은 코요테 타임(`coyoteTimer`)을 갱신하고 점프 가능 여부와 점프 실행을 판정합니다.
- **단계:**
  1. 매 프레임 접지 상태(`onGround`)를 확인해 바닥에 닿아 있으면 `coyoteTimer`를 `coyoteTime`(`0.10f`)으로 유지하고, 공중이면 `Math.Max(0f, coyoteTimer - dt)`로 감소시킵니다.
  2. 점프 입력이 들어왔을 때 `CanJump()`으로 `coyoteTimer > 0f`인지 확인합니다.
  3. 점프가 가능하면 수직 속도(`vy`)를 점프 속도(`jumpVelocity`)로 설정하고, `onGround = false` 및 `coyoteTimer = 0f`로 초기화해 코요테 타임 중 중복 점프를 막습니다.
- **쓰는 곳 (클래스 · 메서드):** `Player.UpdateCoyoteTime(float dt)`, `Player.CanJump()`, `Player.TryJump()`, `Player.Update(float dt, InputState input)`
- **시간 복잡도:** $O(1)$ (단순 타이머 연산과 조건 비교만 수행)
- **실제 게임과 다른 점:** 상용 플랫포머처럼 점프 버퍼(`jumpBuffer`), 가변 점프 높이, 경사면(`slope`) 접지 보정, 이동 발판(`MovingPlatform`) 속도 상속 등은 생략하고 고정 `100ms` 타이머와 `onGround` 플래그만으로 단순화했습니다.

```csharp
public float coyoteTime = 0.10f; // 100ms
private float coyoteTimer = 0f;

public void UpdateCoyoteTime(float dt)
{
    if (onGround)
    {
        coyoteTimer = coyoteTime;
    }
    else
    {
        coyoteTimer = System.Math.Max(0f, coyoteTimer - dt);
    }
}

public bool CanJump()
{
    return coyoteTimer > 0f;
}

public void TryJump(float jumpVelocity)
{
    if (!CanJump()) return;

    vy = jumpVelocity;
    onGround = false;
    coyoteTimer = 0f;
}
```

#### ② (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 2](images/algo-2.svg)

*그림 6. 착지 직전 입력 버퍼링(100ms) 점프 처리 흐름*

- **문제:** 플레이어가 바닥에 닿기 직전(예: `100ms` / `0.10초` 이내)에 점프 입력을 미리 눌렀을 때 입력이 씹히지 않도록 버퍼 타이머(`jumpBufferTimer`)로 기억했다가, 착지(`onGround`)하는 순간 점프를 즉시 실행해야 할 때 처리합니다.
- **단계:**
  1. 점프 입력(`jumpPressed`)이 들어오면 `jumpBufferTimer`를 `jumpBufferTime`(`0.10f`)으로 설정합니다.
  2. 매 프레임 `UpdateJumpBuffer(dt)`로 `jumpBufferTimer`를 `Math.Max(0f, jumpBufferTimer - dt)`만큼 감소시킵니다.
  3. 플레이어가 착지(`onGround == true`)한 상태에서 `jumpBufferTimer > 0f`이면 점프 속도(`vy = jumpVelocity`)를 적용하고 `jumpBufferTimer = 0f`, `onGround = false`로 초기화해 버퍼 점프를 소모합니다.
- **쓰는 곳 (클래스 · 메서드):** `InputState.ConsumeJump()`, `Player.UpdateJumpBuffer(float dt)`, `Player.TryBufferedJump(float jumpVelocity)`, `Player.Update(float dt, InputState input)`
- **시간 복잡도:** $O(1)$ (단순 타이머 감소와 조건 비교만 수행)

---

## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
