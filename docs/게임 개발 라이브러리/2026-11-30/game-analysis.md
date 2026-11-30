# 게임 분석: 테트리스

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | 테트리스 |
| 출시 연도 · 개발 | 1985년 · 알렉세이 파지노프 (최초 개발) |
| 장르 | 퍼즐 · 타일 매칭 |
| 분석한 판 (버전 · 플랫폼) | 표준 클래식 룰 기준 · C# 콘솔 / 윈도우 학습용 설계 |
| 분석한 사람 | 유동한 |
| 분석 날짜 | 2026-11-30 |

> **한 줄 요약:** 떨어지는 7가지 모양의 테트로미노를 이동·회전·낙하시켜 가로줄을 빈틈없이 채워 없애고, 보드가 천장까지 차오르지 않도록 버티며 점수를 쌓는 게임이다.

---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. 플레이 보드, 다음 블록 미리보기, 홀드 슬롯, 점수·레벨·라인 정보가 표시된 테트리스 플레이 화면 · 출처: 직접 캡처*

### 1-2. 화면에서 찾은 요소

| 화면 요소 | 하는 일 | 바뀌는 값 (상태) | 맡을 클래스 |
| --- | --- | --- | --- |
| 플레이 보드 (10×20 격자) | 고정된 블록과 현재 떨어지는 블록을 표시하고 줄 완성 여부를 판정 | 각 칸의 점유 여부 및 블록 색상/타입(`CellState[,]`) | `Board` |
| 현재 조종 중인 테트로미노 | 좌우 이동, 회전, 소프트 드롭/하드 드롭으로 움직임 | 블록 모양(`TetrominoType`), 회전 상태(`0~3`), 기준 좌표(`x, y`) | `Tetromino` |
| 다음 블록 미리보기 | 앞으로 나올 테트로미노 순서를 미리 보여줌 | 대기 큐에 들어 있는 블록 타입 목록(`Queue<TetrominoType>`) | `BagRandomizer` / `GameEngine` |
| 홀드 슬롯 | 현재 블록을 보관하거나 보관된 블록과 교체 | 홀드 중인 블록 타입(`TetrominoType?`), 이번 턴 홀드 사용 여부(`bool`) | `GameEngine` |
| 점수 · 레벨 · 라인 수 HUD | 현재 진행 상태와 난이도 상승을 표시 | 점수(`score`), 레벨(`level`), 지운 줄 수(`linesCleared`) | `ScoreManager` |
| 키 입력 (좌/우/하/회전/홀드/하드드롭) | 플레이어의 조작을 받아 이동·회전·낙하 명령으로 전달 | 눌린 키 입력 상태 및 입력 반복 타이머 | `InputHandler` |

### 1-3. 관찰한 규칙

- **중력 낙하:** 일정 간격(`fallInterval`)마다 → 현재 테트로미노가 → 한 칸 아래(`y + 1`)로 이동하며, 아래에 충돌하면 그 자리에 고정된다.
- **좌우 이동 및 회전:** 플레이어가 좌·우 이동 또는 회전을 요청할 때 → 이동/회전 후 좌표가 보드 경계를 벗어나거나 이미 고정된 블록과 겹치면 → 이동·회전을 취소하고 원래 상태를 유지한다.
- **줄 제거 및 당김:** 블록이 고정된 직후 → 가로 10칸이 모두 채워진 행을 찾으면 → 해당 행을 지우고 위쪽 행들을 지워진 줄 수만큼 아래로 내린 뒤 점수와 라인 수를 갱신한다.
- **홀드 규칙:** 플레이어가 홀드를 누를 때 → 이번 낙하 턴에 아직 홀드를 쓰지 않았다면 → 현재 블록을 홀드 슬롯에 넣고(기존 홀드 블록이 있으면 교체하며) 새 블록을 소환한 뒤, 해당 블록이 고정될 때까지 홀드를 잠근다.
- **게임 오버:** 새 테트로미노를 스폰할 때 → 초기 위치가 이미 고정된 블록과 겹치면 → 게임 상태를 `GameOver`로 바꾸고 낙하 루프를 멈춘다.

---

## 2. 클래스 설계

### 2-1. 클래스 다이어그램

![클래스 다이어그램](class-diagram.png)

