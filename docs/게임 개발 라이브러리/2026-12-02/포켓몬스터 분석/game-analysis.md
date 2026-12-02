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
| 게임 제목 | 포켓몬스터 |
| 출시 연도 · 개발 | 1999년 · 게임프리크 (Game Freak) |
| 장르 | 턴제 롤플레잉 |
| 분석한 판 (버전 · 플랫폼) | PC (에뮬레이터 구동 환경 기준) |
| 분석한 사람 | 유동한 |
| 분석 날짜 | 2026-12-02 |

> **한 줄 요약:** 전작의 성공에 안주하지 않고 성도와 관동 두 지방을 아우르는 방대한 볼륨과 시간·요일 시스템을 도입해 시리즈의 황금기를 연 2세대 대표 RPG.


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
| 플레이어 캐릭터 | 필드 위를 이동하고 NPC, 사물과 상호작용함 | 현재 맵 좌표(X, Y), 바라보는 방향, 이동 상태(걷기/자전거/파도타기) | `Player` |
| 필드 맵 (타일/배경) | 마을, 도로, 던전, 풀숲 등 게임의 무대를 표시함 | 현재 맵 ID, 시간대(아침/낮/밤)에 따른 색상 팔레트, 야생 인카운트 확률 | `FieldMap` |
| NPC / 트레이너 | 대화를 제공하거나 시야에 들어오면 배틀을 신청함 | 위치, 시선 방향, 배틀 완료 여부(재대결 가능 여부) | `NPC` |
| 배틀 화면 포켓몬 | 아군과 상대 포켓몬의 스프라이트 및 애니메이션을 출력함 | 종족 번호, 레벨, 현재 HP/최대 HP, 상태이상(독/마비 등), 능력치 랭크 변화 | `Pokemon` |
| 배틀 상태창 (HUD) | 포켓몬의 이름, 성별, 레벨, HP 바, 경험치 바를 표시함 | 현재 표시 중인 HP 수치(애니메이션 증감), 경험치 게이지 비율 | `BattleHUD` |
| 커맨드 및 기술 선택창 | 싸운다/가방/포켓몬/도망간다 및 4가지 기술을 선택하게 함 | 현재 커서 위치, 각 기술의 남은 PP(사용 횟수) | `BattleMenu` |
| 대화 및 시스템 텍스트 창 | 스토리 대사, 배틀 로그, 아이템 획득 알림 등을 한 글자씩 출력함 | 현재 출력 중인 문자열, 텍스트 출력 진행도, 선택지(예/아니오) 커서 | `DialogBox` |
| 포켓기어 (시간/요일) | 화면 밖 시스템으로 실제 경과 시간에 맞춰 낮/밤 및 요일을 결정함 | 현재 요일, 시각(시/분), 라디오 주파수 및 전화번호부 목록 | `PokeGear` |
| 키 입력 (화면 밖) | 방향키 및 A, B, Start, Select 버튼 입력을 감지해 게임에 전달함 | 눌린 키 상태, 입력 잠금 여부(연출 중 조작 방지) | `InputHandler` |

### 1-3. 관찰한 규칙

<!-- 직접 플레이하며 확인한 규칙. 코드로 옮길 수 있게 "언제 → 무엇이 → 어떻게"로 씁니다. -->

