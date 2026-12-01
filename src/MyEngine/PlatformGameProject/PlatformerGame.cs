using ConsoleEngine;

public class PlatformerGame : GameBase
{
    private const int Width = 40;
    private const int Height = 20;

    private const float Gravity = 32f;
    private const float JumpVelocity = -15.5f;
    private const float MoveSpeed = 12f;
    private const float MoveHoldGrace = 0.14f; // OS 키 반복 끊김을 메우는 유지 시간

    private Player _player = null!;
    private readonly List<Platform> _platforms = new List<Platform>();
    private readonly List<Coin> _coins = new List<Coin>();
    private readonly List<Spike> _spikes = new List<Spike>();

    private int _goalX;
    private int _goalY;
    private int _score;
    private float _time;
    private bool _wasd;
    private GameState _state = GameState.Playing;

    // KeyMap.Handle()을 통해 들어온 이동 명령 유지용 상태
    private int _moveDir;
    private float _moveHoldTimer;

    public PlatformerGame() : base(Width, Height, 20)
    {
        ShowStats = true;

        // KeyMap을 통한 이동 및 점프 바인딩
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
        Keys.Bind(ConsoleKey.Spacebar, new JumpCommand(this));
        Keys.Bind(ConsoleKey.UpArrow, new JumpCommand(this));

        LoadStage();
    }

    /// <summary>MoveCommand.Execute() -> KeyMap.Handle()에서 호출됩니다.</summary>
    public void SetMoveInput(int dir)
    {
        if (_state != GameState.Playing) return;
        _moveDir = dir;
        _moveHoldTimer = MoveHoldGrace;
    }

    /// <summary>JumpCommand.Execute() -> KeyMap.Handle()에서 호출됩니다.</summary>
    public void Jump()
    {
        if (_state != GameState.Playing) return;
        if (_player.IsGrounded)
        {
            _player.VelocityY = JumpVelocity;
            _player.IsGrounded = false;
        }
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
            Keys.Rebind(ConsoleKey.W, ConsoleKey.UpArrow);
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D);
            Keys.Rebind(ConsoleKey.UpArrow, ConsoleKey.W);
        }
        _wasd = !_wasd;
    }

    private void LoadStage()
    {
        _platforms.Clear();
        _coins.Clear();
        _spikes.Clear();

        _player = new Player(2f, Height - 3f);
        _score = 0;
        _time = 0f;
        _moveDir = 0;
        _moveHoldTimer = 0f;
        _state = GameState.Playing;

        // 바닥 및 계단형 발판 배치
        _platforms.Add(new Platform(0, Height - 2, Width));
        _platforms.Add(new Platform(6, 15, 7));
        _platforms.Add(new Platform(16, 12, 7));
        _platforms.Add(new Platform(26, 9, 8));
        _platforms.Add(new Platform(14, 6, 7));
        _platforms.Add(new Platform(25, 4, 12));

        // 가시 함정
        _spikes.Add(new Spike(13, Height - 3));
        _spikes.Add(new Spike(14, Height - 3));
        _spikes.Add(new Spike(24, Height - 3));
        _spikes.Add(new Spike(25, Height - 3));
        _spikes.Add(new Spike(19, 11));

        // 코인
        _coins.Add(new Coin(9, 14));
        _coins.Add(new Coin(19, 11));
        _coins.Add(new Coin(29, 8));
        _coins.Add(new Coin(17, 5));
        _coins.Add(new Coin(28, 3));

        // 깃발 (목표 지점)
        _goalX = 34;
        _goalY = 3;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) LoadStage();
            return;
        }

        _time += deltaTime;

        // 1. 좌우 이동 처리 (MoveCommand가 설정한 방향을 일정 시간 유지해 점프 입력과 겹쳐도 이동 지속)
        if (_moveHoldTimer > 0f)
        {
            float nextX = _player.X + _moveDir * MoveSpeed * deltaTime;
            _player.X = Math.Clamp(nextX, 0f, Width - 1f);

            _moveHoldTimer -= deltaTime;
            if (_moveHoldTimer <= 0f)
            {
                _moveDir = 0;
            }
        }

        // 2. 중력 및 수직 이동
        float prevY = _player.Y;
        _player.VelocityY += Gravity * deltaTime;
        _player.Y += _player.VelocityY * deltaTime;
        _player.IsGrounded = false;

        int playerCellX = (int)MathF.Round(_player.X);

        // 3. 발판 착지 판정 (낙하 중 발판 윗면을 통과할 때)
        if (_player.VelocityY >= 0f)
        {
            foreach (Platform plat in _platforms)
            {
                if (!plat.ContainsX(playerCellX)) continue;

                float landingY = plat.Y - 1f;
                if (prevY <= landingY && _player.Y >= landingY)
                {
                    _player.Y = landingY;
                    _player.VelocityY = 0f;
                    _player.IsGrounded = true;
                    break;
                }
            }
        }

        // 화면 아래로 추락 시 게임 오버
        if (_player.Y >= Height)
        {
            _state = GameState.GameOver;
            return;
        }

        int playerCellY = (int)MathF.Round(_player.Y);

        // 4. 코인 수집
        foreach (Coin coin in _coins)
        {
            if (!coin.Collected && coin.X == playerCellX && coin.Y == playerCellY)
            {
                coin.Collected = true;
                _score += 100;
            }
        }

        // 5. 가시 충돌 판정
        foreach (Spike spike in _spikes)
        {
            if (spike.X == playerCellX && spike.Y == playerCellY)
            {
                _state = GameState.GameOver;
                return;
            }
        }

        // 6. 목표 지점 도달 판정
        if (playerCellX == _goalX && playerCellY == _goalY)
        {
            _state = GameState.Clear;
        }
    }

    protected override void Render(Screen screen)
    {
        // 발판 그리기
        foreach (Platform plat in _platforms)
        {
            for (int i = 0; i < plat.Width; i++)
            {
                screen.Draw(plat.X + i, plat.Y, '=');
            }
        }

        // 가시 그리기
        foreach (Spike spike in _spikes)
        {
            screen.Draw(spike.X, spike.Y, '^');
        }

        // 코인 그리기
        foreach (Coin coin in _coins)
        {
            if (!coin.Collected)
            {
                screen.Draw(coin.X, coin.Y, 'o');
            }
        }

        // 목표 깃발 그리기
        screen.Draw(_goalX, _goalY, 'F');

        // 플레이어 그리기
        int px = (int)MathF.Round(_player.X);
        int py = (int)MathF.Round(_player.Y);
        screen.Draw(px, py, '@');

        // 상단 HUD
        screen.DrawText(0, 0, $"SCORE {_score}  TIME {_time:0.0}s");
        screen.DrawText(0, 1, _wasd ? "A/D:Move W/Space:Jump (K)" : "<-/->:Move Up/Space:Jump (K)");

        if (_state == GameState.GameOver)
        {
            screen.DrawText(10, 9, "GAME OVER - R: retry");
        }
        else if (_state == GameState.Clear)
        {
            screen.DrawText(11, 9, "CLEAR! - R: retry");
        }
    }
}
