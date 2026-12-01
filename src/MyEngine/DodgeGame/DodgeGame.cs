using ConsoleEngine;

class DodgeGame : GameBase
{
    private const int Width = 30;             // 규칙 1: 30×20칸
    private const int Height = 20;
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float BulletSpeed = 20f;    // 탄환 속도 (초당 20칸)
    private const float MaxChargeTime = 1.0f; // 풀차지까지 걸리는 시간 (1초)
    private const float ReleaseGraceTime = 0.15f; // 키 반복 끊김 판정 여유 시간
    private const float GoalSeconds = 60f;    // 최종 목표

    private readonly List<Rock> _rocks = new List<Rock>();
    private readonly List<Bullet> _bullets = new List<Bullet>(); // 탄환 목록
    private int _playerX = Width / 2;         // 맨 아래 줄 가운데
    private float _spawnTimer;
    private float _time;
    private GameState _state = GameState.Playing;

    // 차지 관련 상태 변수
    private bool _isCharging;
    private float _chargeTime;
    private float _releaseTimer;

    private bool _heavy;
    private bool _wasd;                       // 조작: 화살표 ↔ A/D

    public DodgeGame() : base(Width, Height)
    {
        ShowStats = true;
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    public void MovePlayer(int dx)
    {
        if (_state != GameState.Playing) return;
        int x = _playerX + dx;
        if (x >= 0 && x < Width) _playerX = x;
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();
        if (key == ConsoleKey.K) SwapControls();
    }

    private void SwapControls()
    {
        if (_wasd)
        {
            Keys.Rebind(ConsoleKey.A, ConsoleKey.LeftArrow);
            Keys.Rebind(ConsoleKey.D, ConsoleKey.RightArrow);
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D);
        }
        _wasd = !_wasd;
    }

    private void Restart()
    {
        _rocks.Clear();
        _bullets.Clear();
        _playerX = Width / 2;
        _spawnTimer = 0f;
        _time = 0f;
        _isCharging = false;
        _chargeTime = 0f;
        _releaseTimer = 0f;
        _state = GameState.Playing;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();
            return;
        }

        if (_heavy) Thread.Sleep(70);
        if (_state != GameState.Playing) return;

        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            _state = GameState.Clear;
            return;
        }

        // 1. 차지 입력 처리 (Spacebar)
        UpdateChargeShot(deltaTime);

        // 2. 돌 생성
        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width)));
            _spawnTimer = SpawnInterval;
        }

        // 3. 탄환 이동
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            _bullets[i].Y -= BulletSpeed * deltaTime;
            if (_bullets[i].Y < 0) _bullets.RemoveAt(i);
        }

        // 4. 돌 이동 및 충돌 판정 (탄환 vs 돌, 돌 vs 플레이어)
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * deltaTime;

            bool rockDestroyed = false;

            // 탄환과 충돌 체크
            for (int j = _bullets.Count - 1; j >= 0; j--)
            {
                Bullet b = _bullets[j];
                // 같은 X열이고 탄환이 돌보다 위(또는 같은 칸)로 지나갔을 때
                if (b.X == rock.X && (int)b.Y <= (int)rock.Y)
                {
                    rockDestroyed = true;
                    // 풀차지 탄환이 아니면 탄환도 함께 소멸 (풀차지면 관통!)
                    if (!b.IsCharged)
                    {
                        _bullets.RemoveAt(j);
                    }
                    break;
                }
            }

            if (rockDestroyed)
            {
                _rocks.RemoveAt(i);
                continue;
            }

            // 플레이어와 충돌 체크
            if ((int)rock.Y == Height - 1 && rock.X == _playerX)
                _state = GameState.GameOver;

            if (rock.Y >= Height) _rocks.RemoveAt(i);
        }
    }

    private void UpdateChargeShot(float deltaTime)
    {
        if (Keyboard.WasPressed(ConsoleKey.Spacebar))
        {
            _isCharging = true;
            _releaseTimer = ReleaseGraceTime; // 입력이 들어올 때마다 타이머 초기화
        }

        if (_isCharging)
        {
            _chargeTime = Math.Min(MaxChargeTime, _chargeTime + deltaTime);
            _releaseTimer -= deltaTime;

            // 키 입력이 끊겨 타이머가 다 되면 발사
            if (_releaseTimer <= 0f)
            {
                bool isFullCharged = _chargeTime >= MaxChargeTime;
                _bullets.Add(new Bullet(_playerX, Height - 2, isFullCharged));

                // 상태 초기화
                _isCharging = false;
                _chargeTime = 0f;
            }
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');

        // 탄환 그리기 (풀차지: '#', 일반: '|')
        foreach (Bullet b in _bullets)
            screen.Draw(b.X, (int)b.Y, b.IsCharged ? '#' : '|');

        // 플레이어 그리기 (풀차지 완료 시 'A', 차지 중엔 'a', 평소엔 '@')
        char playerChar = '@';
        if (_isCharging)
            playerChar = (_chargeTime >= MaxChargeTime) ? 'A' : 'a';
        screen.Draw(_playerX, Height - 1, playerChar);

        // UI 및 차지 게이지 표시
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}");
        screen.DrawText(0, 1, _wasd ? "MOVE A/D (K)" : "MOVE <-/-> (K)");

        int chargePercent = (int)((_chargeTime / MaxChargeTime) * 100);
        string chargeText = _isCharging ? $"CHARGE: {chargePercent}%" : "SPACE: shoot";
        screen.DrawText(0, 2, chargeText);

        if (_state == GameState.GameOver)
            screen.DrawText(5, 9, "GAME OVER - R: retry");
        if (_state == GameState.Clear)
            screen.DrawText(6, 9, "CLEAR! - R: retry");
    }
}