- **야생 포켓몬 조우:** 플레이어가 풀숲이나 동굴 타일 위로 한 칸 이동할 때마다 → 시스템이 난수 판정을 수행하여 → 설정된 인카운트 확률에 당첨되면 필드 이동을 멈추고 야생 포켓몬 배틀 화면으로 전환한다.
- **트레이너 시야 배틀:** 플레이어가 배틀 전적이 없는 트레이너의 직선 시야 범위 안에 진입하면 → 해당 트레이너가 느낌표(`!`)를 띄우고 플레이어 앞까지 걸어와 → 대사를 출력한 뒤 강제로 트레이너 배틀을 시작한다.
- **배틀 턴 행동 순서:** 플레이어와 상대가 모두 공격 기술을 선택했을 때 → 양쪽 포켓몬의 스피드(Speed) 능력치를 비교하여 → 수치가 더 높은 쪽의 기술이 먼저 발동한다(선공기 등 우선도 보정 기술 제외).
- **포켓몬 기절 및 배틀 종료:** 공격 데미지나 상태이상으로 포켓몬의 현재 HP가 `0` 이하가 되면 → 해당 포켓몬이 기절(Faint) 상태가 되어 교체가 강제되며 → 파티 내 전투 가능한 포켓몬이 한 마리도 남지 않은 쪽이 패배하고 배틀이 종료된다(플레이어 패배 시 소지금의 일부를 잃고 마지막으로 방문한 포켓몬센터로 이동).
- **몬스터볼 포획 판정:** 야생 배틀 중 가방에서 몬스터볼을 사용하면 → 대상 포켓몬의 최대 HP 대비 남은 HP 비율, 포획률, 상태이상 보정치를 계산하여 → 포획 성공 시 포켓몬을 파티(또는 PC 박스)에 추가하고 배틀을 종료하며, 실패 시 1턴을 소모하고 상대 턴으로 넘어간다.
- **시간대별 화면 및 생태 변화:** 포켓기어의 실제 시각이 아침(04:00~09:59), 낮(10:00~17:59), 밤(18:00~03:59) 구간에 진입할 때마다 → `FieldMap`의 색상 팔레트가 시간대에 맞게 변경되며 → 해당 시간대에 출현하는 야생 포켓몬 테이블이 다르게 적용된다.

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
| `InputHandler` | 클래스 | `pressedKeys`, `isLocked` | `pollInput()`, `lockInput()`, `unlockInput()` | 하드웨어 키 입력 감지와 연출 중 입력 잠금 제어를 분리해 조작과 화면 연출이 충돌하지 않도록 하기 위함 |
| `Player` | 클래스 | `x`, `y`, `direction`, `moveState`, `party`, `money` | `move()`, `interact()`, `useItem()`, `blackout()` | 플레이어의 필드 이동 상태와 보유 파티·소지금 등 주인공 고유 데이터를 한곳에서 일관되게 관리하기 위함 |
| `PokeGear` | 클래스 | `dayOfWeek`, `currentHour`, `currentMinute`, `radioFreq`, `phoneBook` | `updateTime()`, `getTimeOfDay()`, `tuneRadio()` | 실제 시간 경과에 따른 요일·시간대 판정 및 부가 기능(라디오·전화)을 필드나 플레이어 로직과 독립시키기 위함 |
| `FieldMap` | 클래스 | `mapId`, `palette`, `encounterRate`, `wildTable` | `applyTimePalette()`, `checkEncounter()`, `triggerBattle()` | 맵 타일 렌더링과 시간대별 색상 팔레트, 풀숲 조우 판정 등 공간 환경 규칙을 전담하기 위함 |
| `NPC` | 클래스 | `x`, `y`, `facing`, `isDefeated`, `sightRange` | `checkSight()`, `walkToPlayer()`, `startTrainerBattle()` | 일반 주민 대화와 트레이너의 직선 시야 감지 및 강제 배틀 진입 로직을 일반 맵 객체와 분리해 관리하기 위함 |
| `DialogBox` | 클래스 | `currentText`, `charIndex`, `choiceCursor` | `showText()`, `advanceText()`, `selectChoice()` | 스토리 대사, 배틀 로그, 선택지 UI 출력을 모듈화하여 필드와 배틀 화면 모두에서 재사용하기 위함 |
| `BattleMenu` | 클래스 | `cursorIndex`, `selectedMove` | `moveCursor()`, `selectAction()`, `selectMove()` | 배틀 중 사용자 커맨드(싸운다/가방/포켓몬/도망간다) 및 기술 선택 입력 처리를 배틀 데이터와 분리하기 위함 |
| `Pokemon` | 클래스 | `speciesId`, `level`, `currentHp`, `maxHp`, `status`, `statRanks`, `moves`, `catchRate` | `takeDamage()`, `useMove()`, `isFainted()`, `calculateCatch()` | 포켓몬 개체별 능력치, HP, 상태이상, 기술 PP 및 데미지·포획 판정 등 핵심 배틀 규칙을 캡슐화하기 위함 |
| `BattleHUD` | 클래스 | `displayedHp`, `expRatio` | `animateHpBar()`, `updateExpBar()`, `renderStatus()` | 실제 HP·경험치 수치 변경 로직과 화면상 게이지 애니메이션 렌더링(뷰)을 분리해 유지보수성을 높이기 위함 |


### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| `InputHandler` → `Player` | 사용 | 플레이어가 방향키나 행동 키를 입력할 때 필드 이동 및 상호작용 메서드를 호출해 조작을 전달함 |
| `InputHandler` → `BattleMenu` | 사용 | 배틀 화면에서 방향키 및 선택/취소 입력을 전달해 커서 이동과 기술·행동 선택을 처리함 |
| `Player` → `PokeGear` | 포함 | 플레이어가 포켓기어를 소지하며, 게임 진행 중 시간대 조회와 라디오·전화 기능을 직접 관리함 |
| `Player` → `Pokemon` | 포함 | 플레이어가 최대 6마리의 포켓몬 파티를 소유하며, 배틀 출전·교체·아이템 사용 대상을 관리함 |
| `FieldMap` → `PokeGear` | 사용 | 현재 시각과 시간대(아침/낮/밤) 정보를 조회해 맵 색상 팔레트와 야생 포켓몬 출현 테이블을 변경함 |
| `FieldMap` → `NPC` | 포함 | 각 필드 맵이 해당 구역에 배치된 주민 및 트레이너 NPC 객체들을 소유하고 위치·시야를 관리함 |
| `NPC` → `DialogBox` | 사용 | 플레이어와 대화하거나 트레이너 배틀을 시작할 때 대사 창을 호출해 텍스트를 출력함 |
| `BattleHUD` → `Pokemon` | 연관 | 배틀 화면에 출전한 포켓몬의 현재 HP, 최대 HP, 경험치 비율, 상태이상 데이터를 참조해 화면에 표시함 |


### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:** 현재 설계에서는 별도의 추상 클래스를 두지 않았다. `Player`와 `NPC` 모두 맵 위 좌표(`x`, `y`)와 바라보는 방향(`direction`/`facing`)을 가지지만, `Player`는 키 입력 기반 이동과 파티·소지금 관리를 담당하고 `NPC`는 고정된 루틴과 시야 감지·대화 출력을 담당해 공유할 공통 메서드 구현이 거의 없기 때문이다.
- **인터페이스로 만든 것과 이유:** 현재 설계에서는 별도의 인터페이스를 분리하지 않았다. 턴제 RPG 특성상 화면 요소별 역할(`BattleHUD`는 상태 표시, `DialogBox`는 텍스트 출력, `BattleMenu`는 커맨드 선택)이 명확히 나뉘어 있어, 서로 다른 클래스가 동일한 메서드 규약을 다형성으로 공유해야 할 필요가 적기 때문이다.
- **고민했지만 따로 만들지 않은 클래스와 이유:**
  - **`Trainer` (트레이너 전담 클래스):** 시야 감지 및 배틀 개시 기능을 별도 클래스로 뺄지 고민했으나, 일반 주민과 동일하게 맵 위 NPC로 배치되며 `isDefeated`와 `sightRange` 상태만 추가하면 `NPC` 클래스 하나로 간결하게 통합할 수 있어 분리하지 않았다.
  - **`BattleManager` (배틀 진행 관리자):** 턴 순서와 포획 판정을 총괄하는 매니저 클래스를 둘지 검토했으나, 핵심 상태와 계산 로직(`takeDamage()`, `useMove()`, `calculateCatch()`)을 `Pokemon`에 배치하고 UI 제어는 `BattleMenu`·`BattleHUD`가 분담하도록 해 불필요한 중간 제어 클래스를 줄였다.
  - **`Move` / `Item` (기술 및 도구 객체):** 기술의 남은 PP나 아이템 효과를 독립 클래스로 설계할 수 있으나, 초기 구조의 복잡도를 낮추기 위해 `Pokemon`의 `moves` 목록과 `Player`의 `useItem()` 메서드 내부 데이터로 단순화했다.


