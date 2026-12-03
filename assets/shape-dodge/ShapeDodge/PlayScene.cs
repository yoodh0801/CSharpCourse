using ConsoleEngine;

// 플레이: 화면 네 변에서 모양 장애물이 들어오고, 플레이어(모양)는 화면 전체를 움직이며 피한다
class PlayScene : Scene
{
    private const float GoalSeconds = 60f;     // 60초 버티면 성공
    private const float StartInterval = 0.6f;  // 처음 생성 간격(초)
    private const float MinInterval = 0.2f;    // 60초에 이 간격까지 줄어든다
    private const int MinSpeed = 6;            // 세로 기준 칸/초
    private const int MaxSpeed = 12;
    private const float AspectX = 2f;          // 글자 칸은 세로가 약 2배 → 가로는 2배 빠르게, 2칸씩

    private readonly GameObject _player;
    private float _time;
    private float _spawnTimer;

    public PlayScene()
    {
        Shape shape = Shapes.Player;
        _player = AddShaped("player", shape, (Arena.Width - shape.Width) / 2, (Arena.Height - shape.Height) / 2);
        _player.AddComponent(new PlayerHit(this));
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -2, 0));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, 2, 0));
        Keys.Bind(ConsoleKey.UpArrow, new MoveCommand(this, 0, -1));
        Keys.Bind(ConsoleKey.DownArrow, new MoveCommand(this, 0, 1));
    }

    public GameObject Player
    {
        get { return _player; }
    }

    /// <summary>false면 장애물을 저절로 만들지 않는다 (테스트용).</summary>
    public bool SpawnEnabled { get; set; } = true;

    public void MovePlayer(int dx, int dy)
    {
        // 모양 전체가 화면 안에 남게: 왼쪽 위 칸은 [0, W − w] × [0, H − h]
        _player.X = Math.Clamp(_player.X + dx, 0, Arena.Width - Shapes.Player.Width);
        _player.Y = Math.Clamp(_player.Y + dy, 0, Arena.Height - Shapes.Player.Height);
    }

    public void GameOver()
    {
        ChangeTo(new ResultScene(false, _time));
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        if (_time >= GoalSeconds)
        {
            ChangeTo(new ResultScene(true, _time));
            return;
        }
        if (!SpawnEnabled) return;
        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            SpawnObstacle();
            float progress = _time / GoalSeconds;                                     // 0 → 1
            _spawnTimer = StartInterval + (MinInterval - StartInterval) * progress;   // 점점 자주
        }
    }

    private void SpawnObstacle()
    {
        Shape shape = Shapes.Obstacles[Random.Shared.Next(Shapes.Obstacles.Length)];
        float speed = Random.Shared.Next(MinSpeed, MaxSpeed + 1);
        int x = Random.Shared.Next(Arena.Width - shape.Width + 1);     // 모양이 화면 안에 들어오는 줄·칸
        int y = Random.Shared.Next(Arena.Height - shape.Height + 1);
        int side = Random.Shared.Next(4);                               // 0 위, 1 아래, 2 왼쪽, 3 오른쪽
        if (side == 0) AddObstacle(shape, x, -shape.Height, 0f, speed);
        else if (side == 1) AddObstacle(shape, x, Arena.Height, 0f, -speed);
        else if (side == 2) AddObstacle(shape, -shape.Width, y, speed * AspectX, 0f);
        else AddObstacle(shape, Arena.Width, y, -speed * AspectX, 0f);
    }

    /// <summary>장애물 하나를 (x, y)에 놓고 속도를 준다. 가장자리 바깥에서 태어나 반대편으로 나가면 지워진다.</summary>
    public GameObject AddObstacle(Shape shape, float x, float y, float velocityX, float velocityY)
    {
        GameObject obstacle = AddShaped("obstacle", shape, x, y);
        obstacle.AddComponent(new Mover(velocityX, velocityY));
        obstacle.AddComponent(new DestroyOutside(shape.Width, shape.Height));
        return obstacle;
    }

    // 그림과 충돌 상자를 같은 크기로 붙인다: 충돌 상자 = 모양의 바깥 사각형
    private GameObject AddShaped(string name, Shape shape, float x, float y)
    {
        GameObject obj = World.Add(new GameObject(name, x, y));
        obj.AddComponent(new ShapeRenderer(shape));
        obj.AddComponent(new BoxCollider(shape.Width, shape.Height));
        return obj;
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(0, 0, $"TIME {(int)_time}/{(int)GoalSeconds}  OBJ {World.Count}  ESC: title");
    }
}