### 2-2. 클래스 설명

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| --- | --- | --- | --- | --- |
| `GameEngine` | 클래스 | `board`, `currentPiece`, `holdPiece`, `canHold`, `scoreManager`, `randomizer`, `state` | `Update(deltaTime)`, `MoveHorizontal(dx)`, `Rotate(dir)`, `HardDrop()`, `Hold()` | 전체 턴 흐름과 상태 전이를 한곳에서 조율해 입출력·보드 규칙과 분리하기 위해 |
| `Board` | 클래스 | `width` (10), `height` (20), `grid` | `IsValidPosition(piece, dx, dy, rot)`, `LockPiece(piece)`, `ClearFullLines()`, `Reset()` | 격자 데이터 무결성과 충돌·줄 제거 책임을 보드 자체에 캡슐화하기 위해 |
| `Tetromino` | 클래스 | `Type`, `Rotation`, `Position`, `ShapeMatrix` | `GetBlocks()`, `RotateClockwise()`, `RotateCounterClockwise()`, `Clone()` | 블록의 모양과 회전 상태를 독립 객체로 다뤄 충돌 시뮬레이션을 쉽게 하기 위해 |
| `TetrominoType` | 열거형 | `I`, `O`, `T`, `S`, `Z`, `J`, `L` | 없음 | 7가지 테트로미노 종류를 문자열이나 매직 넘버 대신 타입 안전하게 표현하기 위해 |
| `BagRandomizer` | 클래스 | `bag` (`Queue<TetrominoType>`) | `Next()`, `RefillBag()` | 7-Bag 무작위 생성 규칙을 캡슐화해 편향된 연속 스폰을 막기 위해 |
| `ScoreManager` | 클래스 | `Score`, `Level`, `LinesCleared` | `AddClearedLines(count)`, `AddSoftDrop(cells)`, `AddHardDrop(cells)`, `GetFallInterval()` | 점수 계산식과 레벨별 낙하 속도 공식을 게임 루프에서 분리하기 위해 |
| `IRenderer` | 인터페이스 | 없음 | `Render(GameSnapshot)` | 콘솔·GUI·웹 등 출력 방식을 바꿔도 `GameEngine` 코드를 수정하지 않기 위해 |

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| `GameEngine → Board` | 포함 | `GameEngine`이 게임 보드 인스턴스를 생성하고 생명주기를 관리한다. |
| `GameEngine → Tetromino` | 연관 | `GameEngine`이 현재 조종 중인 `Tetromino`와 홀드용 `Tetromino`를 참조한다. |
| `GameEngine → BagRandomizer` | 포함 | `GameEngine`이 다음 블록을 뽑기 위해 `BagRandomizer`를 소유한다. |
| `GameEngine → ScoreManager` | 포함 | `GameEngine`이 점수와 레벨 관리를 위해 `ScoreManager`를 소유한다. |
| `GameEngine → IRenderer` | 연관 | `GameEngine`은 구체 렌더러 대신 `IRenderer` 인터페이스를 통해 화면을 그린다. |
| `Tetromino → TetrominoType` | 연관 | 각 `Tetromino`는 자신이 어떤 모양인지 `TetrominoType` 값으로 가진다. |

### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:** 이번 설계에서는 별도의 추상 클래스를 두지 않았다. 7가지 블록의 차이는 모양 행렬과 회전 오프셋 데이터로 표현할 수 있어 서브클래스 폭발을 피하는 편이 단순하기 때문이다.
- **인터페이스로 만든 것과 이유:** `IRenderer`를 인터페이스로 두었다. 게임 규칙 엔진과 화면 출력 구현을 분리해 콘솔 출력에서 2D 그래픽 출력으로 쉽게 전환할 수 있도록 하기 위함이다.
- **고민했지만 따로 만들지 않은 클래스와 이유:** `InputHandler` 클래스를 별도로 만들지 않고 진입점/프레젠테이션 계층에서 입력을 받아 `GameEngine` 메서드를 호출하는 형태로 단순화했다. 소규모 학습 프로젝트에서 불필요한 중간 계층을 줄이기 위해서다.

---

## 3. 자료구조와 알고리즘

### 3-1. 자료구조

#### ① 2차원 배열 (`CellState[,]`) — 게임 보드 상태 저장

![자료구조 1](ds-board-array.png)

- **담는 것:** 보드의 각 `(x, y)` 좌표가 비어 있는지 또는 어떤 블록으로 채워졌는지에 대한 상태 값
- **쓰는 클래스:** `Board`
- **고른 이유:** 테트리스 보드는 가로 10칸, 세로 20칸으로 크기가 고정되어 있고 좌표 기반의 임의 접근이 잦다. 연결 리스트나 동적 리스트보다 메모리 지역성이 좋고 `grid[y, x]`로 즉시 접근할 수 있다.
- **주요 연산과 시간 복잡도:**
  - 특정 좌표 조회/수정: `O(1)`
  - 블록 충돌 검사(4칸 기준): `O(1)`
  - 전체 보드 초기화: `O(W × H)` (10×20 = 200칸 기준 상수 시간에 준함)

```csharp
private CellState[,] _grid = new CellState[Height, Width]; // Height = 20, Width = 10
```