---

## 3. 자료구조와 알고리즘

<!-- 항목이 더 있으면 ① 블록을 통째로 복사해 번호와 그림 파일 이름(ds-3.png, algo-3.png …)을 바꿉니다. -->

### 3-1. 자료구조

#### ① (자료구조 이름) — (어디에 쓰나)

### 3-1. 주요 자료구조

#### ① 고정 크기 배열 (`Pokemon[]`) — 플레이어 파티(지닌 포켓몬 최대 6마리) 관리

![자료구조 1](images/ds-1.svg)

*그림 3. 플레이어의 6칸 고정 크기 배열 구조와 선두 포켓몬 우선 출전 메커니즘*

- **담는 것:** 플레이어가 현재 데리고 다니는 최대 6마리의 `Pokemon` 객체 참조
- **쓰는 클래스:** `Player` (`party` 필드)
- **고른 이유:** 연결 리스트(`LinkedList`)나 동적 리스트(`List`)와 달리 포켓몬 파티는 최대 크기가 6으로 엄격히 고정되어 있어 메모리 재할당이 불필요하며, 배틀 시작 시 선두 포켓몬(`party[0]`)에 즉시 접근하거나 파티 화면에서 두 포켓몬의 순서를 맞바꿀(Swap) 때 인덱스로 바로 처리할 수 있기 때문이다.
- **주요 연산과 시간 복잡도:**
  - 선두 포켓몬 및 특정 슬롯 조회 (`party[index]`): $O(1)$
  - 두 포켓몬 위치 교환 (`Swap(i, j)`): $O(1)$
  - 빈 슬롯 탐색 및 포획한 포켓몬 추가 (`AddParty`): $O(N)$ (단, $N \le 6$이므로 사실상 상수 시간)
  - 전멸 여부 확인 (`HasAlivePokemon`): $O(N)$ ($N \le 6$)

```csharp
public class Player {
    private Pokemon[] party = new Pokemon[6];

    // 배틀 시작 시 기절하지 않은 첫 번째 포켓몬 반환
    public Pokemon GetLeadPokemon() {
        for (int i = 0; i < party.Length; i++) {
            if (party[i] != null && !party[i].IsFainted()) {
                return party[i];
            }
        }
        return null; // 모든 포켓몬 기절 (전멸)
    }

    // 파티 내 두 포켓몬의 순서 변경
    public void SwapPartyOrder(int idxA, int idxB) {
        Pokemon temp = party[idxA];
        party[idxA] = party[idxB];
        party[idxB] = temp;
    }
}
```

#### ② 2차원 배열 (`Tile[,]`) — 필드 맵 격자 타일 데이터 및 이동/조우 판정

![자료구조 2](images/ds-2.svg)

*그림 4. 필드 맵을 가로·세로 격자 좌표 `(x, y)`로 표현한 2차원 배열 구조*

- **담는 것:** 현재 맵의 각 좌표 `(x, y)`에 위치한 타일 속성(이동 가능 여부, 풀숲 여부, 물 타일 여부, NPC 점유 상태 등)
- **쓰는 클래스:** `FieldMap` (`tiles` 필드), `Player`, `NPC`
- **고른 이유:** 해시 맵(`Dictionary<(int, int), Tile>`)이나 그래프 인접 리스트에 비해 2차원 배열은 2D 격자(Tile-based) 기반 RPG의 맵 구조를 가장 직관적으로 표현하며, 플레이어 이동 시 다음 좌표의 충돌 판정이나 트레이너의 직선 시야 탐색을 별도 해싱 비용 없이 즉시 인덱싱할 수 있기 때문이다.
- **주요 연산과 시간 복잡도:**
  - 특정 좌표 타일 속성 및 충돌 여부 조회 (`tiles[y, x]`): $O(1)$
  - 풀숲 타일 진입 시 야생 포켓몬 조우 판정: $O(1)$
  - 트레이너 직선 시야(`sightRange` 칸) 내 플레이어 탐색: $O(K)$ ($K$는 시야 거리)

