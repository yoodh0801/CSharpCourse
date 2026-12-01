# 수업 내용
* 게임 분석(테트리스)
* 게임 엔진(Time의 delta time)
* Test 도구(xUnit)
* 
* 
* 

[Analysis](tetris-analysis.md)
[Analysis](game-analysis.md)
[Change Log](CHANGELOG.md)| 


## 게임 루프 (Game Loop)

### Action - Reward - Investment
    - 한 줄로 게임을 정의해보세요.

### Game Loop 정말로 구현이 되었는가 검증
    - 프로그래밍해서 어떻게 검증할까?
    - 추상화된 개념을 숫자로 표현할 수 있으면 된다. 

## 테트리스 안에 있는 클래스 이름들을 나열합니다.

    * Game
    * Time
    * Input
    * Screen
    * Audio
    * Board
    * Block
    * Score

```CSharp

classDiagram
    direction TB

    class GameEngine {
        -Board _board
        -ConsoleRenderer _renderer
        -InputHandler _input
        -Random _rng
        -Tetromino _currentPiece
        -Tetromino _nextPiece
        -int _score
        -int _level
        -int _linesCleared
        -bool _isGameOver
        +Run() void
        -Update(double deltaTime) void
        -SpawnNextPiece() void
        -LockPiece() void
        -HandleLineClear() void
    }

    class Board {
        +int Width
        +int Height
        -Cell[,] _grid
        +Board(int width, int height)
        +IsInside(int x, int y) bool
        +IsCellOccupied(int x, int y) bool
        +CanPlace(Tetromino piece, int offsetX, int offsetY, int rotationIndex) bool
        +PlacePiece(Tetromino piece) void
        +ClearFullLines() int
        +GetCell(int x, int y) Cell
    }

    class Tetromino {
        +TetrominoType Type
        +int X
        +int Y
        +int RotationIndex
        +ConsoleColor Color
        -int[][,] _rotations
        +Tetromino(TetrominoType type, int spawnX, int spawnY)
        +GetShape(int rotationIndex) int[,]
        +Move(int dx, int dy) void
        +RotateClockwise() void
        +RotateCounterClockwise() void
    }

    class Cell {
        +bool IsOccupied
        +ConsoleColor Color
    }

    class ConsoleRenderer {
        -int _boardLeft
        -int _boardTop
        +Render(Board board, Tetromino current, Tetromino next, int score, int level, int lines) void
        +RenderGameOver(int score) void
        -DrawBorder(int width, int height) void
        -DrawBoard(Board board, Tetromino current) void
        -DrawNextPreview(Tetromino next) void
        -DrawHud(int score, int level, int lines) void
    }

    class InputHandler {
        +PollCommand() GameCommand
    }

    class TetrominoType {
        <<enumeration>>
        I
        O
        T
        S
        Z
        J
        L
    }

    class GameCommand {
        <<enumeration>>
        None
        MoveLeft
        MoveRight
        SoftDrop
        HardDrop
        RotateCW
        RotateCCW
        Pause
        Quit
    }

    GameEngine "1" *-- "1" Board : owns
    GameEngine "1" *-- "1" ConsoleRenderer : uses
    GameEngine "1" *-- "1" InputHandler : uses
    GameEngine "1" o-- "2" Tetromino : manages active & next
    Board "1" *-- "*" Cell : contains
    Tetromino --> TetrominoType : has
    InputHandler ..> GameCommand : produces

```



# 획득 키워드
* xUnit (테스트 도구)
* Time (delta time)
* 
* 
* 
* 
* 
* 
* 