```csharp
public class FieldMap {
    private Tile[,] tiles;

    // 플레이어가 목표 좌표 (nextX, nextY)로 이동할 수 있는지 확인
    public bool CanMoveTo(int nextX, int nextY) {
        if (nextY < 0 || nextY >= tiles.GetLength(0) ||
            nextX < 0 || nextX >= tiles.GetLength(1)) {
            return false; // 맵 경계 밖
        }
        return tiles[nextY, nextX].IsWalkable && !tiles[nextY, nextX].HasNPC;
    }

    // 이동 완료 후 해당 타일이 풀숲이면 야생 조우 판정
    public void OnStepTile(int x, int y, double encounterRate) {
        if (tiles[y, x].IsTallGrass && Random.Shared.NextDouble() < encounterRate) {
            TriggerBattle();
        }
    }
}
```


### 3-2. 알고리즘

#### ① 가중치 기반 무작위 추출 (Weighted Random Selection) — 시간대별 야생 포켓몬 출현 결정

![알고리즘 1](images/algo-1.svg)

*그림 5. 누적 가중치 테이블과 난수 구간 비교를 통한 야생 포켓몬 종족 결정 과정*

- **문제:** 플레이어가 풀숲이나 동굴 타일에 진입해 야생 조우가 발생했을 때, 현재 시간대(아침/낮/밤)에 맞는 출현 테이블에서 각 포켓몬의 설정된 등장 확률(가중치)에 따라 어떤 포켓몬을 출현시킬지 결정해야 한다.
- **단계:**
  1. `PokeGear`에서 현재 시간대(`Morning`, `Day`, `Night`)를 조회해 `FieldMap`에 등록된 해당 시간대의 출현 목록(`wildTable`)을 가져온다.
  2. 목록에 있는 모든 포켓몬의 출현 가중치(`weight`) 총합(`totalWeight`)을 구하고, `0` 이상 `totalWeight` 미만의 정수 난수 `r`을 생성한다.
  3. 테이블을 처음부터 순회하며 가중치를 누적(`acc += entry.Weight`)하다가 `r < acc`가 되는 첫 번째 포켓몬을 선택해 야생 개체를 생성한다.
- **쓰는 곳 (클래스 · 메서드):** `FieldMap` · `TriggerBattle()` (내부 `PickWildPokemon()`)
- **시간 복잡도:** $O(N)$ ($N$은 해당 맵·시간대의 출현 포켓몬 종 수, 보통 5~10종 내외)
- **실제 게임과 다른 점:** 실제 2세대 원작에서는 100분율 슬롯(예: 30%, 30%, 20%, 10%, 5%, 4%, 1%의 7개 슬롯) 테이블에 난수를 매핑하고 시간대·요일·라디오 방송 보정이 개입하지만, 여기서는 가중치 리스트 순회 방식으로 단순화했다.

```csharp
public class WildEncounterEntry {
    public int SpeciesId;
    public int Weight; // 예: 구구 40, 꼬렛 35, 부우부 20, 페이검 5
    public int MinLevel;
    public int MaxLevel;
}

public Pokemon PickWildPokemon(List<WildEncounterEntry> wildTable) {
    int totalWeight = 0;
    foreach (var entry in wildTable) {
        totalWeight += entry.Weight;
    }

    int r = Random.Shared.Next(0, totalWeight);
    int acc = 0;

    foreach (var entry in wildTable) {
        acc += entry.Weight;
        if (r < acc) {
            int level = Random.Shared.Next(entry.MinLevel, entry.MaxLevel + 1);
            return new Pokemon(entry.SpeciesId, level);
        }
    }
    return null;
}
```

#### ② 2단계 난수 판정 (Two-Step Threshold Check) — 몬스터볼 포획 성공 여부 판정

![알고리즘 2](images/algo-2.svg)

*그림 6. 포켓몬의 남은 HP, 볼 배율, 상태이상 보정치를 결합해 포획 성공 여부를 판정하는 흐름*

- **문제:** 야생 배틀 중 플레이어가 몬스터볼을 던졌을 때, 대상 포켓몬의 체력이 얼마나 깎였는지, 어떤 상태이상(수면/얼음/마비 등)에 걸렸는지, 어떤 볼을 썼는지를 종합하여 포획 성공 여부와 볼이 흔들리는 횟수(0~3회)를 계산해야 한다.
- **단계:**
  1. 대상 포켓몬의 최대 HP(`maxHp`), 현재 HP(`currentHp`), 종족 고유 포획률(`catchRate`), 몬스터볼 보정 배율(`ballBonus`), 상태이상 보정치(`statusBonus`)를 입력받아 최종 포획 지수 `a`를 산출한다 (`a`가 255 이상이면 즉시 포획 성공).
  2. `0`부터 `255` 사이의 난수를 최대 3회 생성하여 각 난수가 보정된 임계값 `a`보다 작은지 검사한다.
  3. 모든 검사를 통과하면 포획 성공으로 판정해 `Player.party`에 추가하고, 중간에 실패하면 통과한 횟수만큼 볼이 흔들린 뒤 포켓몬이 튀어나오며 턴을 넘긴다.
- **쓰는 곳 (클래스 · 메서드):** `Pokemon` · `CalculateCatch()`
- **시간 복잡도:** $O(1)$ (고정된 수식 연산과 최대 3회의 상수 횟수 난수 비교만 수행)
- **실제 게임과 다른 점:** 실제 포켓몬스터 골드(2세대)에서는 게임보이 CPU의 8비트 정수 연산 한계와 특정 볼(러브러브볼, 문볼 등)의 특수 보정 비트 시프트 수식을 사용하지만, 여기서는 직관적인 가감승제 비율 공식으로 단순화했다.

```csharp
public bool CalculateCatch(double ballBonus, int statusBonus, out int shakeCount) {
    // 1단계: 최종 포획 지수 a 계산 (1 ~ 255 범위로 클램핑)
    double hpFactor = (3.0 * maxHp - 2.0 * currentHp) / (3.0 * maxHp);
    int a = (int)(hpFactor * catchRate * ballBonus) + statusBonus;
    a = Math.Clamp(a, 1, 255);

    if (a >= 255) {
        shakeCount = 3;
        return true; // 확정 포획
    }

    // 2단계: 흔들림 판정 (3회 연속 통과 시 포획 성공)
    shakeCount = 0;
    for (int i = 0; i < 3; i++) {
        int roll = Random.Shared.Next(0, 256);
        if (roll < a) {
            shakeCount++;
        } else {
            return false; // 도중에 볼에서 빠져나옴
        }
    }
    return true;
}
```

### 3-3. 한눈에 정리


| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| --- | --- | --- | --- | --- |
| 고정 크기 배열 (`Pokemon[]`) | 자료구조 | `Player` (`party`) | 조회·교환 $O(1)$ / 탐색 $O(N)$ ($N \le 6$) | 최대 6마리로 크기가 고정된 파티 슬롯에 메모리 재할당 없이 인덱스로 즉시 접근·교환하기 위해 |
| 2차원 배열 (`Tile[,]`) | 자료구조 | `FieldMap` (`tiles`), `Player`, `NPC` | 조회 $O(1)$ / 시야 탐색 $O(K)$ | 2D 격자 기반 맵의 좌표 `(x, y)`별 이동 가능 여부와 풀숲 조우 판정을 별도 해싱 없이 바로 조회하기 위해 |
| 가중치 기반 무작위 추출 | 알고리즘 | `FieldMap` · `TriggerBattle()` | $O(N)$ ($N$: 출현 포켓몬 종 수) | 현재 시간대별 출현 테이블의 등장 확률(가중치) 비율에 비례해 야생 포켓몬을 공정하게 추출하기 위해 |
| 2단계 난수 판정 | 알고리즘 | `Pokemon` · `CalculateCatch()` | $O(1)$ | 남은 HP, 볼 배율, 상태이상을 반영한 포획 지수와 3회 흔들림 난수 검사를 결합해 긴장감 있는 포획 판정을 구현하기 위해 |


---

## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
